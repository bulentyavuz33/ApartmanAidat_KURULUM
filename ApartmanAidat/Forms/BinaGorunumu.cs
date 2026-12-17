using ApartmanAidat.Data;
using ApartmanAidat.Helpers;
using ApartmanAidat.Models;
using System.Drawing.Drawing2D;

namespace ApartmanAidat.Forms;

/// <summary>
/// Apartmanı kat ve daire bazlı görsel olarak çizen kontrol.
/// Her kat, kattaki dairelere bölünür ve her dairede ad-soyad + bakiye renk durumu görünür.
/// </summary>
public class BinaGorunumu : Panel
{
    private List<Daire> _daireler = new();
    private Dictionary<int, decimal> _bakiyeler = new();
    private Dictionary<Rectangle, int> _daireRectMap = new(); // tıklama için
    private int _hoverDaireId = -1;

    public event Action<int>? DaireTiklandi;

    public BinaGorunumu()
    {
        DoubleBuffered = true;
        BackColor = Color.FromArgb(135, 180, 220); // gökyüzü mavisi
        Cursor = Cursors.Hand;

        MouseClick += BinaGorunumu_MouseClick;
        MouseMove += BinaGorunumu_MouseMove;
        MouseLeave += (_, _) => { _hoverDaireId = -1; Invalidate(); };
    }

    public void Yenile()
    {
        _daireler = DaireRepo.Hepsi();
        _bakiyeler.Clear();
        foreach (var d in _daireler)
            _bakiyeler[d.Id] = AidatRepo.DaireBakiye(d.Id);
        Invalidate();
    }

    private void BinaGorunumu_MouseClick(object? sender, MouseEventArgs e)
    {
        foreach (var kvp in _daireRectMap)
        {
            if (kvp.Key.Contains(e.Location))
            {
                DaireTiklandi?.Invoke(kvp.Value);
                return;
            }
        }
    }

