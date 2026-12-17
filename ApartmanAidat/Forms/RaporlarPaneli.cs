using ApartmanAidat.Data;
using ApartmanAidat.Helpers;

namespace ApartmanAidat.Forms;

public class RaporlarPaneli : UserControl
{
    public RaporlarPaneli()
    {
        BackColor = Tema.Arkaplan;
        var tab = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.5f),
            Padding = new Point(20, 8)
        };

        var sayfa1 = new TabPage("  Borçlu Listesi  ");
        sayfa1.Controls.Add(new BorcluPaneli { Dock = DockStyle.Fill });

        var sayfa2 = new TabPage("  Aylık Özet  ");
        sayfa2.Controls.Add(new AylikOzetPaneli { Dock = DockStyle.Fill });

        var sayfa3 = new TabPage("  Daire Bakiyeleri  ");
        sayfa3.Controls.Add(new DaireBakiyePaneli { Dock = DockStyle.Fill });

        var sayfa4 = new TabPage("  ⏱ Borç Yaşlandırma  ");
        sayfa4.Controls.Add(new YaslandirmaPaneli { Dock = DockStyle.Fill });

        var sayfa5 = new TabPage("  📋 Daire Cari Hesap  ");
        sayfa5.Controls.Add(new CariHesapPaneli { Dock = DockStyle.Fill });

        var sayfa6 = new TabPage("  📊 Gelir-Gider Mizan  ");
        sayfa6.Controls.Add(new MizanPaneli { Dock = DockStyle.Fill });

        var sayfa7 = new TabPage("  📈 Tahmini Bütçe  ");
        sayfa7.Controls.Add(new ButcePaneli { Dock = DockStyle.Fill });

        tab.TabPages.Add(sayfa1);
        tab.TabPages.Add(sayfa2);
        tab.TabPages.Add(sayfa3);
        tab.TabPages.Add(sayfa4);
        tab.TabPages.Add(sayfa5);
        tab.TabPages.Add(sayfa6);
        tab.TabPages.Add(sayfa7);
        Controls.Add(tab);
    }
}

public class BorcluPaneli : UserControl
{
    private DataGridView grid = null!;
    private Label lblOzet = null!;

    public BorcluPaneli()
    {
        BackColor = Tema.Arkaplan;
        var ust = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Tema.Arkaplan, Padding = new Padding(25, 15, 25, 12) };
        var btnYenile = Tema.ButonOlustur("↻ Yenile", Tema.Primary, Color.White, 130);
        btnYenile.Location = new Point(25, 12);
        btnYenile.Click += (_, _) => YenidenYukle();
        ust.Controls.Add(btnYenile);

        var btnPdf = Tema.ButonOlustur("📄 Yazdır / Önizle", Color.FromArgb(23, 162, 184), Color.White, 180);
        btnPdf.Location = new Point(165, 12);
        btnPdf.Click += (_, _) =>
        {
            using var d = new RaporOnizlemeDialog("Borçlu Listesi", $"Bugün: {DateTime.Now:dd.MM.yyyy}", grid, lblOzet.Text.Trim(), yatay: true);
            d.ShowDialog(this);
        };
        ust.Controls.Add(btnPdf);

