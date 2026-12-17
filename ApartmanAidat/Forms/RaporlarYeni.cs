using ApartmanAidat.Data;
using ApartmanAidat.Helpers;
using ApartmanAidat.Models;

namespace ApartmanAidat.Forms;

// ============= 1) BORÇ/ALACAK YAŞLANDIRMA =============
public class YaslandirmaPaneli : UserControl
{
    private DataGridView grid = null!;
    private Label lblOzet = null!;

    public YaslandirmaPaneli()
    {
        BackColor = Tema.Arkaplan;

        var ust = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Tema.Arkaplan, Padding = new Padding(25, 15, 25, 12) };
        var btnYenile = Tema.ButonOlustur("↻ Yenile", Tema.Primary, Color.White, 130);
        btnYenile.Location = new Point(25, 12);
        btnYenile.Click += (_, _) => YenidenYukle();
        ust.Controls.Add(btnYenile);

        var btnPdfYas = Tema.ButonOlustur("📄 Yazdır / Önizle", Color.FromArgb(23, 162, 184), Color.White, 180);
        btnPdfYas.Location = new Point(165, 12);
        btnPdfYas.Click += (_, _) => { using var d = new RaporOnizlemeDialog("Borç Yaşlandırma", $"Bugün: {DateTime.Now:dd.MM.yyyy}", grid, lblOzet.Text.Trim(), yatay: true); d.ShowDialog(this); };
        ust.Controls.Add(btnPdfYas);

        ust.Controls.Add(new Label
        {
            Text = "⏱ Borç Yaşlandırma - Hangi daire ne kadar süredir borçlu?",
            Location = new Point(170, 18),
            AutoSize = true,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = Tema.KoyuYazi
        });

        var pnlOzet = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = Tema.BorcluKirmiziAcik };
        lblOzet = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Tema.BorcluKirmizi,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(25, 0, 0, 0)
        };
        pnlOzet.Controls.Add(lblOzet);

        grid = new DataGridView
        {
            Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
            RowHeadersVisible = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 10f),
            ColumnHeadersDefaultCellStyle = { BackColor = Tema.PrimaryLight, Font = new Font("Segoe UI", 10f, FontStyle.Bold), Padding = new Padding(10, 10, 10, 10) },
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 48,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing,
            RowTemplate = { Height = 32 }
        };
        grid.CellFormatting += Grid_CellFormatting;

        var container = new Panel { Dock = DockStyle.Fill, Padding = new Padding(25, 0, 25, 25), BackColor = Tema.Arkaplan };
        container.Controls.Add(grid);

        Controls.Add(container);
        Controls.Add(pnlOzet);
        Controls.Add(ust);

        Load += (_, _) => YenidenYukle();
    }

    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var colName = grid.Columns[e.ColumnIndex].Name;
        if (colName == "90+ Gün" && e.Value is decimal v90 && v90 > 0)
        {
            e.CellStyle!.BackColor = Color.FromArgb(255, 200, 200);
            e.CellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        }
        else if (colName == "61-90 Gün" && e.Value is decimal v60 && v60 > 0)
        {
            e.CellStyle!.BackColor = Color.FromArgb(255, 230, 200);
        }
        else if (colName == "Toplam Borç" && e.Value is decimal vt && vt > 0)
        {
            e.CellStyle!.ForeColor = Tema.BorcluKirmizi;
            e.CellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        }
    }

    public void YenidenYukle()
    {
        var bugun = DateTime.Now.Date;
        var daireler = DaireRepo.Hepsi();

        var tablo = new System.Data.DataTable();
        tablo.Columns.Add("Daire No");
        tablo.Columns.Add("Sahip/Kiracı");
        tablo.Columns.Add("Telefon");
        tablo.Columns.Add("0-30 Gün", typeof(decimal));
        tablo.Columns.Add("31-60 Gün", typeof(decimal));
        tablo.Columns.Add("61-90 Gün", typeof(decimal));
        tablo.Columns.Add("90+ Gün", typeof(decimal));
        tablo.Columns.Add("Toplam Borç", typeof(decimal));

        decimal grand0_30 = 0, grand31_60 = 0, grand61_90 = 0, grand90 = 0, grandTotal = 0;
        int borcluSay = 0;

        foreach (var d in daireler)
        {
            var aidatlar = AidatRepo.DaireyeGore(d.Id).Where(a => a.Kalan > 0).ToList();
            if (aidatlar.Count == 0) continue;

            decimal bk0_30 = 0, bk31_60 = 0, bk61_90 = 0, bk90 = 0;
            foreach (var a in aidatlar)
            {
                int gecikme = (bugun - a.SonOdemeTarihi.Date).Days;
                if (gecikme <= 30) bk0_30 += a.Kalan;
                else if (gecikme <= 60) bk31_60 += a.Kalan;
                else if (gecikme <= 90) bk61_90 += a.Kalan;
                else bk90 += a.Kalan;
            }
            decimal toplam = bk0_30 + bk31_60 + bk61_90 + bk90;
            if (toplam == 0) continue;

            tablo.Rows.Add(d.DaireNo, d.GoruntulenenAdSoyad, d.GoruntulenenTelefon,
                bk0_30, bk31_60, bk61_90, bk90, toplam);

            grand0_30 += bk0_30; grand31_60 += bk31_60; grand61_90 += bk61_90; grand90 += bk90;
            grandTotal += toplam;
            borcluSay++;
        }

        grid.DataSource = tablo;
        for (int i = 3; i <= 7; i++) grid.Columns[i].DefaultCellStyle.Format = "N2";

        lblOzet.Text = $"   ⏱ {borcluSay} borçlu daire   •   Toplam Borç: {grandTotal:N2} ₺   •   " +
                       $"0-30g: {grand0_30:N0} ₺   |   31-60g: {grand31_60:N0} ₺   |   61-90g: {grand61_90:N0} ₺   |   90+g: {grand90:N0} ₺";
    }
}

