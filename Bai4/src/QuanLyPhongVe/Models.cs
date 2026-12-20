using System.Globalization;
using System.Text;

namespace QuanLyPhongVe;

/// <summary>Phim lấy từ website (lưu vào movies.json).</summary>
public class Movie
{
    public string Title { get; set; } = "";
    public string Url { get; set; } = "";
    public string PosterUrl { get; set; } = "";
    /// <summary>Tên file poster đã tải về trong thư mục posters/.</summary>
    public string PosterFile { get; set; } = "";
}

/// <summary>Thông tin giá vé chuẩn + phòng chiếu (đọc từ input5.txt).</summary>
public class PriceInfo
{
    public string Title { get; set; } = "";
    public decimal BasePrice { get; set; }
    public List<int> Rooms { get; set; } = new();
}

/// <summary>Cấu hình gửi email (smtp.json).</summary>
public class SmtpConfig
{
    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string User { get; set; } = "";
    /// <summary>Với Gmail: dùng "Mật khẩu ứng dụng" (App Password), không dùng mật khẩu đăng nhập.</summary>
    public string Password { get; set; } = "";
    public string FromName { get; set; } = "Beta Cinemas Thái Nguyên";
    public string Slogan { get; set; } = "Chúc bạn có những phút giây xem phim thật trọn vẹn cùng Beta Cinemas!";
    /// <summary>true: poster làm nền email; false: poster hiển thị bên cạnh nội dung.</summary>
    public bool PosterAsBackground { get; set; } = false;
}

/// <summary>Quy tắc ghế và giá vé: vé vớt = 1/4, thường = 1, VIP = 2 giá vé chuẩn.</summary>
public static class Seats
{
    public static readonly string[] All =
    {
        "A1","A2","A3","A4","A5",
        "B1","B2","B3","B4","B5",
        "C1","C2","C3","C4","C5",
    };

    // Đề bài không nêu B1, B5 -> xếp vào vé vớt (ghế rìa, giống A1/A5/C1/C5). Sửa tại đây nếu cần.
    static readonly HashSet<string> Salvage = new() { "A1", "A5", "C1", "C5", "B1", "B5" };
    static readonly HashSet<string> Vip = new() { "B2", "B3", "B4" };

    public static (string Tier, decimal Factor) Tier(string seat)
    {
        if (Salvage.Contains(seat)) return ("Vé vớt", 0.25m);
        if (Vip.Contains(seat)) return ("Vé VIP", 2m);
        return ("Vé thường", 1m);
    }

    public static decimal Price(decimal basePrice, string seat)
        => Math.Round(basePrice * Tier(seat).Factor);
}

public static class Util
{
    static readonly CultureInfo Vi = new("vi-VN");

    public static string Money(decimal v) => v.ToString("N0", Vi) + "đ";

    /// <summary>Chuẩn hoá tên phim để so khớp: bỏ dấu, chữ thường, chỉ giữ chữ + số.</summary>
    public static string Normalize(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return "";
        s = s.Replace('đ', 'd').Replace('Đ', 'D').Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var c in s)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
        }
        return sb.ToString();
    }
}
