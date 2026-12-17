using ApartmanAidat.Data;

namespace ApartmanAidat.Helpers;

public static class FotografHelper
{
    /// <summary>
    /// Verilen resmi fotograflar/ klasörüne kopyalar, dosya adını döner.
    /// </summary>
    public static string KopyalaVeKaydet(string kaynakDosya, int daireId)
    {
        if (!File.Exists(kaynakDosya)) return "";

        var uzanti = Path.GetExtension(kaynakDosya).ToLower();
        if (uzanti != ".jpg" && uzanti != ".jpeg" && uzanti != ".png" && uzanti != ".bmp")
            throw new Exception("Desteklenmeyen resim formatı. JPG, PNG veya BMP kullanın.");

        var hedefAd = $"daire_{daireId}_{DateTime.Now:yyyyMMddHHmmss}{uzanti}";
        var hedefYol = Path.Combine(Database.FotograflarKlasoru, hedefAd);
        File.Copy(kaynakDosya, hedefYol, overwrite: true);
        return hedefAd; // sadece dosya adı, tam yol değil
    }

    public static string TamYol(string dosyaAdi)
    {
        if (string.IsNullOrWhiteSpace(dosyaAdi)) return "";
        return Path.Combine(Database.FotograflarKlasoru, dosyaAdi);
    }

    public static Image? Yukle(string dosyaAdi)
    {
        var yol = TamYol(dosyaAdi);
        if (string.IsNullOrWhiteSpace(yol) || !File.Exists(yol)) return null;
        try
        {
            // Dosyayı kilitlemeden okumak için byte dizisine alıp ondan oluştur
            using var fs = new FileStream(yol, FileMode.Open, FileAccess.Read);
            return Image.FromStream(fs);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Yuvarlak (dairesel) avatar oluşturur. Resim yoksa baş harflerle renkli daire çizer.
    /// </summary>
    public static Bitmap AvatarOlustur(string? dosyaAdi, string adSoyad, int boyut, Color arkaplanRenk)
    {
        var bmp = new Bitmap(boyut, boyut);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

        var img = Yukle(dosyaAdi ?? "");
        if (img != null)
        {
            using (img)
            using (var brush = new TextureBrush(YeniBoyutla(img, boyut, boyut)))
            {
                g.FillEllipse(brush, 0, 0, boyut, boyut);
            }
        }
        else
        {
            // Baş harflerle renkli daire
            using var brush = new SolidBrush(arkaplanRenk);
            g.FillEllipse(brush, 0, 0, boyut, boyut);

            var bh = BasHarfler(adSoyad);
            if (!string.IsNullOrEmpty(bh))
            {
                using var f = new Font("Segoe UI", boyut * 0.35f, FontStyle.Bold);
                using var fb = new SolidBrush(Color.White);
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(bh, f, fb, new RectangleF(0, 0, boyut, boyut), sf);
            }
        }
        return bmp;
    }

    private static Bitmap YeniBoyutla(Image kaynak, int genislik, int yukseklik)
    {
        var bmp = new Bitmap(genislik, yukseklik);
        using var g = Graphics.FromImage(bmp);
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        // Kırpılarak doldur (cover)
        var kaynakOran = (float)kaynak.Width / kaynak.Height;
        var hedefOran = (float)genislik / yukseklik;
        int kx, ky, kw, kh;
        if (kaynakOran > hedefOran)
        {
            kh = kaynak.Height;
            kw = (int)(kaynak.Height * hedefOran);
            kx = (kaynak.Width - kw) / 2;
            ky = 0;
        }
        else
        {
            kw = kaynak.Width;
            kh = (int)(kaynak.Width / hedefOran);
            kx = 0;
            ky = (kaynak.Height - kh) / 2;
        }
        g.DrawImage(kaynak, new Rectangle(0, 0, genislik, yukseklik), new Rectangle(kx, ky, kw, kh), GraphicsUnit.Pixel);
        return bmp;
    }

    private static string BasHarfler(string adSoyad)
    {
        if (string.IsNullOrWhiteSpace(adSoyad)) return "?";
        var parcalar = adSoyad.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parcalar.Length == 0) return "?";
        if (parcalar.Length == 1) return parcalar[0][..1].ToUpper();
        return (parcalar[0][..1] + parcalar[^1][..1]).ToUpper();
    }

    public static Color IsmeGoreRenk(string ad)
    {
        // İsme göre tutarlı renk üret (her isim her zaman aynı rengi alır)
        Color[] renkler = {
            Color.FromArgb(52, 152, 219),   // Mavi
            Color.FromArgb(155, 89, 182),   // Mor
            Color.FromArgb(26, 188, 156),   // Turkuaz
            Color.FromArgb(241, 196, 15),   // Sarı
            Color.FromArgb(230, 126, 34),   // Turuncu
            Color.FromArgb(231, 76, 60),    // Kırmızı
            Color.FromArgb(46, 204, 113),   // Yeşil
            Color.FromArgb(149, 165, 166),  // Gri
        };
        if (string.IsNullOrEmpty(ad)) return renkler[0];
        return renkler[Math.Abs(ad.GetHashCode()) % renkler.Length];
    }
}