    private void BinaGorunumu_MouseMove(object? sender, MouseEventArgs e)
    {
        int yeniHover = -1;
        foreach (var kvp in _daireRectMap)
        {
            if (kvp.Key.Contains(e.Location))
            {
                yeniHover = kvp.Value;
                break;
            }
        }
        if (yeniHover != _hoverDaireId)
        {
            _hoverDaireId = yeniHover;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        _daireRectMap.Clear();

        // Gökyüzü gradient
        using (var skyBrush = new LinearGradientBrush(
            new Rectangle(0, 0, Width, Height),
            Color.FromArgb(120, 180, 230),
            Color.FromArgb(180, 215, 240),
            LinearGradientMode.Vertical))
        {
            g.FillRectangle(skyBrush, 0, 0, Width, Height);
        }

        // Tanımlı yapı bilgilerini al
        int tanimliKat = AyarRepo.ToplamKat;
        int tanimliKatBasi = AyarRepo.KatBasinaDaire;
        int tanimliDukkan = AyarRepo.ZeminDukkanSayisi;
        bool yapiTanimli = (tanimliKat > 0 && tanimliKatBasi > 0) || tanimliDukkan > 0;

        // Daire yoksa ve yapı da tanımlı değilse mesaj göster
        if (_daireler.Count == 0 && !yapiTanimli)
        {
            using var f = new Font("Segoe UI", 14f);
            using var br = new SolidBrush(Color.White);
            var msg = "Henüz daire/yapı bilgisi tanımlanmamış.\n\n" +
                      "Ayarlar'dan apartman yapısını tanımlayın\n" +
                      "veya Daireler sekmesinden daire ekleyin.";
            var sz = g.MeasureString(msg, f);
            g.DrawString(msg, f, br, (Width - sz.Width) / 2, (Height - sz.Height) / 2);
            return;
        }

        // Hem kayıtlı daireleri hem tanımlı boş pozisyonları birleştir
        var katSozlugu = new Dictionary<int, List<Daire?>>();

        // Tanımlı yapı varsa: zemin+dükkan ve tüm katları oluştur
        if (yapiTanimli)
        {
            // Zemin kat (dükkanlar varsa)
            if (tanimliDukkan > 0)
            {
                katSozlugu[0] = new List<Daire?>();
                for (int i = 0; i < tanimliDukkan; i++)
                    katSozlugu[0].Add(null); // önce hepsi boş yer tutucu
            }
            // Üst katlar
            for (int k = 1; k <= tanimliKat; k++)
            {
                katSozlugu[k] = new List<Daire?>();
                for (int i = 0; i < tanimliKatBasi; i++)
                    katSozlugu[k].Add(null);
            }
        }

        // Kayıtlı daireleri yerleştir
        foreach (var d in _daireler)
        {
            if (!katSozlugu.ContainsKey(d.Kat))
                katSozlugu[d.Kat] = new List<Daire?>();

            // Boş slot bul, doldur; yoksa sona ekle
            int bosIdx = katSozlugu[d.Kat].FindIndex(x => x == null);
            if (bosIdx >= 0)
                katSozlugu[d.Kat][bosIdx] = d;
            else
                katSozlugu[d.Kat].Add(d);
        }

        // Üstten alta sırala
        var katlar = katSozlugu.OrderByDescending(k => k.Key).ToList();

        int enYuksekKat = katlar.Max(k => k.Key);
        int enDusukKat = katlar.Min(k => k.Key);
        int toplamKat = enYuksekKat - enDusukKat + 1;
        int maxDairePerKat = katlar.Max(k => k.Value.Count);

        // Bina boyut hesabı - ekrana sığacak şekilde
        int marginX = 60;
        int marginUst = 30;
        int zeminYukseklik = 60; // alttaki zemin/kaldırım çizimi
        int catiYukseklik = 50;

        int kullanilabilirYukseklik = Height - marginUst - zeminYukseklik - catiYukseklik - 30;
        int kullanilabilirGenislik = Width - 2 * marginX;

        // İdeal daire boyutu
        int idealDaireGenislik = 180;
        int idealDaireYukseklik = 110;

        // Sığmıyorsa küçült
        int daireGenislik = Math.Min(idealDaireGenislik, (kullanilabilirGenislik - 40) / Math.Max(1, maxDairePerKat));
        int daireYukseklik = Math.Min(idealDaireYukseklik, kullanilabilirYukseklik / Math.Max(1, toplamKat));
        daireGenislik = Math.Max(daireGenislik, 90);
        daireYukseklik = Math.Max(daireYukseklik, 70);

        // Bina toplam boyutu
        int binaGenislik = maxDairePerKat * daireGenislik + 20;
        int binaYukseklik = toplamKat * daireYukseklik;
        int binaX = (Width - binaGenislik) / 2;
        int binaY = marginUst + catiYukseklik;

        // ÇATI çiz
        CizÇati(g, binaX, binaY, binaGenislik, catiYukseklik);

        // KATLARI çiz (üstten alta)
        int y = binaY;
        foreach (var kat in katlar)
        {
            CizKat(g, binaX, y, binaGenislik, daireYukseklik, kat.Key, kat.Value, daireGenislik);
            y += daireYukseklik;
        }

        // ZEMİN/KALDIRIM çiz
        CizZemin(g, binaX, y, binaGenislik, zeminYukseklik);

        // BİNA ADI tabela
        CizTabela(g, binaX, y - 5, binaGenislik);

        // LEGEND
        CizLegend(g);
    }

    private void CizÇati(Graphics g, int x, int y, int genislik, int catiYukseklik)
    {
        // Üçgen çatı
        var catiNokta = new Point[]
        {
            new(x - 10, y),
            new(x + genislik / 2, y - catiYukseklik),
            new(x + genislik + 10, y)
        };
        using (var br = new LinearGradientBrush(
            new Rectangle(x, y - catiYukseklik, genislik, catiYukseklik),
            Color.FromArgb(140, 60, 40),
            Color.FromArgb(100, 40, 25),
            LinearGradientMode.Vertical))
        {
            g.FillPolygon(br, catiNokta);
        }
        using (var pen = new Pen(Color.FromArgb(70, 30, 20), 2))
        {
            g.DrawPolygon(pen, catiNokta);
        }

        // Baca
        var baca = new Rectangle(x + genislik - 50, y - catiYukseklik + 5, 22, 35);
        using (var br = new SolidBrush(Color.FromArgb(120, 70, 50)))
            g.FillRectangle(br, baca);
        using (var pen = new Pen(Color.FromArgb(70, 30, 20), 1.5f))
            g.DrawRectangle(pen, baca);
    }

    private void CizKat(Graphics g, int x, int y, int genislik, int yukseklik, int katNo, List<Daire?> daireler, int daireGenislik)
    {
        // Kat arka planı (taş/beton dokulu)
        var katRect = new Rectangle(x, y, genislik, yukseklik);
        using (var br = new LinearGradientBrush(katRect,
            Color.FromArgb(245, 235, 215),
            Color.FromArgb(220, 210, 190),
            LinearGradientMode.Vertical))
        {
            g.FillRectangle(br, katRect);
        }

        // Kat numarası (sol kenarda)
        string katEtiket = katNo == 0 ? "Z" : katNo < 0 ? $"B{-katNo}" : katNo.ToString();
        using (var katFont = new Font("Segoe UI", 11f, FontStyle.Bold))
        using (var katBr = new SolidBrush(Color.FromArgb(100, 80, 60)))
        {
            var katSz = g.MeasureString(katEtiket, katFont);
            g.DrawString(katEtiket, katFont, katBr, x - 35, y + (yukseklik - katSz.Height) / 2);
        }

        // Daireleri sıralı yerleştir (boş olmayanları sıralayıp, boşlukları koruyalım)
        // Null'lar olduğu yerde kalsın, kayıtlılar daire no'ya göre sırala
        var siralanmis = new List<Daire?>(daireler);
        // Sadece dolu olanları sıralayalım, boş slotları korumak için ayrı işlem
        var dolular = siralanmis.Where(d => d != null).Cast<Daire>()
            .OrderBy(d => int.TryParse(d.DaireNo, out var n) ? n : 99999)
            .ThenBy(d => d.DaireNo).ToList();
        var sirali = new List<Daire?>();
        int doluIdx = 0;
        for (int i = 0; i < siralanmis.Count; i++)
        {
            if (siralanmis[i] == null)
                sirali.Add(null);
            else if (doluIdx < dolular.Count)
                sirali.Add(dolular[doluIdx++]);
        }

        int daireX = x + 10;
        foreach (var d in sirali)
        {
            CizDaire(g, daireX, y + 5, daireGenislik - 4, yukseklik - 10, d, katNo);
            daireX += daireGenislik;
        }

        // Alt çizgi (kat ayırıcı)
        using (var pen = new Pen(Color.FromArgb(80, 60, 40), 1.5f))
        {
            g.DrawLine(pen, x, y + yukseklik, x + genislik, y + yukseklik);
        }
    }

    private void CizDaire(Graphics g, int x, int y, int genislik, int yukseklik, Daire? d, int katNo)
    {
        var rect = new Rectangle(x, y, genislik, yukseklik);

        // BOŞ DAİRE (tanımlanmış ama henüz kayıtlı değil)
        if (d == null)
        {
            // Soluk gri görünüm
            using (var br = new SolidBrush(Color.FromArgb(220, 220, 220)))
                g.FillRectangle(br, rect);

            // Çapraz çizgili pattern (boş olduğunu göstermek için)
            using (var pen = new Pen(Color.FromArgb(190, 190, 190), 1))
            {
                for (int i = -yukseklik; i < genislik; i += 12)
                {
                    g.DrawLine(pen, rect.X + i, rect.Y, rect.X + i + yukseklik, rect.Y + yukseklik);
                }
            }

            // Çerçeve (kesik çizgili)
            using (var pen = new Pen(Color.FromArgb(150, 150, 150), 1.5f))
            {
                pen.DashStyle = DashStyle.Dash;
                g.DrawRectangle(pen, rect);
            }

            // "BOŞ" yazısı
            using (var f = new Font("Segoe UI", 11f, FontStyle.Bold))
            using (var br = new SolidBrush(Color.FromArgb(120, 120, 120)))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("BOŞ", f, br, rect, sf);
            }

            // Alt yazı
            using (var f = new Font("Segoe UI", 7.5f))
            using (var br = new SolidBrush(Color.FromArgb(140, 140, 140)))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString("(kayıt yok)", f, br, new RectangleF(rect.X, rect.Bottom - 18, rect.Width, 14), sf);
            }
            return;
        }