// ============= 2) GELİR-GİDER MİZAN =============
public class MizanPaneli : UserControl
{
    private DataGridView grid = null!;
    private Label lblOzet = null!;
    private TarihKutusu dpBas = null!, dpBit = null!;

    public MizanPaneli()
    {
        BackColor = Tema.Arkaplan;

        var ust = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Tema.Arkaplan, Padding = new Padding(25, 15, 25, 12) };
        ust.Controls.Add(new Label
        {
            Text = "Dönem:",
            Location = new Point(25, 19),
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
        });
        dpBas = new TarihKutusu { Location = new Point(95, 15), Width = 160, Height = 30 };
        dpBas.Value = new DateTime(DateTime.Now.Year, 1, 1);
        dpBit = new TarihKutusu { Location = new Point(265, 15), Width = 160, Height = 30 };
        dpBit.Value = new DateTime(DateTime.Now.Year, 12, 31);
        ust.Controls.Add(dpBas);
        ust.Controls.Add(dpBit);
        var btnYenile = Tema.ButonOlustur("↻ Yenile", Tema.Primary, Color.White, 130);
        btnYenile.Location = new Point(445, 12);
        btnYenile.Click += (_, _) => YenidenYukle();
        ust.Controls.Add(btnYenile);

        var btnPdfMiz = Tema.ButonOlustur("📄 Yazdır / Önizle", Color.FromArgb(23, 162, 184), Color.White, 180);
        btnPdfMiz.Location = new Point(585, 12);
        btnPdfMiz.Click += (_, _) => { using var d = new RaporOnizlemeDialog("Gelir-Gider Mizan", $"{dpBas.Value:dd.MM.yyyy} - {dpBit.Value:dd.MM.yyyy}", grid, lblOzet.Text.Trim(), yatay: false); d.ShowDialog(this); };
        ust.Controls.Add(btnPdfMiz);