        grid = new DataGridView
        {
            Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, RowHeadersVisible = false,
            BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 10f),
            ColumnHeadersDefaultCellStyle = { BackColor = Tema.PrimaryLight, Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Tema.PrimaryDark, Padding = new Padding(10, 10, 10, 10) },
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 48,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing,
            RowTemplate = { Height = 34 },
            DefaultCellStyle = { Padding = new Padding(8, 0, 8, 0) }
        };

        lblOzet = new Label
        {
            Dock = DockStyle.Bottom, Height = 50,
            TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(25, 0, 0, 0),
            BackColor = Tema.BorcluKirmizi, ForeColor = Color.White,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };

        var gridContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(25, 0, 25, 0), BackColor = Tema.Arkaplan };
        gridContainer.Controls.Add(grid);

        Controls.Add(gridContainer);
        Controls.Add(lblOzet);
        Controls.Add(ust);
        Load += (_, _) => YenidenYukle();
    }

    public void YenidenYukle()
    {
        var liste = AidatRepo.Borclular();
        var tablo = new System.Data.DataTable();
        tablo.Columns.Add("Daire");
        tablo.Columns.Add("Ad Soyad");
        tablo.Columns.Add("Dönem");
        tablo.Columns.Add("Açıklama");
        tablo.Columns.Add("Tutar", typeof(decimal));
        tablo.Columns.Add("Ödenen", typeof(decimal));
        tablo.Columns.Add("Borç", typeof(decimal));
        tablo.Columns.Add("Son Ödeme");
        foreach (var a in liste)
            tablo.Rows.Add(a.DaireNo, a.AdSoyad, a.Donem, a.Aciklama, a.Tutar, a.OdenenTutar, a.Kalan, a.SonOdemeTarihi.ToString("dd.MM.yyyy"));
        grid.DataSource = tablo;
        grid.Columns["Tutar"]!.DefaultCellStyle.Format = "N2";
        grid.Columns["Ödenen"]!.DefaultCellStyle.Format = "N2";
        grid.Columns["Borç"]!.DefaultCellStyle.Format = "N2";

        var toplam = liste.Sum(a => a.Kalan);
        var daireSayisi = liste.Select(a => a.DaireNo).Distinct().Count();
        lblOzet.Text = $"   ⚠ Toplam Borç: {toplam:N2} ₺      Borçlu Daire: {daireSayisi}      Kayıt: {liste.Count}";
    }
}

public class AylikOzetPaneli : UserControl
{
    private ComboBox cbYil = null!;
    private DataGridView grid = null!;

    public AylikOzetPaneli()
    {
        BackColor = Tema.Arkaplan;
        var ust = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Tema.Arkaplan, Padding = new Padding(25, 15, 25, 12) };
        ust.Controls.Add(new Label { Text = "Yıl:", Location = new Point(25, 19), AutoSize = true, Font = new Font("Segoe UI", 11f, FontStyle.Bold) });
        cbYil = new ComboBox { Location = new Point(75, 16), Width = 110, Height = 32, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10.5f) };
        for (int y = DateTime.Now.Year + 1; y >= DateTime.Now.Year - 3; y--) cbYil.Items.Add(y);
        cbYil.SelectedItem = DateTime.Now.Year;
        cbYil.SelectedIndexChanged += (_, _) => YenidenYukle();
        ust.Controls.Add(cbYil);

        var btnPdf = Tema.ButonOlustur("📄 Yazdır / Önizle", Color.FromArgb(23, 162, 184), Color.White, 180);
        btnPdf.Location = new Point(200, 15);
        btnPdf.Click += (_, _) =>
        {
            int yil = (int)cbYil.SelectedItem!;
            using var d = new RaporOnizlemeDialog($"Aylık Özet - {yil}", $"Yıl: {yil}", grid, "", yatay: true);
            d.ShowDialog(this);
        };
        ust.Controls.Add(btnPdf);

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
            RowTemplate = { Height = 34 },
            DefaultCellStyle = { Padding = new Padding(8, 0, 8, 0) }
        };

        var gridContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(25, 0, 25, 20), BackColor = Tema.Arkaplan };
        gridContainer.Controls.Add(grid);

        Controls.Add(gridContainer);
        Controls.Add(ust);
        Load += (_, _) => YenidenYukle();
    }

    private void YenidenYukle()
    {
        if (cbYil.SelectedItem == null) return;
        int yil = (int)cbYil.SelectedItem!;
        var tablo = new System.Data.DataTable();
        tablo.Columns.Add("Dönem");
        tablo.Columns.Add("Tahakkuk", typeof(decimal));
        tablo.Columns.Add("Tahsilat", typeof(decimal));
        tablo.Columns.Add("Kalan Borç", typeof(decimal));
        tablo.Columns.Add("Masraf", typeof(decimal));
        tablo.Columns.Add("Net", typeof(decimal));

        decimal toplamT = 0, toplamTh = 0, toplamK = 0, toplamM = 0, toplamN = 0;
        for (int ay = 1; ay <= 12; ay++)
        {
            var o = RaporRepo.DonemOzeti(yil, ay);
            tablo.Rows.Add(o.Donem, o.ToplamTahakkuk, o.ToplamTahsilat, o.Kalan, o.ToplamMasraf, o.NetGelir);
            toplamT += o.ToplamTahakkuk;
            toplamTh += o.ToplamTahsilat;
            toplamK += o.Kalan;
            toplamM += o.ToplamMasraf;
            toplamN += o.NetGelir;
        }
        tablo.Rows.Add("YIL TOPLAMI", toplamT, toplamTh, toplamK, toplamM, toplamN);

        grid.DataSource = tablo;
        foreach (DataGridViewColumn c in grid.Columns)
            if (c.ValueType == typeof(decimal)) c.DefaultCellStyle.Format = "N2";

        if (grid.Rows.Count > 0)
        {
            var lastRow = grid.Rows[grid.Rows.Count - 1];
            lastRow.DefaultCellStyle.BackColor = Tema.PrimaryLight;
            lastRow.DefaultCellStyle.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
        }
    }
}