        _daireRectMap[rect] = d.Id;

        // Durum rengi
        var bakiye = _bakiyeler.GetValueOrDefault(d.Id, 0);
        Color cerceveRenk, icRenk, camRenk;
        if (bakiye > 0.01m)
        {
            // BORÇLU - kırmızı
            cerceveRenk = Color.FromArgb(180, 40, 50);
            icRenk = Color.FromArgb(255, 230, 230);
            camRenk = Color.FromArgb(255, 200, 100); // ışık açık (camda sarı yansıma)
        }
        else if (bakiye < -0.01m)
        {
            // ALACAKLI - yeşil
            cerceveRenk = Color.FromArgb(35, 130, 60);
            icRenk = Color.FromArgb(225, 245, 230);
            camRenk = Color.FromArgb(140, 200, 230);
        }
        else
        {
            // TEMİZ - yeşil
            cerceveRenk = Color.FromArgb(35, 130, 60);
            icRenk = Color.FromArgb(225, 245, 230);
            camRenk = Color.FromArgb(140, 200, 230);
        }

        // Hover efekti
        bool hover = _hoverDaireId == d.Id;
        if (hover)
        {
            using (var glow = new SolidBrush(Color.FromArgb(60, 255, 255, 100)))
                g.FillRectangle(glow, rect.X - 2, rect.Y - 2, rect.Width + 4, rect.Height + 4);
        }

