using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Net.Mail;
using System.Text;

namespace QuanLyPhongVe;

public class MainForm : Form
{
    // ---- bảng màu ----
    static readonly Color Bg = Color.FromArgb(18, 20, 31);
    static readonly Color PanelBg = Color.FromArgb(28, 31, 48);
    static readonly Color CardBg = Color.FromArgb(34, 38, 60);
    static readonly Color CardHover = Color.FromArgb(48, 54, 88);
    static readonly Color CardSel = Color.FromArgb(104, 30, 58);
    static readonly Color Accent = Color.FromArgb(229, 56, 59);
    static readonly Color Gold = Color.FromArgb(255, 196, 61);
    static readonly Color TextMain = Color.FromArgb(240, 240, 245);
    static readonly Color TextDim = Color.FromArgb(150, 155, 185);
    static readonly Color InputBg = Color.FromArgb(44, 48, 72);
    static readonly Color SeatSalvage = Color.FromArgb(38, 166, 114);
    static readonly Color SeatNormal = Color.FromArgb(56, 122, 214);
    static readonly Color SeatVip = Color.FromArgb(222, 158, 24);
    static readonly Color SeatSold = Color.FromArgb(62, 64, 78);

    // ---- dữ liệu ----
    List<Movie> movies = new();
    List<PriceInfo> prices = new();
    Dictionary<string, HashSet<string>> sold = new();
    SmtpConfig smtp = new();
    Movie selected;
    PriceInfo selectedInfo;
    MovieCard selectedCard;
    readonly HashSet<string> chosen = new();
    readonly Dictionary<string, Button> seatButtons = new();

    // ---- controls ----
    FlowLayoutPanel flow;
    FlatProgressBar bar;
    Label status, lblMovie, lblInfo, lblTotal;
    Button btnUpdate, btnSmtp, btnStats, btnBook;
    TextBox txtName, txtEmail, txtResult;
    ComboBox cboRoom;
    Panel seatGrid;
    readonly ToolTip tip = new();

    public MainForm()
    {
        Text = "Quản lý phòng vé - Phiên bản 5";
        Size = new Size(1280, 840);
        MinimumSize = new Size(1100, 700);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Bg;
        Font = new Font("Segoe UI", 9f);
        DoubleBuffered = true;
        BuildUi();

        prices = Store.LoadPrices();
        sold = Store.LoadSold();
        smtp = Store.LoadSmtp();
        movies = Store.LoadMovies();
        RenderMovies();
    }

    // =====================================================================
    //  GIAO DIỆN
    // =====================================================================
    static Button MakeButton(string text, Color back, int width)
    {
        var b = new Button
        {
            Text = text,
            Width = width,
            Height = 36,
            FlatStyle = FlatStyle.Flat,
            BackColor = back,
            ForeColor = Color.White,
            Cursor = Cursors.Hand,
            Margin = new Padding(8, 0, 0, 0),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
        };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = ControlPaint.Light(back, 0.25f);
        return b;
    }

    static Label Caption(string text, int left, int top) => new()
    {
        Text = text,
        Left = left,
        Top = top,
        AutoSize = true,
        ForeColor = TextDim,
        Font = new Font("Segoe UI", 8f, FontStyle.Bold),
    };

    static TextBox Input(int left, int top, int width) => new()
    {
        Left = left,
        Top = top,
        Width = width,
        Font = new Font("Segoe UI", 10.5f),
        BackColor = InputBg,
        ForeColor = Color.White,
        BorderStyle = BorderStyle.FixedSingle,
    };