        var pnlOzet = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Tema.AlacakliYesilAcik };
        lblOzet = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = Tema.AlacakliYesil,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(25, 0, 0, 0)
        };
        pnlOzet.Controls.Add(lblOzet);

        grid = new DataGridView
        {
            Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true,
            RowHeadersVisible = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 10f),
            ColumnHeadersDefaultCellStyle = { BackColor = Tema.PrimaryLight, Font = new Font("Segoe UI", 10f, FontStyle.Bold), Padding = new Padding(10, 10, 10, 10) },
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 48,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing,
            RowTemplate = { Height = 32 }
        };
        grid.CellFormatting += (s, e) =>
        {
            if (e.RowIndex < 0) return;
            var tip = grid.Rows[e.RowIndex].Cells["Tip"].Value?.ToString();
            if (tip == "Gelir")
            {
                grid.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Tema.AlacakliYesil;
            }
            else if (tip == "Gider")
            {
                grid.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Tema.BorcluKirmizi;
            }
        };

        var container = new Panel { Dock = DockStyle.Fill, Padding = new Padding(25, 0, 25, 25), BackColor = Tema.Arkaplan };
        container.Controls.Add(grid);

        Controls.Add(container);
        Controls.Add(pnlOzet);
        Controls.Add(ust);

        Load += (_, _) => YenidenYukle();
    }

    public void YenidenYukle()
    {
        var bas = dpBas.Value.Date;
        var bit = dpBit.Value.Date.AddDays(1).AddSeconds(-1);

        var tablo = new System.Data.DataTable();
        tablo.Columns.Add("Tip");
        tablo.Columns.Add("Kategori");
        tablo.Columns.Add("Adet", typeof(int));
        tablo.Columns.Add("Tutar", typeof(decimal));

        // GELİRLER - kategori bazlı tahsilatlar
        var odemeler = OdemeRepo.Hepsi().Where(o => o.OdemeTarihi >= bas && o.OdemeTarihi <= bit).ToList();
        decimal toplamGelir = odemeler.Sum(o => o.Tutar);
        if (toplamGelir > 0)
            tablo.Rows.Add("Gelir", "Aidat Tahsilatları", odemeler.Count, toplamGelir);

        // Manuel kasa gelirleri (kategori bazlı)
        var kasaGelirleri = KasaRepo.Hepsi(bas, bit).Where(h => h.Tip == "Gelir").GroupBy(h => h.Kategori);
        foreach (var grp in kasaGelirleri)
            tablo.Rows.Add("Gelir", grp.Key, grp.Count(), grp.Sum(x => x.Tutar));

        // GİDERLER - kategori bazlı masraflar
        var masraflar = MasrafRepo.Hepsi(bas, bit).GroupBy(m => m.Kategori);
        decimal toplamGider = 0;
        foreach (var grp in masraflar)
        {
            decimal tut = grp.Sum(x => x.Tutar);
            toplamGider += tut;
            tablo.Rows.Add("Gider", grp.Key, grp.Count(), tut);
        }

        // Manuel kasa giderleri (kategori bazlı)
        var kasaGiderleri = KasaRepo.Hepsi(bas, bit).Where(h => h.Tip == "Gider").GroupBy(h => h.Kategori);
        foreach (var grp in kasaGiderleri)
        {
            decimal tut = grp.Sum(x => x.Tutar);
            toplamGider += tut;
            tablo.Rows.Add("Gider", grp.Key, grp.Count(), tut);
        }

        grid.DataSource = tablo;
        grid.Columns["Tutar"]!.DefaultCellStyle.Format = "N2";

        decimal net = (toplamGelir + KasaRepo.ManuelGelirToplami(bas, bit)) - toplamGider;
        lblOzet.Text = $"   📊 Gelir: {(toplamGelir + KasaRepo.ManuelGelirToplami(bas, bit)):N2} ₺   |   Gider: {toplamGider:N2} ₺   |   NET: {net:N2} ₺";
        lblOzet.ForeColor = net >= 0 ? Tema.AlacakliYesil : Tema.BorcluKirmizi;
    }
}