public class DaireBakiyePaneli : UserControl
{
    private DataGridView grid = null!;
    private Label lblOzet = null!;

    public DaireBakiyePaneli()
    {
        BackColor = Tema.Arkaplan;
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
            RowTemplate = { Height = 34 },
            DefaultCellStyle = { Padding = new Padding(8, 0, 8, 0) }
        };
        grid.CellFormatting += (s, e) =>
        {
            if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != "Bakiye") return;
            if (e.Value is decimal v)
            {
                if (v > 0.01m) { e.CellStyle!.ForeColor = Tema.BorcluKirmizi; e.CellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold); }
                else if (v < -0.01m) { e.CellStyle!.ForeColor = Tema.AlacakliYesil; e.CellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold); }
            }
        };

        var ust = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Tema.Arkaplan, Padding = new Padding(25, 15, 25, 12) };
        var btnYenile = Tema.ButonOlustur("↻ Yenile", Tema.Primary, Color.White, 130);
        btnYenile.Location = new Point(25, 12);
        btnYenile.Click += (_, _) => YenidenYukle();
        ust.Controls.Add(btnYenile);

        var btnPdf = Tema.ButonOlustur("📄 Yazdır / Önizle", Color.FromArgb(23, 162, 184), Color.White, 180);
        btnPdf.Location = new Point(165, 12);
        btnPdf.Click += (_, _) =>
        {
            using var d = new RaporOnizlemeDialog("Daire Bakiyeleri", $"Bugün: {DateTime.Now:dd.MM.yyyy}", grid, lblOzet.Text.Trim(), yatay: false);
            d.ShowDialog(this);
        };
        ust.Controls.Add(btnPdf);

        lblOzet = new Label
        {
            Dock = DockStyle.Bottom, Height = 50,
            TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(25, 0, 0, 0),
            BackColor = Tema.PrimaryLight, ForeColor = Tema.PrimaryDark,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };

        var gridContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(25, 0, 25, 0), BackColor = Tema.Arkaplan };
        gridContainer.Controls.Add(grid);

        Controls.Add(gridContainer);
        Controls.Add(lblOzet);
        Controls.Add(ust);
        Load += (_, _) => YenidenYukle();
    }

    public void YenidenYukle()
    {
        var daireler = DaireRepo.Hepsi();
        var tablo = new System.Data.DataTable();
        tablo.Columns.Add("Daire");
        tablo.Columns.Add("Ad Soyad");
        tablo.Columns.Add("Telefon");
        tablo.Columns.Add("Bakiye", typeof(decimal));
        tablo.Columns.Add("Durum");

        decimal toplamBorc = 0, toplamAlacak = 0;
        foreach (var d in daireler.OrderByDescending(d => AidatRepo.DaireBakiye(d.Id)))
        {
            var b = AidatRepo.DaireBakiye(d.Id);
            string durum;
            if (b > 0.01m) { durum = "BORÇLU"; toplamBorc += b; }
            else if (b < -0.01m) { durum = "ALACAKLI"; toplamAlacak += Math.Abs(b); }
            else durum = "Temiz";
            tablo.Rows.Add(d.DaireNo, d.GoruntulenenAdSoyad, d.Telefon, b, durum);
        }
        grid.DataSource = tablo;
        grid.Columns["Bakiye"]!.DefaultCellStyle.Format = "N2";

        lblOzet.Text = $"   Toplam Daire: {daireler.Count}      Toplam Borç: {toplamBorc:N2} ₺      Toplam Alacak: {toplamAlacak:N2} ₺";
    }
}
