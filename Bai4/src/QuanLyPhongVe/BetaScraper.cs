using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using HtmlAgilityPack;
using HtmlDocument = HtmlAgilityPack.HtmlDocument; // tránh trùng tên với System.Windows.Forms.HtmlDocument

namespace QuanLyPhongVe;

/// <summary>
/// Lấy danh sách phim đang chiếu từ https://betacinemas.vn/phim.htm và tải poster.
/// </summary>
public static class BetaScraper
{
    const string Base = "https://betacinemas.vn";
    static readonly List<string> Log = new();

    static readonly string[] IgnoredTexts = { "đặt vé", "mua vé", "chi tiết", "xem chi tiết", "xem thêm", "trailer" };

    // Dùng ranh giới từ để không bắt nhầm chuỗi con trong UUID/tên file (vd: "...a2d4...", "...phim-hot...")
    static readonly Regex BadKeywordRegex = new(
        @"(?<![a-z0-9])(icon|logo|badge|sticker|rating|label|avatar|placeholder|ticket|muave|datve|default|noimage|no-image|no_image|blank|sprite|loading|btn|c13|c16|c18|t13|t16|t18|2d|3d|4dx|imax)(?![a-z0-9])",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    static readonly Regex BgUrlRegex = new(
        @"url\(\s*['""]?([^'"")\s]+)['""]?\s*\)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static async Task<List<Movie>> ScrapeAsync(
        IProgress<(int done, int total, string message)> progress, CancellationToken ct = default)
    {
        Log.Clear();
        var logPath = Path.Combine(Store.Dir, "scrape_log.txt");

        using var handler = new SocketsHttpHandler
        {
            ConnectTimeout = TimeSpan.FromSeconds(10),
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
        };
        using var http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(45) };
        http.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0 Safari/537.36");
        http.DefaultRequestHeaders.AcceptLanguage.ParseAdd("vi-VN,vi;q=0.9,en-US;q=0.8,en;q=0.7");

        try
        {
            progress.Report((0, 1, "Đang tải trang danh sách phim..."));
            string html;
            try
            {
                html = await http.GetStringAsync(Base + "/phim.htm", ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
            catch (Exception ex)
            {
                Log.Add($"[Loi tai phim.htm lan 1] {ex.Message}");
                progress.Report((0, 1, "Tải danh sách phim bị chậm, đang thử lại..."));
                try
                {
                    html = await http.GetStringAsync(Base + "/phim.htm", ct);
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
                catch (Exception ex2)
                {
                    Log.Add($"[Loi tai phim.htm lan 2] {ex2.Message}");
                    throw new Exception($"Không tải được {Base}/phim.htm: {ex2.Message}", ex2);
                }
            }

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var anchors = (doc.DocumentNode.SelectNodes("//a[@href]")?.Cast<HtmlNode>() ?? Enumerable.Empty<HtmlNode>())
                .Where(a => a.GetAttributeValue("href", "").Contains("chi-tiet-phim", StringComparison.OrdinalIgnoreCase))
                .ToList();

            // Chỉ lấy phim "đang chiếu": bỏ các link nằm sau tiêu đề "Phim sắp chiếu"
            int cutoff = FindUpcomingCutoff(doc, anchors);
            if (cutoff < int.MaxValue) anchors = anchors.Where(a => a.StreamPosition < cutoff).ToList();

            var movies = new List<Movie>();
            var byUrl = new Dictionary<string, Movie>(StringComparer.OrdinalIgnoreCase);
            var listCandidates = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

            foreach (var a in anchors)
            {
                var url = ToAbsolute(a.GetAttributeValue("href", ""));
                if (url == null) continue;

                if (!byUrl.TryGetValue(url, out var m))
                {
                    m = new Movie { Url = url };
                    byUrl[url] = m;
                    listCandidates[url] = new List<string>();
                    movies.Add(m);
                }

                if (string.IsNullOrEmpty(m.Title)) m.Title = ExtractTitle(a);

                foreach (var cand in ExtractListPosterCandidates(a, url))
                {
                    if (!listCandidates[url].Contains(cand, StringComparer.OrdinalIgnoreCase))
                        listCandidates[url].Add(cand);
                }
            }

            for (int i = 0; i < movies.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(movies[i].Title))
                    movies[i].Title = $"Phim {i + 1}";
            }

            // Loại bỏ URL xuất hiện ở từ 2 phim trở lên trên trang danh sách
            var rejectedUrls = listCandidates.Values
                .SelectMany(list => list.Distinct(StringComparer.OrdinalIgnoreCase))
                .GroupBy(u => u, StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() >= 2)
                .Select(g => g.Key)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var u in rejectedUrls)
                Log.Add($"[Loai URL dung chung phim.htm] {u}");

            Directory.CreateDirectory(Store.PostersDir);

            var detailCandidates = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            var failedUrls = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var rejectedByteHashes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var chosenByUrl = new Dictionary<string, (string Hash, string FileName, string Url)>(StringComparer.OrdinalIgnoreCase);
            int total = movies.Count;

            // Tối đa 3 vòng: nếu phát hiện nhiều phim trùng nội dung ảnh (vd: icon vé), loại MD5 đó và thử ảnh khác
            for (int round = 1; round <= 3; round++)
            {
                var pending = movies.Where(m => !chosenByUrl.ContainsKey(m.Url)).ToList();
                if (pending.Count == 0) break;

                Log.Add($"===== VONG {round}: {pending.Count} phim can tai poster =====");

                // Bước 1: thử ứng viên trên trang danh sách phim.htm
                for (int i = 0; i < pending.Count; i++)
                {
                    ct.ThrowIfCancellationRequested();
                    var m = pending[i];
                    progress.Report((i, total, $"[Vòng {round}] Đang tải poster: {m.Title} ({i + 1}/{pending.Count})"));
                    Log.Add($"== {m.Title} | {m.Url}");

                    var cands = listCandidates.TryGetValue(m.Url, out var lc) ? lc : new List<string>();
                    var best = await DownloadBestPosterAsync(http, cands, rejectedUrls, failedUrls, rejectedByteHashes, ct);
                    if (best != null)
                        await SaveChosenAsync(m, best, chosenByUrl, ct);
                }

                // Bước 2: với phim chưa tìm được ảnh hợp lệ ở phim.htm, gom ứng viên từ trang chi tiết
                var needDetail = pending
                    .Where(m => !chosenByUrl.ContainsKey(m.Url) && !detailCandidates.ContainsKey(m.Url))
                    .ToList();

                if (needDetail.Count > 0)
                {
                    for (int i = 0; i < needDetail.Count; i++)
                    {
                        ct.ThrowIfCancellationRequested();
                        var m = needDetail[i];
                        progress.Report((i, total, $"Đang quét trang chi tiết: {m.Title} ({i + 1}/{needDetail.Count})"));
                        detailCandidates[m.Url] = await GetDetailCandidatesAsync(http, m.Url, ct);
                    }

                    // Loại bỏ URL xuất hiện ở >= 2 trang chi tiết (thường là og:image mặc định / icon vé)
                    var sharedDetail = detailCandidates.Values
                        .SelectMany(list => list.Distinct(StringComparer.OrdinalIgnoreCase))
                        .GroupBy(u => u, StringComparer.OrdinalIgnoreCase)
                        .Where(g => g.Count() >= 2)
                        .Select(g => g.Key)
                        .ToList();

                    foreach (var u in sharedDetail)
                    {
                        if (rejectedUrls.Add(u))
                            Log.Add($"[Loai URL dung chung chi-tiet-phim] {u}");
                    }
                }

                var tryDetail = pending.Where(m => !chosenByUrl.ContainsKey(m.Url)).ToList();
                for (int i = 0; i < tryDetail.Count; i++)
                {
                    ct.ThrowIfCancellationRequested();
                    var m = tryDetail[i];
                    progress.Report((i, total, $"[Chi tiết] Đang tải poster: {m.Title} ({i + 1}/{tryDetail.Count})"));

                    var cands = detailCandidates.TryGetValue(m.Url, out var dc) ? dc : new List<string>();
                    var best = await DownloadBestPosterAsync(http, cands, rejectedUrls, failedUrls, rejectedByteHashes, ct);
                    if (best != null)
                        await SaveChosenAsync(m, best, chosenByUrl, ct);
                }

                // Bước 3: kiểm tra trùng NỘI DUNG ảnh (MD5 bytes) giữa các phim dù khác URL
                var dupHashes = chosenByUrl
                    .GroupBy(kv => kv.Value.Hash, StringComparer.OrdinalIgnoreCase)
                    .Where(g => g.Count() >= 2)
                    .ToList();

                if (dupHashes.Count == 0) break;

                foreach (var group in dupHashes)
                {
                    rejectedByteHashes.Add(group.Key);
                    Log.Add($"[PHAT HIEN ANH TRUNG NOI DUNG] MD5={group.Key} dung cho {group.Count()} phim -> loai bo va tai lai");

                    foreach (var kv in group.ToList())
                    {
                        try
                        {
                            var filePath = Path.Combine(Store.PostersDir, kv.Value.FileName);
                            if (File.Exists(filePath)) File.Delete(filePath);
                        }
                        catch { }

                        failedUrls.Add(kv.Value.Url);
                        if (byUrl.TryGetValue(kv.Key, out var movie))
                        {
                            movie.PosterFile = "";
                            movie.PosterUrl = "";
                        }
                        chosenByUrl.Remove(kv.Key);
                    }
                }
            }

            // Phim không tải được poster để trống PosterFile để hiện Placeholder thay vì ảnh rác
            foreach (var m in movies)
            {
                if (!chosenByUrl.ContainsKey(m.Url))
                {
                    m.PosterFile = "";
                    m.PosterUrl = "";
                }
            }

            progress.Report((total, Math.Max(total, 1), $"Hoàn tất: {total} phim, {movies.Count(x => x.PosterFile != "")} poster."));
            return movies;
        }
        finally
        {
            try { File.WriteAllLines(logPath, Log); } catch { }
        }
    }

    sealed record PosterCandidate(string Url, string Hash, byte[] Bytes, int Width, int Height, int Score);

    static async Task SaveChosenAsync(
        Movie m, PosterCandidate best,
        Dictionary<string, (string Hash, string FileName, string Url)> chosenByUrl,
        CancellationToken ct)
    {
        var ext = best.Bytes.Length > 4 && best.Bytes[0] == 0x89 && best.Bytes[1] == 0x50 ? ".png"
                : best.Bytes.Length > 3 && best.Bytes[0] == 'G' && best.Bytes[1] == 'I' && best.Bytes[2] == 'F' ? ".gif"
                : ".jpg";
        var fileName = best.Hash + ext;
        await File.WriteAllBytesAsync(Path.Combine(Store.PostersDir, fileName), best.Bytes, ct);
        m.PosterFile = fileName;
        m.PosterUrl = best.Url;
        chosenByUrl[m.Url] = (best.Hash, fileName, best.Url);
        Log.Add($"   -> CHON: {best.Width}x{best.Height} (score={best.Score}, md5={best.Hash[..8]}) {best.Url}");
    }

    static async Task<PosterCandidate> DownloadBestPosterAsync(
        HttpClient http, List<string> candidates,
        HashSet<string> rejectedUrls, HashSet<string> failedUrls,
        HashSet<string> rejectedByteHashes, CancellationToken ct)
    {
        PosterCandidate best = null;
        int checkedCount = 0;

        foreach (var url in candidates.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (rejectedUrls.Contains(url) || failedUrls.Contains(url) || IsLikelyBadPosterUrl(url)) continue;
            if (++checkedCount > 10) break;

            try
            {
                using var reqCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                reqCts.CancelAfter(TimeSpan.FromSeconds(12));

                using var req = new HttpRequestMessage(HttpMethod.Get, url);
                req.Headers.Referrer = new Uri(Base + "/phim.htm");
                req.Headers.Accept.ParseAdd("image/jpeg,image/png,image/gif,image/*;q=0.8");
                using var resp = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, reqCts.Token);
                if (!resp.IsSuccessStatusCode)
                {
                    Log.Add($"   loi HTTP {(int)resp.StatusCode}: {url}");
                    failedUrls.Add(url);
                    continue;
                }

                var contentType = resp.Content.Headers.ContentType?.MediaType ?? "";
                if (!string.IsNullOrEmpty(contentType) &&
                    (contentType.StartsWith("text/", StringComparison.OrdinalIgnoreCase) ||
                     contentType.Contains("svg", StringComparison.OrdinalIgnoreCase) ||
                     contentType.Contains("json", StringComparison.OrdinalIgnoreCase) ||
                     contentType.Contains("javascript", StringComparison.OrdinalIgnoreCase)))
                {
                    Log.Add($"   bo qua noi dung khong phai anh ({contentType}): {url}");
                    failedUrls.Add(url);
                    continue;
                }

                var contentLength = resp.Content.Headers.ContentLength;
                if (contentLength.HasValue && contentLength.Value > 10 * 1024 * 1024)
                {
                    Log.Add($"   bo qua file qua lon ({contentLength.Value} byte): {url}");
                    failedUrls.Add(url);
                    continue;
                }

                var bytes = await resp.Content.ReadAsByteArrayAsync(reqCts.Token);

                int w, h;
                try
                {
                    using var ms = new MemoryStream(bytes);
                    using var img = Image.FromStream(ms);
                    w = img.Width;
                    h = img.Height;
                }
                catch
                {
                    Log.Add($"   khong doc duoc (Content-Type: '{contentType}', {bytes.Length} byte, header: '{GetFormatHint(bytes)}'): {url}");
                    failedUrls.Add(url);
                    continue;
                }

                if (w < 120 || h < 150)
                {
                    Log.Add($"   anh qua nho ({w}x{h}): {url}");
                    failedUrls.Add(url);
                    continue;
                }

                var hash = Convert.ToHexString(MD5.HashData(bytes));
                if (rejectedByteHashes.Contains(hash))
                {
                    Log.Add($"   bo qua MD5 trung ({hash[..8]}): {url}");
                    failedUrls.Add(url);
                    continue;
                }

                int score = ScorePoster(w, h, url);
                Log.Add($"   OK ({w}x{h}, score={score}, md5={hash[..8]}, ct={contentType}): {url}");

                if (best == null || score > best.Score)
                    best = new PosterCandidate(url, hash, bytes, w, h, score);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
            catch (OperationCanceledException)
            {
                Log.Add($"   timeout anh (qua 12s): {url}");
                failedUrls.Add(url);
            }
            catch (Exception ex)
            {
                Log.Add($"   loi: {ex.Message} ({url})");
                failedUrls.Add(url);
            }
        }

        return best;
    }

    static int ScorePoster(int w, int h, string url)
    {
        int score = 0;
        float ratio = (float)h / Math.Max(1, w);
        if (ratio >= 1.2f && ratio <= 2.0f) score += 1000;      // tỉ lệ poster dọc chuẩn
        else if (h > w) score += 500;
        else if (Math.Abs(ratio - 1f) < 0.12f) score -= 400;   // ảnh vuông (thường là icon)
        else if (w > h * 1.4f) score -= 300;                   // banner ngang

        if (w >= 200 && h >= 280) score += 400;
        if (w >= 300 && h >= 420) score += 200;

        var lower = url.ToLowerInvariant();
        if (lower.Contains("poster") || lower.Contains("film") || lower.Contains("movie") || lower.Contains("phim"))
            score += 150;

        score += Math.Min(w * h / 5000, 300);
        return score;
    }

    static string GetFormatHint(byte[] bytes)
    {
        if (bytes == null || bytes.Length == 0) return "empty";
        int len = Math.Min(bytes.Length, 16);
        var sb = new StringBuilder(len);
        for (int i = 0; i < len; i++)
            sb.Append(bytes[i] >= 32 && bytes[i] <= 126 ? (char)bytes[i] : '.');
        return sb.ToString();
    }

    static int FindUpcomingCutoff(HtmlDocument doc, List<HtmlNode> anchors)
    {
        if (anchors.Count == 0) return int.MaxValue;
        var candidates = doc.DocumentNode.SelectNodes("//h1|//h2|//h3|//h4|//a|//li|//span|//button|//div[not(*)]");
        if (candidates == null) return int.MaxValue;

        foreach (var c in candidates.OrderBy(n => n.StreamPosition))
        {
            var text = WebUtility.HtmlDecode(c.InnerText).Trim();
            if (text.Length == 0 || text.Length > 40) continue;
            if (!text.Contains("sắp chiếu", StringComparison.OrdinalIgnoreCase)) continue;
            if (anchors.Any(a => a.StreamPosition < c.StreamPosition)) return c.StreamPosition;
        }
        return int.MaxValue;
    }

    static string ToAbsolute(string href)
    {
        href = WebUtility.HtmlDecode(href ?? "").Trim();
        if (href.Length == 0 || href.StartsWith("javascript", StringComparison.OrdinalIgnoreCase)) return null;
        return Uri.TryCreate(new Uri(Base + "/"), href, out var u) ? u.ToString() : null;
    }

    static string ExtractTitle(HtmlNode a)
    {
        var text = Clean(a.InnerText);
        if (text.Length > 0 && text.Length <= 120 && !IgnoredTexts.Contains(text.ToLowerInvariant())) return text;

        var title = Clean(a.GetAttributeValue("title", ""));
        if (title.Length > 0) return title;

        var img = a.SelectSingleNode(".//img");
        return img != null ? Clean(img.GetAttributeValue("alt", "")) : "";
    }

    static bool IsLikelyBadPosterUrl(string absUrl)
    {
        var lower = absUrl.ToLowerInvariant();
        if (lower.EndsWith(".svg") || lower.Contains(".svg?")) return true;
        if (lower.EndsWith(".ico") || lower.Contains(".ico?")) return true;
        return BadKeywordRegex.IsMatch(absUrl);
    }

    static List<string> ExtractListPosterCandidates(HtmlNode a, string url)
    {
        var results = new List<string>();
        var node = a;
        for (int level = 0; level < 4 && node != null; level++, node = node.ParentNode)
        {
            if (level > 0)
            {
                var links = node.Descendants("a")
                    .Select(x => ToAbsolute(x.GetAttributeValue("href", "")))
                    .Where(u => u != null && u.Contains("chi-tiet-phim", StringComparison.OrdinalIgnoreCase))
                    .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                if (links.Count != 1 || !string.Equals(links[0], url, StringComparison.OrdinalIgnoreCase)) break;
            }

            ExtractUrlsFromNode(node, results);
        }
        return results;
    }

    static void ExtractUrlsFromNode(HtmlNode root, List<string> results)
    {
        foreach (var img in root.DescendantsAndSelf("img"))
        {
            foreach (var attr in new[] { "data-src", "data-original", "data-lazy-src", "data-lazy", "src", "data-srcset", "srcset" })
            {
                var v = img.GetAttributeValue(attr, "").Trim();
                if (v.Length == 0 || v.StartsWith("data:", StringComparison.OrdinalIgnoreCase)) continue;

                if (attr.EndsWith("srcset", StringComparison.OrdinalIgnoreCase))
                    v = v.Split(',')[0].Trim().Split(' ')[0].Trim();

                var abs = ToAbsolute(v);
                if (abs == null || IsLikelyBadPosterUrl(abs)) continue;
                if (!results.Contains(abs, StringComparer.OrdinalIgnoreCase))
                    results.Add(abs);
            }
        }

        foreach (var el in root.DescendantsAndSelf())
        {
            var style = el.GetAttributeValue("style", "");
            if (string.IsNullOrEmpty(style) || !style.Contains("url(", StringComparison.OrdinalIgnoreCase)) continue;
            foreach (Match match in BgUrlRegex.Matches(style))
            {
                var raw = match.Groups[1].Value.Trim();
                if (raw.StartsWith("data:", StringComparison.OrdinalIgnoreCase)) continue;
                var abs = ToAbsolute(raw);
                if (abs == null || IsLikelyBadPosterUrl(abs)) continue;
                if (!results.Contains(abs, StringComparer.OrdinalIgnoreCase))
                    results.Add(abs);
            }
        }
    }

    static async Task<List<string>> GetDetailCandidatesAsync(HttpClient http, string pageUrl, CancellationToken ct)
    {
        var results = new List<string>();
        try
        {
            using var reqCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            reqCts.CancelAfter(TimeSpan.FromSeconds(15));

            var html = await http.GetStringAsync(pageUrl, reqCts.Token);
            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var og = doc.DocumentNode.SelectSingleNode("//meta[@property='og:image']")?.GetAttributeValue("content", "");
            var ogAbs = ToAbsolute(og);
            if (ogAbs != null && !IsLikelyBadPosterUrl(ogAbs)) results.Add(ogAbs);

            var tw = doc.DocumentNode.SelectSingleNode("//meta[@name='twitter:image']")?.GetAttributeValue("content", "");
            var twAbs = ToAbsolute(tw);
            if (twAbs != null && !IsLikelyBadPosterUrl(twAbs) && !results.Contains(twAbs, StringComparer.OrdinalIgnoreCase))
                results.Add(twAbs);

            ExtractUrlsFromNode(doc.DocumentNode, results);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (OperationCanceledException)
        {
            Log.Add($"   timeout trang chi tiet (qua 15s): {pageUrl}");
        }
        catch (Exception ex)
        {
            Log.Add($"   loi tai trang chi tiet ({pageUrl}): {ex.Message}");
        }
        return results;
    }

    static string Clean(string s)
        => string.Join(" ", WebUtility.HtmlDecode(s ?? "").Split((char[])null, StringSplitOptions.RemoveEmptyEntries));
}