// ============= 3) DAİRE CARİ HESAP =============
public class CariHesapPaneli : UserControl
{
    private ComboBox cbDaire = null!;
    private DataGridView grid = null!;
    private Label lblOzet = null!;

    public CariHesapPaneli()
    {
        BackColor = Tema.Arkaplan;

        var ust = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Tema.Arkaplan, Padding = new Padding(25, 15, 25, 12) };
        ust.Controls.Add(new Label
        {
            Text = "Daire:",
            Location = new Point(25, 19),
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
        });
        cbDaire = new ComboBox
        {
            Location = new Point(80, 15),
            Width = 340, Height = 30,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10.5f)
        };
        cbDaire.SelectedIndexChanged += (_, _) => YenidenYukle();
        ust.Controls.Add(cbDaire);

        var btnYenile = Tema.ButonOlustur("↻ Yenile", Tema.Primary, Color.White, 110);
        btnYenile.Location = new Point(440, 12);
        btnYenile.Click += (_, _) => YenidenYukle();
        ust.Controls.Add(btnYenile);

        var btnPdfCari = Tema.ButonOlustur("📄 Yazdır / Önizle", Color.FromArgb(23, 162, 184), Color.White, 180);
        btnPdfCari.Location = new Point(560, 12);
        btnPdfCari.Click += (_, _) => { using var d = new RaporOnizlemeDialog("Daire Cari Hesap", $"Daire: {cbDaire.Text}", grid, lblOzet.Text.Trim(), yatay: false); d.ShowDialog(this); };
        ust.Controls.Add(btnPdfCari);

        var pnlOzet = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Tema.PrimaryLight };
        lblOzet = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = Tema.PrimaryDark,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(25, 0, 0, 0)
        };
        pnlOzet.Controls.Add(lblOzet);

        grid = new DataGridView
        {
            Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true,
            RowHeadersVisible = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 10f),
            ColumnHeadersDefaultCellStyle = { BackColor = Tema.PrimaryLight, Font = new Font("Segoe UI", 10f, FontStyle.Bold), Padding = new Padding(10, 10, 10, 10) },
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 48,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing,
            RowTemplate = { Height = 32 }
        };
        grid.CellFormatting += (s, e) =>
        {
            if (e.RowIndex < 0) return;
            var tip = grid.Rows[e.RowIndex].Cells["Hareket"].Value?.ToString();
            if (tip == "Tahakkuk")
                grid.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Tema.BorcluKirmizi;
            else if (tip == "Ödeme")
                grid.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Tema.AlacakliYesil;
        };

        var container = new Panel { Dock = DockStyle.Fill, Padding = new Padding(25, 0, 25, 25), BackColor = Tema.Arkaplan };
        container.Controls.Add(grid);

        Controls.Add(container);
        Controls.Add(pnlOzet);
        Controls.Add(ust);

        Load += (_, _) =>
        {
            DairelerYukle();
            if (cbDaire.Items.Count > 0)
            {
                cbDaire.SelectedIndex = 0;
                YenidenYukle();
            }
        };
    }

    private void DairelerYukle()
    {
        cbDaire.Items.Clear();
        foreach (var d in DaireRepo.Hepsi())
            cbDaire.Items.Add(new DaireItem(d.Id, $"Daire {d.DaireNo} - {d.GoruntulenenAdSoyad}"));
    }

    private void YenidenYukle()
    {
        if (cbDaire.SelectedItem is not DaireItem di) return;

        var daire = DaireRepo.Getir(di.Id);
        if (daire == null) return;

        var tablo = new System.Data.DataTable();
        tablo.Columns.Add("Tarih");
        tablo.Columns.Add("Hareket");
        tablo.Columns.Add("Açıklama");
        tablo.Columns.Add("Borç", typeof(decimal));
        tablo.Columns.Add("Alacak", typeof(decimal));
        tablo.Columns.Add("Bakiye", typeof(decimal));

        // Tüm hareketleri tarih sıralı topla
        var hareketler = new List<(DateTime tarih, string tip, string acik, decimal borc, decimal alacak)>();

        var aidatlar = AidatRepo.DaireyeGore(di.Id);
        foreach (var a in aidatlar)
        {
            var donem = $"{a.Ay:D2}/{a.Yil} {a.Tip}";
            hareketler.Add((a.SonOdemeTarihi, "Tahakkuk", donem + " - " + a.Aciklama, a.Tutar, 0));

            // Faiz
            if (a.BirikenFaiz > 0)
                hareketler.Add((a.SonOdemeTarihi.AddDays(30), "Faiz", $"{donem} - Gecikme Faizi", a.BirikenFaiz, 0));

            // Ödemeler
            var odemeler = OdemeRepo.AidataGore(a.Id);
            foreach (var o in odemeler)
                hareketler.Add((o.OdemeTarihi, "Ödeme", $"{donem} - {o.OdemeYontemi}", 0, o.Tutar));
        }

        hareketler = hareketler.OrderBy(h => h.tarih).ToList();
        decimal bakiye = 0;
        foreach (var h in hareketler)
        {
            bakiye += h.borc - h.alacak;
            tablo.Rows.Add(h.tarih.ToString("dd.MM.yyyy"), h.tip, h.acik, h.borc, h.alacak, bakiye);
        }

        grid.DataSource = tablo;
        grid.Columns["Borç"]!.DefaultCellStyle.Format = "N2";
        grid.Columns["Alacak"]!.DefaultCellStyle.Format = "N2";
        grid.Columns["Bakiye"]!.DefaultCellStyle.Format = "N2";

        decimal toplamBorc = aidatlar.Sum(a => a.Tutar) + aidatlar.Sum(a => a.BirikenFaiz);
        decimal toplamOdeme = aidatlar.Sum(a => a.OdenenTutar) + aidatlar.Sum(a => a.OdenenFaiz);
        decimal kalan = toplamBorc - toplamOdeme;

        lblOzet.Text = $"   📋 Daire {daire.DaireNo} ({daire.GoruntulenenAdSoyad})   •   " +
                       $"Toplam Borç: {toplamBorc:N2} ₺   •   Ödenen: {toplamOdeme:N2} ₺   •   " +
                       (kalan > 0 ? $"KALAN BORÇ: {kalan:N2} ₺" : "KALAN: 0 ₺ (TEMİZ)");
    }

    private record DaireItem(int Id, string Display)
    {
        public override string ToString() => Display;
    }
}

