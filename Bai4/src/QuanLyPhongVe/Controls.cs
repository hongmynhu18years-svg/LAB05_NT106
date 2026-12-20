using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace QuanLyPhongVe;

/// <summary>Panel tô nền gradient (dùng cho thanh tiêu đề).</summary>
public class GradientPanel : Panel
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color From { get; set; } = Color.FromArgb(110, 10, 40);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color To { get; set; } = Color.FromArgb(229, 56, 59);

    public GradientPanel() { DoubleBuffered = true; }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width <= 0 || Height <= 0) return;
        using var br = new LinearGradientBrush(ClientRectangle, From, To, LinearGradientMode.Horizontal);
        e.Graphics.FillRectangle(br, ClientRectangle);
        base.OnPaint(e);
    }
}

/// <summary>ProgressBar phẳng, có màu gradient; Busy = true thì chạy hiệu ứng "đang xử lý".</summary>
public class FlatProgressBar : ProgressBar
{
    readonly System.Windows.Forms.Timer timer = new() { Interval = 25 };
    int pos;
    bool busy;

    public FlatProgressBar()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        timer.Tick += (_, _) => { pos = (pos + 8) % (Math.Max(Width, 1) + 120); Invalidate(); };
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Busy
    {
        get => busy;
        set { busy = value; if (value) timer.Start(); else timer.Stop(); Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new int Value
    {
        get => base.Value;
        set { base.Value = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new int Maximum
    {
        get => base.Maximum;
        set { base.Maximum = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Color.FromArgb(40, 44, 66));
        var rc = ClientRectangle;
        if (rc.Width <= 0 || rc.Height <= 0) return;

        Rectangle fill;
        if (busy) fill = new Rectangle(pos - 120, 0, 120, rc.Height);
        else
        {
            int range = Math.Max(1, base.Maximum - Minimum);
            int w = (int)((long)rc.Width * (base.Value - Minimum) / range);
            fill = new Rectangle(0, 0, w, rc.Height);
        }
        if (fill.Width <= 0) return;

        using var br = new LinearGradientBrush(
            new Rectangle(fill.X, fill.Y, Math.Max(1, fill.Width), fill.Height),
            Color.FromArgb(38, 166, 114), Color.FromArgb(255, 196, 61), LinearGradientMode.Horizontal);
        g.FillRectangle(br, fill);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) timer.Dispose();
        base.Dispose(disposing);
    }
}

/// <summary>Thẻ phim tự vẽ toàn bộ nội dung (poster, tên, giá, link) nên không bị che hay lệch bố cục.</summary>
public class MovieCard : Control
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Image Poster { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Title { get; set; } = "";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Meta { get; set; } = "";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Url { get; set; } = "";

    public event EventHandler Picked;
    public event EventHandler LinkClicked;
    public event EventHandler PosterDoubleClicked;

    bool selected, hover, overLink;
    Rectangle linkRect;
    static readonly Rectangle PosterRect = new(16, 9, 82, 120);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Selected { get => selected; set { selected = value; Invalidate(); } }

    public MovieCard()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
        Height = 138;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;

        var bg = selected ? Color.FromArgb(104, 30, 58) : hover ? Color.FromArgb(48, 54, 88) : Color.FromArgb(34, 38, 60);
        using (var br = new SolidBrush(bg)) g.FillRectangle(br, ClientRectangle);
        using (var br = new SolidBrush(Color.FromArgb(229, 56, 59))) g.FillRectangle(br, 0, 0, 5, Height);

        // poster (giữ đúng tỉ lệ, nền đen)
        g.FillRectangle(Brushes.Black, PosterRect);
        if (Poster != null && Poster.Width > 0 && Poster.Height > 0)
        {
            float s = Math.Min((float)PosterRect.Width / Poster.Width, (float)PosterRect.Height / Poster.Height);
            int w = (int)(Poster.Width * s), h = (int)(Poster.Height * s);
            g.DrawImage(Poster, PosterRect.X + (PosterRect.Width - w) / 2, PosterRect.Y + (PosterRect.Height - h) / 2, w, h);
        }

        int tx = 112, tw = Width - tx - 14;
        if (tw < 60) return;

        // tên phim: tự thu nhỏ chữ cho đến khi vừa khung (tối đa 3 dòng)
        var titleRect = new RectangleF(tx, 10, tw, 58);
        using (var sf = new StringFormat { Trimming = StringTrimming.EllipsisWord })
        {
            float size = 11f;
            Font f;
            while (true)
            {
                f = new Font("Segoe UI", size, FontStyle.Bold);
                var sz = g.MeasureString(Title, f, tw, sf);
                if (sz.Height <= titleRect.Height || size <= 7.5f) break;
                f.Dispose();
                size -= 0.5f;
            }
            using (f) g.DrawString(Title, f, Brushes.White, titleRect, sf);
        }

        using (var ef = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
        {
            using var mf = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            using var gold = new SolidBrush(Color.FromArgb(255, 196, 61));
            g.DrawString(Meta, mf, gold, new RectangleF(tx, 76, tw, 18), ef);

            linkRect = new Rectangle(tx, 102, tw, 20);
            using var lf = new Font("Segoe UI", 8f, overLink ? FontStyle.Underline : FontStyle.Regular);
            using var blue = new SolidBrush(overLink ? Color.White : Color.FromArgb(110, 170, 255));
            g.DrawString(Url, lf, blue, linkRect, ef);
        }
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; overLink = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        bool o = linkRect.Contains(e.Location);
        if (o != overLink) { overLink = o; Invalidate(); }
        base.OnMouseMove(e);
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        if (linkRect.Contains(e.Location)) LinkClicked?.Invoke(this, EventArgs.Empty); // mở trang chi tiết phim
        else Picked?.Invoke(this, EventArgs.Empty);                                  // chọn phim để đặt vé
        base.OnMouseClick(e);
    }

    protected override void OnMouseDoubleClick(MouseEventArgs e)
    {
        if (PosterRect.Contains(e.Location)) PosterDoubleClicked?.Invoke(this, EventArgs.Empty);
        base.OnMouseDoubleClick(e);
    }
}