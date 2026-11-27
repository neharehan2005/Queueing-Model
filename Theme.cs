using System.Drawing.Drawing2D;

namespace QueueingModel;

/// <summary>Colours and fonts used everywhere, so the whole app looks consistent.</summary>
static class Theme
{
    public static readonly Color Navy = Color.FromArgb(23, 52, 92);
    public static readonly Color Accent = Color.FromArgb(37, 99, 235);
    public static readonly Color AccentSoft = Color.FromArgb(232, 240, 254);
    public static readonly Color Bg = Color.FromArgb(243, 246, 250);
    public static readonly Color Surface = Color.White;
    public static readonly Color Tile = Color.FromArgb(246, 248, 252);
    public static readonly Color Border = Color.FromArgb(214, 220, 229);
    public static readonly Color Text = Color.FromArgb(31, 41, 55);
    public static readonly Color Muted = Color.FromArgb(100, 110, 125);
    public static readonly Color Good = Color.FromArgb(21, 128, 61);
    public static readonly Color Warn = Color.FromArgb(180, 83, 9);
    public static readonly Color Bad = Color.FromArgb(185, 28, 28);
    public static readonly Color BadBg = Color.FromArgb(254, 226, 226);

    public static Font F(float size, FontStyle style = FontStyle.Regular) => new Font("Segoe UI", size, style);
}

/// <summary>White panel with a thin border (a "card").</summary>
class Card : Panel
{
    public Card()
    {
        BackColor = Theme.Surface;
        Padding = new Padding(1);
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(Theme.Border);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}

/// <summary>Horizontal bar showing server utilization. Colour AND text show the status (not colour alone).</summary>
class UtilBar : Panel
{
    double? rho;

    public UtilBar() { DoubleBuffered = true; BackColor = Theme.Surface; }

    public void SetRho(double? r) { rho = r; Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 8 || Height < 8) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = RoundRect(rect, Height / 2 - 1);
        using (var bg = new SolidBrush(Color.FromArgb(229, 233, 240))) g.FillPath(bg, path);
        if (rho.HasValue)
        {
            double v = Math.Clamp(rho.Value, 0, 1);
            int w = (int)Math.Round(v * rect.Width);
            Color c = v < 0.7 ? Theme.Good : v < 0.9 ? Theme.Warn : Theme.Bad;
            g.SetClip(path);
            using (var br = new SolidBrush(c)) g.FillRectangle(br, 0, 0, w, Height);
            g.ResetClip();
        }
    }

    static GraphicsPath RoundRect(Rectangle r, int radius)
    {
        int d = radius * 2;
        var gp = new GraphicsPath();
        gp.AddArc(r.X, r.Y, d, d, 180, 90);
        gp.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        gp.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        gp.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        gp.CloseFigure();
        return gp;
    }
}