    void BuildUi()
    {
        // ===== thanh tiêu đề =====
        var header = new GradientPanel { Dock = DockStyle.Top, Height = 72 };
        var title = new Label
        {
            Text = "BETA CINEMAS",
            Left = 20,
            Top = 8,
            AutoSize = true,
            BackColor = Color.Transparent,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 19f, FontStyle.Bold),
        };
        var sub = new Label
        {
            Text = "Phim đang chiếu  -  Quản lý phòng vé",
            Left = 22,
            Top = 44,
            AutoSize = true,
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(255, 225, 225),
            Font = new Font("Segoe UI", 10f),
        };
        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 560,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Padding = new Padding(0, 18, 14, 0),
            BackColor = Color.Transparent,
        };
        btnSmtp = MakeButton("Cấu hình email", Color.FromArgb(110, 80, 190), 130);
        btnStats = MakeButton("Xuất thống kê", Color.FromArgb(20, 140, 130), 130);
        btnUpdate = MakeButton("Cập nhật từ website", Color.FromArgb(235, 130, 30), 180);
        btnUpdate.Click += BtnUpdate_Click;
        btnStats.Click += BtnStats_Click;
        btnSmtp.Click += (_, _) => ShowSmtpDialog();
        buttons.Controls.AddRange(new Control[] { btnSmtp, btnStats, btnUpdate });
        header.Controls.AddRange(new Control[] { title, sub, buttons });

        // ===== thanh dưới: ProgressBar + trạng thái =====
        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 46, BackColor = PanelBg };
        bar = new FlatProgressBar { Dock = DockStyle.Top, Height = 10 };
        status = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = TextDim,
            Padding = new Padding(14, 0, 0, 0),
        };
        bottom.Controls.Add(status);
        bottom.Controls.Add(bar);

        // ===== danh sách phim (trái) =====
        flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Bg,
            Padding = new Padding(12, 10, 4, 10),
        };
        flow.Resize += (_, _) => ResizeCards();

        // ===== khung đặt vé (phải) =====
        var right = new Panel { Dock = DockStyle.Right, Width = 470, BackColor = PanelBg, AutoScroll = true };
        const int L = 20, W = 430;

        lblMovie = new Label
        {
            Left = L,
            Top = 10,
            Width = W,
            Height = 52,
            Text = "Chọn một phim ở danh sách bên trái",
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = Gold,
        };
        lblInfo = new Label { Left = L, Top = 64, Width = W, Height = 20, ForeColor = TextDim, Text = "" };

        var capName = Caption("HỌ VÀ TÊN KHÁCH HÀNG", L, 94);
        txtName = Input(L, 112, W);
        var capEmail = Caption("EMAIL KHÁCH HÀNG", L, 146);
        txtEmail = Input(L, 164, W);
        var capRoom = Caption("PHÒNG CHIẾU", L, 198);
        cboRoom = new ComboBox
        {
            Left = L,
            Top = 216,
            Width = 140,
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            BackColor = InputBg,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10.5f),
        };
        cboRoom.SelectedIndexChanged += (_, _) => RefreshSeats();

        var screen = new Label
        {
            Left = L + 30,
            Top = 256,
            Width = W - 60,
            Height = 20,
            Text = "MÀN HÌNH",
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.FromArgb(80, 86, 130),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 8f, FontStyle.Bold),
        };
        seatGrid = new Panel { Left = L, Top = 282, Width = W, Height = 160, BackColor = PanelBg };
        BuildSeatGrid();

        var legend = new FlowLayoutPanel { Left = L, Top = 446, Width = W, Height = 24, WrapContents = false, BackColor = PanelBg };
        AddLegend(legend, SeatSalvage, "Vớt (1/4)");
        AddLegend(legend, SeatNormal, "Thường");
        AddLegend(legend, SeatVip, "VIP (x2)");
        AddLegend(legend, SeatSold, "Đã bán");
        AddLegend(legend, Accent, "Đang chọn");

        lblTotal = new Label
        {
            Left = L,
            Top = 476,
            Width = W,
            Height = 28,
            Text = "Tổng tiền: 0đ",
            ForeColor = Gold,
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
        };
        btnBook = MakeButton("ĐẶT VÉ VÀ GỬI EMAIL XÁC NHẬN", Accent, W);
        btnBook.Left = L; btnBook.Top = 510; btnBook.Height = 44; btnBook.Margin = Padding.Empty;
        btnBook.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
        btnBook.Click += BtnBook_Click;

        txtResult = new TextBox
        {
            Left = L,
            Top = 566,
            Width = W,
            Height = 130,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Color.FromArgb(14, 16, 26),
            ForeColor = Color.FromArgb(140, 230, 170),
            BorderStyle = BorderStyle.None,
            Font = new Font("Consolas", 10f),
        };

        right.Controls.AddRange(new Control[]
        {
            lblMovie, lblInfo, capName, txtName, capEmail, txtEmail, capRoom, cboRoom,
            screen, seatGrid, legend, lblTotal, btnBook, txtResult,
        });

        Controls.Add(flow);
        Controls.Add(right);
        Controls.Add(header);
        Controls.Add(bottom);
        flow.BringToFront(); // Fill phải nằm trên cùng z-order để chiếm phần còn lại
    }

    static void AddLegend(FlowLayoutPanel p, Color c, string text)
    {
        p.Controls.Add(new Label { Width = 14, Height = 14, BackColor = c, Margin = new Padding(0, 5, 4, 0) });
        p.Controls.Add(new Label
        {
            AutoSize = true,
            Text = text,
            ForeColor = TextDim,
            Font = new Font("Segoe UI", 8f),
            Margin = new Padding(0, 4, 10, 0),
        });
    }

    // ---------------------------------------------------------------------
    //  Sơ đồ ghế (3 hàng x 5 ghế)
    // ---------------------------------------------------------------------
    void BuildSeatGrid()
    {
        seatGrid.Controls.Clear();
        seatButtons.Clear();
        for (int r = 0; r < 3; r++)
            for (int c = 0; c < 5; c++)
            {
                var seat = Seats.All[r * 5 + c];
                var b = new Button
                {
                    Left = c * 86,
                    Top = r * 52,
                    Width = 82,
                    Height = 48,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    ForeColor = Color.White,
                    Cursor = Cursors.Hand,
                    Tag = seat,
                    Text = seat,
                    BackColor = SeatSold,
                };
                b.FlatAppearance.BorderSize = 2;
                b.FlatAppearance.BorderColor = PanelBg;
                b.Click += SeatClick;
                seatButtons[seat] = b;
                seatGrid.Controls.Add(b);
            }
    }

    bool HasContext => selected != null && cboRoom.SelectedItem is int;

    void StyleSeat(string seat)
    {
        var b = seatButtons[seat];
        b.FlatAppearance.BorderColor = PanelBg;
        b.ForeColor = Color.White;
        b.Cursor = Cursors.Hand;

        if (!HasContext) { b.BackColor = SeatSold; b.Text = seat; return; }

        var price = Util.Money(Seats.Price(selectedInfo.BasePrice, seat));
        if (IsSold(seat))
        {
            b.BackColor = SeatSold; b.ForeColor = TextDim; b.Cursor = Cursors.No;
            b.Text = seat + Environment.NewLine + "Đã bán";
            return;
        }
        b.Text = seat + Environment.NewLine + price;
        if (chosen.Contains(seat)) { b.BackColor = Accent; b.FlatAppearance.BorderColor = Color.White; return; }

        var factor = Seats.Tier(seat).Factor;
        b.BackColor = factor < 1m ? SeatSalvage : factor > 1m ? SeatVip : SeatNormal;
    }

    void SeatClick(object sender, EventArgs e)
    {
        var seat = (string)((Button)sender).Tag;
        if (!HasContext || IsSold(seat)) return; // vé đã mua thì không mua tiếp được
        if (!chosen.Add(seat)) chosen.Remove(seat);
        StyleSeat(seat);
        UpdateTotal();
    }

    void RefreshSeats()
    {
        chosen.Clear();
        foreach (var seat in Seats.All) StyleSeat(seat);
        UpdateTotal();
    }

    void UpdateTotal()
    {
        decimal total = selectedInfo == null ? 0 : chosen.Sum(s => Seats.Price(selectedInfo.BasePrice, s));
        lblTotal.Text = "Tổng tiền: " + Util.Money(total);
    }

    // ---------------------------------------------------------------------
    //  Danh sách phim
    // ---------------------------------------------------------------------
    void RenderMovies()
    {
        flow.SuspendLayout();
        flow.Controls.Clear();
        selectedCard = null;
        foreach (var m in movies) flow.Controls.Add(BuildCard(m));
        flow.ResumeLayout();
        ResizeCards();
        int withPoster = movies.Count(x => !string.IsNullOrEmpty(x.PosterFile));
        status.Text = movies.Count == 0
            ? "Chưa có dữ liệu phim. Bấm \"Cập nhật từ website\" để lấy danh sách phim."
            : $"{movies.Count} phim, {withPoster} phim đã có poster.";
    }

    int CardWidth() => Math.Max(320, flow.ClientSize.Width - flow.Padding.Horizontal - 8);

    void ResizeCards()
    {
        int w = CardWidth();
        foreach (Control c in flow.Controls) c.Width = w;
    }

    MovieCard BuildCard(Movie m)
    {
        var info = Store.FindPrice(prices, m.Title);
        var card = new MovieCard
        {
            Width = CardWidth(),
            Margin = new Padding(0, 0, 0, 10),
            Title = m.Title,
            Url = m.Url,
            Meta = $"Giá vé chuẩn {Util.Money(info.BasePrice)}   |   Phòng {string.Join(", ", info.Rooms)}",
            Poster = LoadPoster(m) ?? Placeholder(m.Title),
        };
        card.Picked += (_, _) => SelectMovie(m, card);
        card.LinkClicked += (_, _) => OpenUrl(m.Url);       // bấm link -> mở trang chi tiết phim
        card.PosterDoubleClicked += (_, _) => OpenUrl(m.Url);
        tip.SetToolTip(card, m.Title);
        return card;
    }

    static Image LoadPoster(Movie m)
    {
        try
        {
            if (string.IsNullOrEmpty(m.PosterFile)) return null;
            var path = Path.Combine(Store.PostersDir, m.PosterFile);
            if (!File.Exists(path)) return null;
            using var ms = new MemoryStream(File.ReadAllBytes(path)); // không khoá file
            using var img = Image.FromStream(ms);
            return new Bitmap(img);
        }
        catch { return null; }
    }

    /// <summary>Ảnh thay thế khi phim chưa có poster.</summary>
    static Image Placeholder(string title)
    {
        var bmp = new Bitmap(164, 240);
        using var g = Graphics.FromImage(bmp);
        using (var br = new LinearGradientBrush(new Rectangle(0, 0, 164, 240),
                   Color.FromArgb(70, 40, 120), Color.FromArgb(210, 50, 70), LinearGradientMode.Vertical))
            g.FillRectangle(br, 0, 0, 164, 240);
        g.TextRenderingHint = TextRenderingHint.AntiAlias;
        var letter = string.IsNullOrWhiteSpace(title) ? "?" : title.Trim().Substring(0, 1).ToUpper();
        using var f = new Font("Segoe UI", 58f, FontStyle.Bold);
        using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(letter, f, Brushes.White, new RectangleF(0, 0, 164, 240), sf);
        return bmp;
    }

    static void OpenUrl(string url)
    {
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
        catch (Exception ex) { MessageBox.Show("Không mở được liên kết: " + ex.Message); }
    }

    // =====================================================================
    //  CHỌN PHIM
    // =====================================================================
    void SelectMovie(Movie m, MovieCard card)
    {
        if (selectedCard != null) selectedCard.Selected = false;
        selectedCard = card;
        card.Selected = true;

        selected = m;
        selectedInfo = Store.FindPrice(prices, m.Title);
        lblMovie.Text = m.Title;
        lblInfo.Text = $"Giá vé chuẩn: {Util.Money(selectedInfo.BasePrice)}";

        cboRoom.Items.Clear();
        foreach (var r in selectedInfo.Rooms) cboRoom.Items.Add(r);
        cboRoom.SelectedIndex = 0; // kích hoạt RefreshSeats
    }

    HashSet<string> SoldSet(string title, int room)
        => sold.TryGetValue($"{title}|{room}", out var s) ? s : new HashSet<string>();

    bool IsSold(string seat)
        => cboRoom.SelectedItem is int room && SoldSet(selected.Title, room).Contains(seat);

    // =====================================================================
    //  ĐẶT VÉ -> XÁC NHẬN THANH TOÁN -> GỬI EMAIL
    // =====================================================================
    async void BtnBook_Click(object sender, EventArgs e)
    {
        if (selected == null || cboRoom.SelectedItem is not int room)
        { MessageBox.Show("Vui lòng chọn phim và phòng chiếu."); return; }

        var name = txtName.Text.Trim();
        var email = txtEmail.Text.Trim();
        if (name.Length == 0) { MessageBox.Show("Vui lòng nhập họ và tên khách hàng."); txtName.Focus(); return; }
        if (!IsValidEmail(email)) { MessageBox.Show("Email khách hàng không hợp lệ."); txtEmail.Focus(); return; }

        var seats = Seats.All.Where(chosen.Contains).ToList();
        if (seats.Count == 0) { MessageBox.Show("Vui lòng chọn ít nhất một ghế."); return; }

        var key = $"{selected.Title}|{room}";
        var existing = SoldSet(selected.Title, room);
        var dup = seats.Where(existing.Contains).ToList();
        if (dup.Count > 0)
        { MessageBox.Show("Ghế đã được bán: " + string.Join(", ", dup)); RefreshSeats(); return; }

        var movie = selected;
        var basePrice = selectedInfo.BasePrice;
        decimal total = seats.Sum(s => Seats.Price(basePrice, s));

        // 1. Hiện màn hình nhỏ xác nhận thanh toán trước khi lưu vé và gửi email
        if (!ShowPaymentDialog(movie, name, email, room, seats, basePrice, total))
        {
            status.Text = "Đã hủy thanh toán. Vé chưa được lưu và chưa gửi email.";
            txtResult.Text = "ĐÃ HỦY THANH TOÁN" + Environment.NewLine
                           + "-----------------------------" + Environment.NewLine
                           + "Khách hàng chưa xác nhận thanh toán. Ghế vẫn còn trống và chưa gửi email.";
            return;
        }

        // 2. Xác nhận thanh toán xong -> kiểm tra trùng ghế lần cuối và lưu vé
        if (!sold.TryGetValue(key, out var set)) sold[key] = set = new HashSet<string>();
        dup = seats.Where(set.Contains).ToList();
        if (dup.Count > 0)
        { MessageBox.Show("Ghế đã được bán: " + string.Join(", ", dup)); RefreshSeats(); return; }

        foreach (var s in seats) set.Add(s);
        Store.SaveSold(sold);

        var sb = new StringBuilder();
        sb.AppendLine("ĐẶT VÉ & THANH TOÁN THÀNH CÔNG");
        sb.AppendLine("-----------------------------");
        sb.AppendLine($"Khách hàng : {name}");
        sb.AppendLine($"Email      : {email}");
        sb.AppendLine($"Phim       : {movie.Title}");
        sb.AppendLine($"Phòng chiếu: {room}");
        sb.AppendLine($"Vé đã chọn : {string.Join(", ", seats)} ({seats.Count} vé)");
        sb.AppendLine($"Thanh toán : {Util.Money(total)}");
        sb.AppendLine("Trạng thái : Đã thanh toán");
        txtResult.Text = sb.ToString();

        RefreshSeats(); // làm mới sơ đồ ghế: ghế vừa đặt chuyển sang "Đã bán"

        // 3. Gửi email xác nhận sau khi đã thanh toán
        btnBook.Enabled = false;
        bar.Busy = true;
        status.Text = "Đang gửi email xác nhận tới " + email + "...";
        try
        {
            // Chuẩn hóa cấu hình SMTP kể cả khi dữ liệu cũ trong smtp.json còn khoảng trắng
            smtp.Host = (smtp.Host ?? "").Trim();
            smtp.User = (smtp.User ?? "").Trim();
            smtp.Password = StripWhitespace(smtp.Password);

            var posterPath = string.IsNullOrEmpty(movie.PosterFile)
                ? null : Path.Combine(Store.PostersDir, movie.PosterFile);
            await EmailService.SendConfirmationAsync(smtp, name, email, movie.Title, room, seats, total, posterPath);
            status.Text = "Đã thanh toán và gửi email xác nhận tới " + email;
            txtResult.AppendText(Environment.NewLine + "Đã gửi email xác nhận.");
        }
        catch (Exception ex)
        {
            var detail = new StringBuilder();
            if (ex is SmtpException se)
                detail.AppendLine($"StatusCode: {se.StatusCode}");

            for (var cur = ex; cur != null; cur = cur.InnerException)
                detail.AppendLine($"- {cur.GetType().Name}: {cur.Message}");

            status.Text = "Vé đã thanh toán nhưng gửi email thất bại.";
            MessageBox.Show("Vé đã thanh toán, nhưng gửi email thất bại:\n" + detail,
                "Lỗi gửi email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            bar.Busy = false;
            bar.Value = 0;
            btnBook.Enabled = true;
        }
    }

    static string StripWhitespace(string s)
        => new string((s ?? "").Where(c => !char.IsWhiteSpace(c)).ToArray());

    static bool IsValidEmail(string s)
    {
        try { var a = new MailAddress(s); return a.Address == s && s.Contains('.'); }
        catch { return false; }
    }

    // =====================================================================
    //  HỘP THOẠI XÁC NHẬN THANH TOÁN
    // =====================================================================
    bool ShowPaymentDialog(
        Movie movie, string customerName, string customerEmail,
        int room, List<string> seats, decimal basePrice, decimal total)
    {
        using var posterImg = LoadPoster(movie) ?? Placeholder(movie.Title);
        using var f = new Form
        {
            Text = "Xác nhận thanh toán",
            ClientSize = new Size(520, 470),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            BackColor = Bg,
            ForeColor = TextMain,
            Font = new Font("Segoe UI", 9f),
        };

        var accentLine = new Panel { Left = 0, Top = 0, Width = 520, Height = 4, BackColor = Accent };
        var header = new Panel { Left = 0, Top = 4, Width = 520, Height = 48, BackColor = CardBg };
        header.Controls.Add(new Label
        {
            Left = 20,
            Top = 11,
            Width = 480,
            Height = 26,
            Text = "XÁC NHẬN THANH TOÁN",
            ForeColor = Gold,
            Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
        });

        var posterBox = new PictureBox
        {
            Left = 20,
            Top = 68,
            Width = 104,
            Height = 152,
            BackColor = Color.Black,
            SizeMode = PictureBoxSizeMode.Zoom,
            Image = posterImg,
        };

        var lblTitle = new Label
        {
            Left = 140,
            Top = 66,
            Width = 360,
            Height = 46,
            Text = movie.Title,
            ForeColor = Gold,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            AutoEllipsis = true,
        };

        Label InfoLine(string text, int top) => new()
        {
            Left = 140,
            Top = top,
            Width = 360,
            Height = 22,
            Text = text,
            ForeColor = TextMain,
            Font = new Font("Segoe UI", 9.5f),
            AutoEllipsis = true,
        };

        var lblCust = InfoLine($"Khách hàng: {customerName}", 116);
        var lblMail = InfoLine($"Email: {customerEmail}", 138);
        var lblRoom = InfoLine($"Phòng chiếu: {room}", 160);
        var lblCount = InfoLine($"Số lượng vé: {seats.Count} vé ({string.Join(", ", seats)})", 182);
        var lblBase = InfoLine($"Giá vé chuẩn: {Util.Money(basePrice)}", 204);

        var capTickets = Caption("CHI TIẾT VÉ ĐÃ ĐẶT", 20, 236);
        var ticketDetails = new StringBuilder();
        foreach (var s in seats)
        {
            var factor = Seats.Tier(s).Factor;
            var tierLabel = factor < 1m ? "Vớt (1/4)" : factor > 1m ? "VIP (x2)" : "Thường";
            ticketDetails.AppendLine($"Ghế {s,-3} | {tierLabel,-10} | {Util.Money(Seats.Price(basePrice, s))}");
        }

        var txtDetails = new TextBox
        {
            Left = 20,
            Top = 256,
            Width = 480,
            Height = 82,
            Multiline = true,
            ReadOnly = true,
            TabStop = false,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Color.FromArgb(14, 16, 26),
            ForeColor = Color.FromArgb(140, 230, 170),
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Consolas", 9.5f),
            Text = ticketDetails.ToString().TrimEnd(),
        };

        var totalBox = new Panel { Left = 20, Top = 350, Width = 480, Height = 48, BackColor = CardBg };
        totalBox.Controls.Add(new Label
        {
            Left = 14,
            Top = 15,
            AutoSize = true,
            Text = "SỐ TIỀN CẦN THANH TOÁN",
            ForeColor = TextDim,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
        });
        totalBox.Controls.Add(new Label
        {
            Left = 210,
            Top = 8,
            Width = 256,
            Height = 32,
            Text = Util.Money(total),
            ForeColor = Gold,
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleRight,
        });

        var btnCancel = MakeButton("Hủy", Color.FromArgb(72, 76, 98), 140);
        btnCancel.Left = 20; btnCancel.Top = 412; btnCancel.Height = 42;
        btnCancel.Margin = Padding.Empty; btnCancel.DialogResult = DialogResult.Cancel;

        var btnPaid = MakeButton("Đã thanh toán", SeatSalvage, 326);
        btnPaid.Left = 174; btnPaid.Top = 412; btnPaid.Height = 42;
        btnPaid.Margin = Padding.Empty; btnPaid.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        btnPaid.DialogResult = DialogResult.OK;

        f.Controls.AddRange(new Control[]
        {
            accentLine, header, posterBox, lblTitle, lblCust, lblMail, lblRoom, lblCount, lblBase,
            capTickets, txtDetails, totalBox, btnCancel, btnPaid,
        });
        f.CancelButton = btnCancel;
        f.Shown += (_, _) => f.ActiveControl = null; // tránh tự bôi đen ô chi tiết vé khi vừa mở

        return f.ShowDialog(this) == DialogResult.OK;
    }

    // =====================================================================
    //  CẬP NHẬT PHIM TỪ WEBSITE (ProgressBar)
    // =====================================================================
    async void BtnUpdate_Click(object sender, EventArgs e)
    {
        btnUpdate.Enabled = false;
        bar.Busy = false;
        bar.Value = 0;

        var progress = new Progress<(int done, int total, string message)>(t =>
        {
            bar.Maximum = Math.Max(1, t.total);
            bar.Value = Math.Min(t.done, bar.Maximum);
            status.Text = t.message;
        });

        try
        {
            var list = await BetaScraper.ScrapeAsync(progress);
            if (list.Count == 0)
            {
                MessageBox.Show("Không tìm thấy phim nào. Có thể website đã đổi giao diện - cần chỉnh BetaScraper.cs.");
                return;
            }
            movies = list;
            Store.SaveMovies(movies); // lưu JSON
            RenderMovies();
            selected = null; selectedInfo = null;
            lblMovie.Text = "Chọn một phim ở danh sách bên trái";
            lblInfo.Text = "";
            cboRoom.Items.Clear();
            RefreshSeats();
        }
        catch (Exception ex)
        {
            status.Text = "Lỗi khi lấy dữ liệu.";
            MessageBox.Show("Không lấy được dữ liệu từ website:\n" + ex.Message);
        }
        finally { btnUpdate.Enabled = true; }
    }

    // =====================================================================
    //  THỐNG KÊ output5.txt (kế thừa phiên bản 2)
    // =====================================================================
    async void BtnStats_Click(object sender, EventArgs e)
    {
        if (movies.Count == 0) { MessageBox.Show("Chưa có phim nào để thống kê."); return; }
        btnStats.Enabled = false;
        bar.Busy = false;
        bar.Maximum = movies.Count;
        bar.Value = 0;

        var snapshot = movies.ToList();
        var progress = new Progress<int>(v =>
        {
            bar.Value = Math.Min(v, bar.Maximum);
            status.Text = $"Đang thống kê {v}/{bar.Maximum}...";
        });

        try
        {
            var path = Path.Combine(Store.Dir, "output5.txt");
            await Task.Run(() =>
            {
                var rows = new List<(string Title, int Sold, int Left, double Rate, decimal Revenue)>();
                int done = 0;
                foreach (var m in snapshot)
                {
                    var info = Store.FindPrice(prices, m.Title);
                    int capacity = info.Rooms.Count * Seats.All.Length, cnt = 0;
                    decimal rev = 0;
                    foreach (var room in info.Rooms)
                        foreach (var seat in SoldSet(m.Title, room))
                        { cnt++; rev += Seats.Price(info.BasePrice, seat); }
                    rows.Add((m.Title, cnt, capacity - cnt, capacity == 0 ? 0 : 100.0 * cnt / capacity, rev));
                    ((IProgress<int>)progress).Report(++done);
                }

                var ranked = rows.OrderByDescending(r => r.Revenue).ToList();
                var sb = new StringBuilder();
                for (int i = 0; i < ranked.Count; i++)
                {
                    var r = ranked[i];
                    sb.AppendLine($"Tên phim: {r.Title}");
                    sb.AppendLine($"Số lượng vé bán ra: {r.Sold}");
                    sb.AppendLine($"Số lượng vé tồn: {r.Left}");
                    sb.AppendLine($"Tỉ lệ vé bán ra: {r.Rate:0.##}%");
                    sb.AppendLine($"Doanh thu: {Util.Money(r.Revenue)}");
                    sb.AppendLine($"Xếp hạng doanh thu: {i + 1}");
                    sb.AppendLine();
                }
                File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
            });
            status.Text = "Đã xuất thống kê: " + path;
            MessageBox.Show("Đã xuất file:\n" + path);
        }
        catch (Exception ex) { MessageBox.Show("Lỗi xuất thống kê: " + ex.Message); }
        finally { btnStats.Enabled = true; }
    }

    // =====================================================================
    //  CẤU HÌNH EMAIL
    // =====================================================================
    void ShowSmtpDialog()
    {
        using var f = new Form
        {
            Text = "Cấu hình email gửi vé",
            Size = new Size(470, 440),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
        };

        TextBox Add(string label, int top, string value, bool pwd = false)
        {
            f.Controls.Add(new Label { Left = 12, Top = top, AutoSize = true, Text = label });
            var t = new TextBox { Left = 12, Top = top + 20, Width = 420, Text = value, UseSystemPasswordChar = pwd };
            f.Controls.Add(t);
            return t;
        }

        var host = Add("SMTP host (Gmail: smtp.gmail.com)", 8, smtp.Host);
        var port = Add("Cổng (587)", 56, smtp.Port.ToString());
        var user = Add("Email gửi (tài khoản đăng nhập)", 104, smtp.User);
        var pass = Add("Mật khẩu ứng dụng (Gmail App Password)", 152, smtp.Password, true);
        var from = Add("Tên hiển thị người gửi", 200, smtp.FromName);
        var slogan = Add("Slogan / lời chúc trong email", 248, smtp.Slogan);
        var bg = new CheckBox { Left = 12, Top = 296, AutoSize = true, Text = "Dùng poster làm nền email", Checked = smtp.PosterAsBackground };
        var ok = new Button { Left = 232, Top = 340, Width = 100, Height = 32, Text = "Lưu", DialogResult = DialogResult.OK };
        var cancel = new Button { Left = 340, Top = 340, Width = 92, Height = 32, Text = "Huỷ", DialogResult = DialogResult.Cancel };
        f.Controls.AddRange(new Control[] { bg, ok, cancel });
        f.AcceptButton = ok; f.CancelButton = cancel;

        if (f.ShowDialog(this) != DialogResult.OK) return;

        smtp.Host = host.Text.Trim();
        smtp.Port = int.TryParse(port.Text.Trim(), out var p) && p is >= 1 and <= 65535 ? p : 587;
        smtp.User = user.Text.Trim();
        smtp.Password = StripWhitespace(pass.Text);
        smtp.FromName = from.Text.Trim();
        smtp.Slogan = slogan.Text.Trim();
        smtp.PosterAsBackground = bg.Checked;
        Store.SaveSmtp(smtp);
        status.Text = "Đã lưu cấu hình email.";
    }
}