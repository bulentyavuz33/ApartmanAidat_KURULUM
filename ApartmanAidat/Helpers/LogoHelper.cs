namespace ApartmanAidat.Helpers;

public static class LogoHelper
{
    private static Image? _logoCache;
    private static Icon? _iconCache;

    public static string LogoYolu =>
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo.png");

    public static string IconYolu =>
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "app.ico");

    /// <summary>
    /// Logo görselini yükler (cache'li). Dosya yoksa null döner.
    /// </summary>
    public static Image? Yukle()
    {
        if (_logoCache != null) return _logoCache;
        try
        {
            if (File.Exists(LogoYolu))
            {
                using var fs = new FileStream(LogoYolu, FileMode.Open, FileAccess.Read);
                _logoCache = Image.FromStream(fs);
                return _logoCache;
            }
        }
        catch { }
        return null;
    }

    /// <summary>
    /// Form Icon'u olarak kullanılacak Icon yükler.
    /// </summary>
    public static Icon? IkonYukle()
    {
        if (_iconCache != null) return _iconCache;
        try
        {
            if (File.Exists(IconYolu))
            {
                _iconCache = new Icon(IconYolu);
                return _iconCache;
            }
        }
        catch { }
        return null;
    }

    /// <summary>
    /// Belirli boyutta yeniden boyutlandırılmış logo döner.
    /// </summary>
    public static Image? BoyutluYukle(int genislik, int yukseklik)
    {
        var orj = Yukle();
        if (orj == null) return null;
        try
        {
            var bmp = new Bitmap(genislik, yukseklik);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            g.DrawImage(orj, 0, 0, genislik, yukseklik);
            return bmp;
        }
        catch { return null; }
    }
}