// ============= 4) TAHMİNİ BÜTÇE =============
public class ButcePaneli : UserControl
{
    private DataGridView grid = null!;
    private Label lblOzet = null!;
    private NumericUpDown nAylar = null!;

    public ButcePaneli()
    {
        BackColor = Tema.Arkaplan;

        var ust = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Tema.Arkaplan, Padding = new Padding(25, 15, 25, 12) };
        ust.Controls.Add(new Label
        {
            Text = "Projeksiyon süresi (ay):",
            Location = new Point(25, 19),
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
        });
        nAylar = new NumericUpDown
        {
            Location = new Point(200, 15),
            Width = 100, Height = 30,
            Minimum = 1, Maximum = 24,
            Value = 6,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };
        nAylar.ValueChanged += (_, _) => YenidenYukle();
        ust.Controls.Add(nAylar);

        var btnYenile = Tema.ButonOlustur("↻ Hesapla", Tema.Primary, Color.White, 130);
        btnYenile.Location = new Point(325, 12);
        btnYenile.Click += (_, _) => YenidenYukle();
        ust.Controls.Add(btnYenile);

        var btnPdfBut = Tema.ButonOlustur("📄 Yazdır / Önizle", Color.FromArgb(23, 162, 184), Color.White, 180);
        btnPdfBut.Location = new Point(465, 12);
        btnPdfBut.Click += (_, _) => { using var d = new RaporOnizlemeDialog("Tahmini Bütçe", $"Son {nAylar.Value} ay ortalaması", grid, lblOzet.Text.Trim(), yatay: false); d.ShowDialog(this); };
        ust.Controls.Add(btnPdfBut);

