using System.Text.Encodings.Web;
using System.Text.Json;

namespace QuanLyPhongVe;

/// <summary>Đọc/ghi dữ liệu: input5.txt, movies.json, tickets.json, smtp.json.</summary>
public static class Store
{
    public static readonly string Dir = AppContext.BaseDirectory;
    public static readonly string PostersDir = Path.Combine(Dir, "posters");

    static string P(string f) => Path.Combine(Dir, f);

    static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    // ---------- movies.json ----------
    public static List<Movie> LoadMovies()
    {
        try
        {
            var f = P("movies.json");
            if (File.Exists(f))
                return JsonSerializer.Deserialize<List<Movie>>(File.ReadAllText(f), Json) ?? new();
        }
        catch { }
        return new();
    }

    public static void SaveMovies(List<Movie> movies)
        => File.WriteAllText(P("movies.json"), JsonSerializer.Serialize(movies, Json));

    // ---------- input5.txt ----------
    // Cấu trúc lặp lại: <tên phim> / <giá vé chuẩn> / <phòng chiếu: "1, 2, 3">
    public static List<PriceInfo> LoadPrices()
    {
        var list = new List<PriceInfo>();
        var f = P("input5.txt");
        if (!File.Exists(f)) return list;

        var lines = File.ReadAllLines(f).Select(l => l.Trim()).Where(l => l.Length > 0).ToList();
        for (int i = 0; i + 2 < lines.Count; i += 3)
        {
            var digitsOnly = new string(lines[i + 1].Where(char.IsDigit).ToArray());
            if (!decimal.TryParse(digitsOnly, out var price)) continue;
            var rooms = lines[i + 2]
                .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => int.TryParse(new string(x.Where(char.IsDigit).ToArray()), out var r) ? r : 0)
                .Where(r => r > 0).Distinct().ToList();
            if (rooms.Count == 0) continue;
            list.Add(new PriceInfo { Title = lines[i], BasePrice = price, Rooms = rooms });
        }
        return list;
    }

    /// <summary>Tìm giá/phòng của phim theo tên; phim không có trong input5.txt dùng giá mặc định.</summary>
    public static PriceInfo FindPrice(List<PriceInfo> prices, string title)
    {
        var n = Util.Normalize(title);
        var hit = prices.FirstOrDefault(p => Util.Normalize(p.Title) == n)
               ?? prices.FirstOrDefault(p =>
                   { var pn = Util.Normalize(p.Title); return pn.Length > 0 && (n.Contains(pn) || pn.Contains(n)); });
        return hit ?? new PriceInfo { Title = title, BasePrice = 70000, Rooms = new List<int> { 1, 2, 3 } };
    }

    // ---------- tickets.json (ghế đã bán: "tên phim|phòng" -> danh sách ghế) ----------
    public static Dictionary<string, HashSet<string>> LoadSold()
    {
        try
        {
            var f = P("tickets.json");
            if (File.Exists(f))
                return JsonSerializer.Deserialize<Dictionary<string, HashSet<string>>>(File.ReadAllText(f), Json) ?? new();
        }
        catch { }
        return new();
    }

    public static void SaveSold(Dictionary<string, HashSet<string>> sold)
        => File.WriteAllText(P("tickets.json"), JsonSerializer.Serialize(sold, Json));

    // ---------- smtp.json ----------
    public static SmtpConfig LoadSmtp()
    {
        try
        {
            var f = P("smtp.json");
            if (File.Exists(f))
                return JsonSerializer.Deserialize<SmtpConfig>(File.ReadAllText(f), Json) ?? new();
        }
        catch { }
        var cfg = new SmtpConfig();
        SaveSmtp(cfg);
        return cfg;
    }

    public static void SaveSmtp(SmtpConfig cfg)
        => File.WriteAllText(P("smtp.json"), JsonSerializer.Serialize(cfg, Json));
}