        // Daire arka plan (duvar)
        using (var br = new SolidBrush(icRenk))
            g.FillRectangle(br, rect);

        // Çerçeve
        using (var pen = new Pen(cerceveRenk, hover ? 3f : 2f))
            g.DrawRectangle(pen, rect);

        // PENCERE çiz (üst kısımda)
        int pencereY = rect.Y + 6;
        int pencereYuk = Math.Min(28, rect.Height / 3);
        var pencereRect = new Rectangle(rect.X + 8, pencereY, rect.Width - 16, pencereYuk);
        using (var br = new SolidBrush(camRenk))
            g.FillRectangle(br, pencereRect);
        using (var pen = new Pen(Color.FromArgb(60, 40, 30), 1.5f))
        {
            g.DrawRectangle(pen, pencereRect);
            // Pencere çerçeve haçı
            g.DrawLine(pen, pencereRect.Left + pencereRect.Width / 2, pencereRect.Top,
                pencereRect.Left + pencereRect.Width / 2, pencereRect.Bottom);
            g.DrawLine(pen, pencereRect.Left, pencereRect.Top + pencereRect.Height / 2,
                pencereRect.Right, pencereRect.Top + pencereRect.Height / 2);
        }

        // DAİRE NO rozeti (sol üst)
        var noRect = new Rectangle(rect.X + 4, rect.Y + 4, 28, 18);
        using (var br = new SolidBrush(cerceveRenk))
            g.FillRectangle(br, noRect);
        using (var f = new Font("Segoe UI", 8f, FontStyle.Bold))
        using (var br = new SolidBrush(Color.White))
        {
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(d.DaireNo, f, br, noRect, sf);
        }