        var pnlOzet = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Tema.UyariSariAcik };
        lblOzet = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = Color.FromArgb(133, 100, 4),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(25, 0, 0, 0)
        };
        pnlOzet.Controls.Add(lblOzet);

        grid = new DataGridView
        {
            Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true,
            RowHeadersVisible = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 10f),
            ColumnHeadersDefaultCellStyle = { BackColor = Tema.PrimaryLight, Font = new Font("Segoe UI", 10f, FontStyle.Bold), Padding = new Padding(10, 10, 10, 10) },
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 48,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing,
            RowTemplate = { Height = 32 }
        };

        var container = new Panel { Dock = DockStyle.Fill, Padding = new Padding(25, 0, 25, 25), BackColor = Tema.Arkaplan };
        container.Controls.Add(grid);

        Controls.Add(container);
        Controls.Add(pnlOzet);
        Controls.Add(ust);

        Load += (_, _) => YenidenYukle();
    }

    public void YenidenYukle()
    {
        int aylar = (int)nAylar.Value;

        // Son 6 ayın ortalama masrafını kullan
        var bugun = DateTime.Now;
        var baslangic = bugun.AddMonths(-6);
        var ortalamaAylikMasraf = MasrafRepo.Hepsi(baslangic, bugun).Sum(m => m.Tutar) / 6m;

        // Tahmini gelir: daire sayısı × ortalama aidat
        int birim = AyarRepo.AidatBolmeSayisi;
        decimal aidatBaina = birim > 0 ? Math.Round(ortalamaAylikMasraf / birim, 2) : 0;
        decimal aylikGelir = aidatBaina * birim;

        var tablo = new System.Data.DataTable();
        tablo.Columns.Add("Ay");
        tablo.Columns.Add("Tahmini Gelir (Aidat)", typeof(decimal));
        tablo.Columns.Add("Tahmini Gider", typeof(decimal));
        tablo.Columns.Add("Aylık Net", typeof(decimal));
        tablo.Columns.Add("Kümülatif Bakiye", typeof(decimal));

        decimal mevcutBakiye = KasaRepo.AnlikBakiye();
        decimal kumBakiye = mevcutBakiye;
        decimal kumGelir = 0, kumGider = 0;

        // Bugünkü bakiyeyi ilk satır olarak ekle
        tablo.Rows.Add("Mevcut (Bugün)", 0m, 0m, 0m, mevcutBakiye);

        for (int i = 1; i <= aylar; i++)
        {
            var ay = bugun.AddMonths(i);
            decimal net = aylikGelir - ortalamaAylikMasraf;
            kumBakiye += net;
            kumGelir += aylikGelir;
            kumGider += ortalamaAylikMasraf;
            tablo.Rows.Add(ay.ToString("MM/yyyy"), aylikGelir, ortalamaAylikMasraf, net, kumBakiye);
        }

        grid.DataSource = tablo;
        for (int i = 1; i <= 4; i++) grid.Columns[i].DefaultCellStyle.Format = "N2";

        lblOzet.Text = $"   📈 Projeksiyon ({aylar} ay)   •   Daire başı tahmini aidat: {aidatBaina:N2} ₺   •   " +
                       $"Aylık ortalama gider: {ortalamaAylikMasraf:N2} ₺   •   {aylar} ay sonu bakiye: {kumBakiye:N2} ₺";
    }
}
