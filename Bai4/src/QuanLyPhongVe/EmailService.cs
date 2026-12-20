using System.Net;
using System.Text;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Utils;

namespace QuanLyPhongVe;

public static class EmailService
{
    public static async Task SendConfirmationAsync(
        SmtpConfig cfg, string customerName, string customerEmail,
        string movieTitle, int room, IList<string> seats, decimal total, string posterPath)
    {
        var host = (cfg.Host ?? "").Trim();
        var user = (cfg.User ?? "").Trim();
        var password = StripWhitespace(cfg.Password);
        var fromName = (cfg.FromName ?? "").Trim();
        var toEmail = (customerEmail ?? "").Trim();
        var toName = (customerName ?? "").Trim();

        if (string.IsNullOrWhiteSpace(host))
            throw new InvalidOperationException("Chưa cấu hình SMTP host (vd: smtp.gmail.com).");

        if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Chưa cấu hình tài khoản gửi email (nút \"Cấu hình email\").");

        if (cfg.Port < 1 || cfg.Port > 65535)
            throw new InvalidOperationException($"Cổng SMTP không hợp lệ: {cfg.Port}.");

        bool hasPoster = !string.IsNullOrEmpty(posterPath) && File.Exists(posterPath);
        var msg = new MimeMessage();
        msg.From.Add(new MailboxAddress(fromName, user));
        msg.To.Add(new MailboxAddress(toName, toEmail));
        msg.Subject = $"Xác nhận đặt vé - {movieTitle}";

        var builder = new BodyBuilder();
        string posterCid = null;
        if (hasPoster)
        {
            var ext = Path.GetExtension(posterPath).ToLowerInvariant();
            var subtype = ext == ".png" ? "png" : ext == ".gif" ? "gif" : "jpeg";
            var posterBytes = await File.ReadAllBytesAsync(posterPath);
            var image = builder.LinkedResources.Add(
                Path.GetFileName(posterPath), posterBytes, new ContentType("image", subtype));
            posterCid = MimeUtils.GenerateMessageId();
            image.ContentId = posterCid;
        }

        builder.HtmlBody = BuildHtml(cfg, toName, movieTitle, room, seats, total, posterCid);
        msg.Body = builder.ToMessageBody();

        var socketOptions = cfg.Port == 465
            ? SecureSocketOptions.SslOnConnect
            : cfg.EnableSsl
                ? SecureSocketOptions.StartTls
                : SecureSocketOptions.Auto;

        var logPath = Path.Combine(Store.Dir, "smtp_log.txt");
        try
        {
            using var logger = new ProtocolLogger(logPath, append: false) { RedactSecrets = true };
            using var client = new SmtpClient(logger);

            await client.ConnectAsync(host, cfg.Port, socketOptions);
            await client.AuthenticateAsync(user, password);
            await client.SendAsync(msg);
            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            string logTail = "";
            try
            {
                if (File.Exists(logPath))
                {
                    var lines = File.ReadAllLines(logPath);
                    logTail = "\n--- smtp_log.txt ---\n" + string.Join("\n", lines.TakeLast(15));
                }
            }
            catch { }

            throw new InvalidOperationException($"MailKit lỗi ({ex.GetType().Name}): {ex.Message}{logTail}", ex);
        }
    }

    static string StripWhitespace(string s)
        => new string((s ?? "").Where(c => !char.IsWhiteSpace(c)).ToArray());

    static string BuildHtml(SmtpConfig cfg, string name, string movie, int room,
                            IList<string> seats, decimal total, string posterCid)
    {
        string E(string s) => WebUtility.HtmlEncode(s ?? "");
        var seatText = string.Join(", ", seats);
        bool hasPoster = !string.IsNullOrEmpty(posterCid);

        bool dark = hasPoster && cfg.PosterAsBackground;
        var color = dark ? "#ffffff" : "#222222";

        var info = new StringBuilder();
        info.Append($"<p style='margin:0 0 6px;color:{color}'>Xin chào <b>{E(name)}</b>,</p>");
        info.Append($"<p style='margin:0 0 14px;color:{color}'>Bạn đã đặt vé thành công:</p>");
        info.Append($"<p style='margin:4px 0;color:{color}'>🎬 Phim: <b>{E(movie)}</b></p>");
        info.Append($"<p style='margin:4px 0;color:{color}'>🏛️ Phòng chiếu: <b>{room}</b></p>");
        info.Append($"<p style='margin:4px 0;color:{color}'>💺 Số ghế: <b>{E(seatText)}</b> ({seats.Count} vé)</p>");
        info.Append($"<p style='margin:4px 0;color:{color}'>💵 Thanh toán: <b>{E(Util.Money(total))}</b></p>");
        info.Append($"<p style='margin:18px 0 0;font-style:italic;color:{color}'>{E(cfg.Slogan)}</p>");

        var sb = new StringBuilder();
        sb.Append("<html><body style='margin:0;padding:16px;background:#f2f2f2;font-family:Segoe UI,Arial,sans-serif'>");

        if (dark)
        {
            var cid = E(posterCid);
            sb.Append($"<table width='560' align='center' cellpadding='0' cellspacing='0' background='cid:{cid}' bgcolor='#222222' ")
              .Append($"style='background:#222 url(cid:{cid}) center/cover no-repeat;border-radius:8px'><tr>")
              .Append("<td style='padding:28px;font-size:15px'>")
              .Append("<div style='background:rgba(0,0,0,.6);padding:18px;border-radius:6px'>")
              .Append(info)
              .Append("</div></td></tr></table>");
        }
        else
        {
            sb.Append("<table width='560' align='center' cellpadding='0' cellspacing='0' ")
              .Append("style='background:#fff;border-radius:8px;overflow:hidden'><tr>");
            if (hasPoster)
                sb.Append($"<td width='200' valign='top'><img src='cid:{E(posterCid)}' width='200' alt='Poster' style='display:block'></td>");
            sb.Append("<td valign='top' style='padding:20px;color:#222;font-size:15px'>")
              .Append(info).Append("</td></tr></table>");
        }

        sb.Append("</body></html>");
        return sb.ToString();
    }
}