        // AD-SOYAD (alt kısımda)
        var ad = d.GoruntulenenAdSoyad;
        if (string.IsNullOrWhiteSpace(ad)) ad = "(Boş)";
        using (var f = new Font("Segoe UI", 8.5f, FontStyle.Bold))
        using (var br = new SolidBrush(Color.FromArgb(40, 30, 20)))
        {
            var sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };
            var adRect = new Rectangle(rect.X + 4, rect.Y + pencereY - rect.Y + pencereYuk + 4,
                rect.Width - 8, rect.Height - (pencereY - rect.Y + pencereYuk) - 22);
            g.DrawString(ad, f, br, adRect, sf);
        }

        // DAİRE TİPİ (varsa, en altta küçük)
        if (!string.IsNullOrEmpty(d.DaireTipi))
        {
            using var f = new Font("Segoe UI", 7.5f);
            using var br = new SolidBrush(Color.FromArgb(120, 100, 80));
            var sf = new StringFormat { Alignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap };
            g.DrawString(d.DaireTipi, f, br, new RectangleF(rect.X, rect.Bottom - 16, rect.Width, 14), sf);
        }

        // BORÇ etiketi (varsa, sağ üst)
        if (bakiye > 0.01m)
        {
            string borcStr = $"{bakiye:N0}₺";
            using var f = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            var sz = g.MeasureString(borcStr, f);
            var borcRect = new RectangleF(rect.Right - sz.Width - 8, rect.Y + 4, sz.Width + 6, 16);
            using (var br = new SolidBrush(cerceveRenk))
                g.FillRectangle(br, borcRect.X, borcRect.Y, borcRect.Width, borcRect.Height);
            using (var br = new SolidBrush(Color.White))
                g.DrawString(borcStr, f, br, borcRect.X + 3, borcRect.Y + 1);
        }
    }

    private void CizZemin(Graphics g, int x, int y, int genislik, int yukseklik)
    {
        // Kaldırım (gri)
        var kaldirimRect = new Rectangle(0, y, Width, yukseklik);
        using (var br = new SolidBrush(Color.FromArgb(140, 145, 150)))
            g.FillRectangle(br, kaldirimRect);

        // Kaldırım taşları (çizgiler)
        using (var pen = new Pen(Color.FromArgb(110, 115, 120), 1))
        {
            for (int i = 0; i < Width; i += 40)
            {
                g.DrawLine(pen, i, y, i, y + yukseklik / 2);
            }
            g.DrawLine(pen, 0, y + yukseklik / 2, Width, y + yukseklik / 2);
        }

        // Yol (alt kısım, koyu gri)
        var yolY = y + yukseklik / 2;
        var yolRect = new Rectangle(0, yolY, Width, yukseklik / 2);
        using (var br = new SolidBrush(Color.FromArgb(70, 75, 80)))
            g.FillRectangle(br, yolRect);

        // Yol çizgileri (sarı kesik)
        using (var pen = new Pen(Color.FromArgb(255, 220, 50), 2f))
        {
            pen.DashStyle = DashStyle.Dash;
            g.DrawLine(pen, 0, yolY + yukseklik / 4, Width, yolY + yukseklik / 4);
        }

        // KAPI (binanın altında ortada)
        var kapiGenislik = 50;
        var kapiYukseklik = yukseklik - 5;
        var kapi = new Rectangle(x + genislik / 2 - kapiGenislik / 2, y, kapiGenislik, kapiYukseklik);
        using (var br = new LinearGradientBrush(kapi,
            Color.FromArgb(110, 70, 40),
            Color.FromArgb(70, 40, 20),
            LinearGradientMode.Vertical))
        {
            g.FillRectangle(br, kapi);
        }
        using (var pen = new Pen(Color.FromArgb(40, 25, 15), 2))
            g.DrawRectangle(pen, kapi);

        // Kapı kolu
        using (var br = new SolidBrush(Color.Gold))
            g.FillEllipse(br, kapi.Right - 10, kapi.Top + kapiYukseklik / 2 - 2, 5, 5);
    }

    private void CizTabela(Graphics g, int x, int y, int genislik)
    {
        var apartmanAdi = AyarRepo.ApartmanAdi;
        using var f = new Font("Segoe UI", 11f, FontStyle.Bold);
        var sz = g.MeasureString(apartmanAdi, f);
        var tabelaRect = new RectangleF(x + (genislik - sz.Width - 30) / 2, y - 25, sz.Width + 30, 22);

        using (var br = new SolidBrush(Color.FromArgb(50, 35, 25)))
            g.FillRectangle(br, tabelaRect.X, tabelaRect.Y, tabelaRect.Width, tabelaRect.Height);
        using (var pen = new Pen(Color.Gold, 1.5f))
            g.DrawRectangle(pen, tabelaRect.X, tabelaRect.Y, tabelaRect.Width, tabelaRect.Height);
        using (var br = new SolidBrush(Color.Gold))
        {
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(apartmanAdi, f, br, tabelaRect, sf);
        }
    }

    private void CizLegend(Graphics g)
    {
        int lx = Width - 200;
        int ly = 15;
        var bg = new Rectangle(lx, ly, 185, 75);
        using (var br = new SolidBrush(Color.FromArgb(220, 255, 255, 255)))
            g.FillRectangle(br, bg);
        using (var pen = new Pen(Color.FromArgb(180, 180, 180), 1))
            g.DrawRectangle(pen, bg);

        using var f = new Font("Segoe UI", 9f, FontStyle.Bold);
        using var fSmall = new Font("Segoe UI", 8.5f);
        using var brText = new SolidBrush(Color.FromArgb(40, 40, 40));

        g.DrawString("🏢 Durum:", f, brText, lx + 8, ly + 6);

        // Borçlu - kırmızı
        using (var br = new SolidBrush(Color.FromArgb(180, 40, 50)))
            g.FillRectangle(br, lx + 12, ly + 28, 14, 14);
        g.DrawString("Borçlu", fSmall, brText, lx + 32, ly + 28);

        // Temiz - yeşil
        using (var br = new SolidBrush(Color.FromArgb(35, 130, 60)))
            g.FillRectangle(br, lx + 100, ly + 28, 14, 14);
        g.DrawString("Ödendi", fSmall, brText, lx + 120, ly + 28);

        // Bulut sayacı
        g.DrawString($"Toplam: {_daireler.Count} daire", fSmall, brText, lx + 12, ly + 50);
    }
}
