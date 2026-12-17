using ApartmanAidat.Data;
using ApartmanAidat.Helpers;
using ApartmanAidat.Models;

namespace ApartmanAidat.Forms;

public class AidatlarPaneli : UserControl
{
    private ComboBox cbYil = null!, cbAy = null!;
    private DataGridView grid = null!;
    private Label lblOzet = null!;

    public AidatlarPaneli()
    {
        BackColor = Tema.Arkaplan;
        BuildUI();
        Load += (_, _) => { DoldurDonemler(); YenidenYukle(); };
    }

    private void BuildUI()
    {
        // ÜST: başlık ve buton şeridi (ferah padding)
        var ust = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Tema.Arkaplan, Padding = new Padding(25, 20, 25, 15) };

        ust.Controls.Add(new Label
        {
            Text = "Dönem:",
            Location = new Point(25, 28),
            AutoSize = true,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        });
        cbAy = new ComboBox { Location = new Point(100, 24), Width = 110, Height = 32, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10.5f) };
        cbYil = new ComboBox { Location = new Point(220, 24), Width = 100, Height = 32, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10.5f) };
        cbYil.SelectedIndexChanged += (_, _) => YenidenYukle();
        cbAy.SelectedIndexChanged += (_, _) => YenidenYukle();
        ust.Controls.Add(cbAy);
        ust.Controls.Add(cbYil);

        // BİLGİ ETİKETİ - aidat nasıl oluşur açıklaması
        var lblBilgi = new Label
        {
            Text = "ℹ Aidat tahakkuku 'Masraflar' sekmesinden yapılır.",
            Location = new Point(360, 28),
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Italic),
            ForeColor = Tema.GriYazi
        };
        ust.Controls.Add(lblBilgi);

        // SAĞ: FlowLayoutPanel - butonlar düzgün yan yana
        var btnPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            AutoSize = true,
            Padding = new Padding(0, 18, 0, 0),
            BackColor = Tema.Arkaplan
        };

        var btnYenile = Tema.ButonOlustur("↻", Color.FromArgb(108, 117, 125), Color.White, 60);
        btnYenile.Margin = new Padding(8, 0, 0, 0);
        btnYenile.Click += (_, _) => YenidenYukle();

        var btnSil = Tema.ButonOlustur("🗑 Sil", Tema.BorcluKirmizi, Color.White, 95);
        btnSil.Margin = new Padding(8, 0, 0, 0);
        btnSil.Click += (_, _) => TahakkukuSil();

        var btnFaiz = Tema.ButonOlustur("⏱ Geciken Borçlara Faiz İşle", Color.FromArgb(220, 53, 69), Color.White, 250);
        btnFaiz.Margin = new Padding(8, 0, 0, 0);
        btnFaiz.Click += (_, _) => FaizIsle();

        btnPanel.Controls.Add(btnYenile);
        btnPanel.Controls.Add(btnSil);
        btnPanel.Controls.Add(btnFaiz);
        ust.Controls.Add(btnPanel);

        // Grid (ferah satırlar)
        grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
            RowHeadersVisible = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 10f),
            ColumnHeadersDefaultCellStyle = { BackColor = Tema.PrimaryLight, Font = new Font("Segoe UI", 10f, FontStyle.Bold), Padding = new Padding(10, 10, 10, 10) },
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 48,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing,
            RowTemplate = { Height = 36 },
            GridColor = Tema.KenarRenk,
            DefaultCellStyle = { Padding = new Padding(8, 0, 8, 0) }
        };
        grid.CellFormatting += Grid_CellFormatting;
        grid.CellDoubleClick += (_, _) =>
        {
            var id = SecimId();
            if (id == null) return;
            var a = AidatRepo.Getir(id.Value);
            if (a != null)
            {
                using var dlg = new DaireDetayDialog(a.DaireId);
                dlg.ShowDialog(this);
                YenidenYukle();
            }
        };

        lblOzet = new Label
        {
            Dock = DockStyle.Bottom, Height = 50,
            TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(25, 0, 0, 0),
            BackColor = Tema.UyariSariAcik, ForeColor = Color.FromArgb(133, 100, 4),
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };

        // Grid'i bir panel içine koyup margin ver
        var gridContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(25, 0, 25, 0), BackColor = Tema.Arkaplan };
        gridContainer.Controls.Add(grid);

        Controls.Add(gridContainer);
        Controls.Add(lblOzet);
        Controls.Add(ust);
    }

    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != "Durum") return;
        var durum = e.Value?.ToString();
        e.CellStyle!.BackColor = durum switch
        {
            "Ödendi" => Tema.AlacakliYesilAcik,
            "Kısmi" => Tema.UyariSariAcik,
            "Gecikti" => Tema.BorcluKirmiziAcik,
            _ => Color.White
        };
        e.CellStyle.ForeColor = durum switch
        {
            "Ödendi" => Tema.AlacakliYesil,
            "Kısmi" => Color.FromArgb(133, 100, 4),
            "Gecikti" => Tema.BorcluKirmizi,
            _ => Tema.KoyuYazi
        };
        e.CellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
    }

    private void DoldurDonemler()
    {
        cbYil.Items.Clear();
        for (int y = DateTime.Now.Year + 1; y >= DateTime.Now.Year - 3; y--) cbYil.Items.Add(y);
        cbYil.SelectedItem = DateTime.Now.Year;
        cbAy.Items.Clear();
        string[] aylar = { "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran", "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık" };
        foreach (var a in aylar) cbAy.Items.Add(a);
        cbAy.SelectedIndex = DateTime.Now.Month - 1;
    }

    private (int yil, int ay) SeciliDonem() => ((int)cbYil.SelectedItem!, cbAy.SelectedIndex + 1);

    public void YenidenYukle()
    {
        if (cbYil.SelectedItem == null || cbAy.SelectedIndex < 0) return;
        var (y, a) = SeciliDonem();
        var liste = AidatRepo.DonemeGore(y, a);

        var tablo = new System.Data.DataTable();
        tablo.Columns.Add("Id", typeof(int));
        tablo.Columns.Add("Daire");
        tablo.Columns.Add("Ad Soyad");
        tablo.Columns.Add("Tip");
        tablo.Columns.Add("Açıklama");
        tablo.Columns.Add("Tutar", typeof(decimal));
        tablo.Columns.Add("Ödenen", typeof(decimal));
        tablo.Columns.Add("Kalan", typeof(decimal));
        tablo.Columns.Add("Son Ödeme");
        tablo.Columns.Add("Durum");
        foreach (var x in liste)
            tablo.Rows.Add(x.Id, x.DaireNo, x.AdSoyad, x.Tip, x.Aciklama, x.Tutar, x.OdenenTutar, x.Kalan,
                x.SonOdemeTarihi.ToString("dd.MM.yyyy"), x.Durum);
        grid.DataSource = tablo;
        if (grid.Columns["Id"] != null) grid.Columns["Id"]!.Visible = false;
        grid.Columns["Tutar"]!.DefaultCellStyle.Format = "N2";
        grid.Columns["Ödenen"]!.DefaultCellStyle.Format = "N2";
        grid.Columns["Kalan"]!.DefaultCellStyle.Format = "N2";

        decimal toplam = liste.Sum(x => x.Tutar);
        decimal odenen = liste.Sum(x => x.OdenenTutar);
        decimal kalan = liste.Sum(x => x.Kalan);
        int borclu = liste.Count(x => !x.TamOdendi);

        // O ayın masrafını da göster
        decimal ayMasraf = MasrafRepo.AyToplamMasraf(y, a);
        string masrafBilgi = ayMasraf > 0 ? $"      🧾 Bu Ayın Masrafı: {ayMasraf:N2} ₺" : "      🧾 Masraf girilmemiş";

        lblOzet.Text = $"   Toplam: {toplam:N2} ₺      Tahsil: {odenen:N2} ₺      Kalan: {kalan:N2} ₺      Borçlu: {borclu}{masrafBilgi}";
    }

    private int? SecimId()
    {
        if (grid.SelectedRows.Count == 0) return null;
        return Convert.ToInt32(grid.SelectedRows[0].Cells["Id"].Value);
    }

    private void TopluTahakkukAc()
    {
        var (y, a) = SeciliDonem();
        if (DaireRepo.Sayisi() == 0)
        {
            MessageBox.Show("Henüz hiç daire eklenmemiş. Önce 'Daireler' sekmesinden daire ekleyin.");
            return;
        }
        using var dlg = new TopluTahakkukDialog(y, a);
        if (dlg.ShowDialog(this) == DialogResult.OK) YenidenYukle();
    }

    private void TahakkukuSil()
    {
        var id = SecimId();
        if (id == null) { MessageBox.Show("Lütfen bir aidat satırı seçin."); return; }
        if (MessageBox.Show("Bu tahakkuk kaydını silmek istediğinize emin misiniz?\n\nDikkat: Kayda ait tüm ödemeler de silinecek!",
            "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            AidatRepo.Sil(id.Value);
            YenidenYukle();
        }
    }

    private void FaizIsle()
    {
        decimal oran = AyarRepo.GecikmeFaizOrani;
        if (oran <= 0)
        {
            MessageBox.Show("Gecikme faizi oranı 0 olarak ayarlanmış.\nAyarlardan oran belirleyin (örn. %5).",
                "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var c = MessageBox.Show(
            $"Tüm geciken borçlara aylık %{oran} gecikme faizi tahakkuk edilecek.\n\n" +
            "Bu işlem mevcut faizleri günceller (silmez, sadece güncel duruma getirir).\n\n" +
            "Devam edilsin mi?",
            "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (c != DialogResult.Yes) return;

        try
        {
            int sayi = FinansMotor.TumGeciktirenleriFaizlendir(DateTime.Now);
            MessageBox.Show($"✓ {sayi} adet aidat için gecikme faizi güncellendi.",
                "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            YenidenYukle();
        }
        catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
    }
}

public class TopluTahakkukDialog : Form
{
    private TarihKutusu dpSon = null!;
    private TextBox tAcik = null!;
    private Button btnTahakkuk = null!;
    private readonly int _yil, _ay;
    private readonly decimal _ayMasrafToplam;
    private readonly List<Masraf> _ayMasraflari;
    private readonly int _daireSayisi;
    private readonly int _kayitliDaire;
    private readonly decimal _daireBasiTutar;

    public TopluTahakkukDialog(int yil, int ay)
    {
        _yil = yil; _ay = ay;
        _ayMasraflari = MasrafRepo.AyaGore(yil, ay);
        _ayMasrafToplam = _ayMasraflari.Sum(m => m.Tutar);
        _kayitliDaire = DaireRepo.Sayisi();
        _daireSayisi = AyarRepo.AidatBolmeSayisi;  // Tanımlı toplam (boş daireler dahil)
        _daireBasiTutar = _daireSayisi > 0 ? Math.Round(_ayMasrafToplam / _daireSayisi, 2) : 0;

        var ayAd = new[] { "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran", "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık" }[ay - 1];

        Text = $"Aidat Tahakkuku - {ayAd} {yil}";
        Width = 760;
        Height = 720;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Tema.Arkaplan;
        Icon = LogoHelper.IkonYukle();

        // ÜST: Başlık
        var pnlUst = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Tema.Primary };
        pnlUst.Controls.Add(new Label
        {
            Text = $"💰 Aidat Tahakkuku - {ayAd} {yil}",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(25, 0, 0, 0)
        });

        // ALT: Butonlar
        var pnlBtn = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = Tema.Arkaplan };
        var btnIptal = new Button
        {
            Text = "İptal",
            DialogResult = DialogResult.Cancel,
            Width = 110, Height = 42,
            Location = new Point(30, 15),
            Font = new Font("Segoe UI", 10f)
        };
        btnTahakkuk = new Button
        {
            Text = $"✓ Tahakkuk Et ({_daireBasiTutar:N2} ₺)",
            Width = 240, Height = 42,
            BackColor = Tema.AlacakliYesil, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnTahakkuk.FlatAppearance.BorderSize = 0;
        btnTahakkuk.Click += Tahakkuk_Click;
        pnlBtn.Resize += (_, _) =>
        {
            btnTahakkuk.Location = new Point(pnlBtn.Width - 270, 15);
            btnIptal.Location = new Point(pnlBtn.Width - 400, 15);
        };
        pnlBtn.Controls.Add(btnTahakkuk);
        pnlBtn.Controls.Add(btnIptal);

        // İÇERİK
        var icerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(25, 20, 25, 15), AutoScroll = true };

        // DURUM 1: HİÇ MASRAF YOK
        if (_ayMasraflari.Count == 0)
        {
            var pnlUyari = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(700, 180),
                BackColor = Tema.BorcluKirmiziAcik
            };
            pnlUyari.Controls.Add(new Label
            {
                Text = "⚠ UYARI: Bu ay için henüz masraf girilmemiş!",
                Location = new Point(20, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Tema.BorcluKirmizi
            });
            pnlUyari.Controls.Add(new Label
            {
                Text = "Aidat, o ay için girilen masrafların toplamının daire sayısına bölünmesiyle hesaplanır.\n\n" +
                       $"➜ Önce 'Masraflar' sekmesinden {ayAd} {yil} ayına ait giderleri (elektrik, su,\n" +
                       "    temizlik, asansör vb.) girin, sonra buraya dönün.\n\n" +
                       "Masraf girmeden tahakkuk yapılamaz.",
                Location = new Point(20, 65),
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = Tema.BorcluKirmizi
            });
            icerik.Controls.Add(pnlUyari);

            btnTahakkuk.Enabled = false;
            btnTahakkuk.BackColor = Color.FromArgb(180, 180, 180);
            btnTahakkuk.Text = "⛔ Önce Masraf Girin";
        }
        // DURUM 2: DAİRE YOK
        else if (_daireSayisi == 0)
        {
            var pnlUyari = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(700, 140),
                BackColor = Tema.BorcluKirmiziAcik
            };
            pnlUyari.Controls.Add(new Label
            {
                Text = "⚠ UYARI: Hiç daire eklenmemiş!",
                Location = new Point(20, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Tema.BorcluKirmizi
            });
            pnlUyari.Controls.Add(new Label
            {
                Text = "Önce 'Daireler' sekmesinden apartmandaki daireleri ekleyin.",
                Location = new Point(20, 65),
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = Tema.BorcluKirmizi
            });
            icerik.Controls.Add(pnlUyari);

            btnTahakkuk.Enabled = false;
            btnTahakkuk.BackColor = Color.FromArgb(180, 180, 180);
            btnTahakkuk.Text = "⛔ Önce Daire Ekleyin";
        }
        // DURUM 3: HER ŞEY HAZIR - HESAPLAMA GÖSTERİLİR
        else
        {
            // MASRAF LİSTESİ
            var pnlMasraf = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(700, 200),
                BackColor = Color.White
            };
            pnlMasraf.Paint += (s, e) =>
            {
                using var pen = new Pen(Tema.KenarRenk, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, pnlMasraf.Width - 1, pnlMasraf.Height - 1);
            };

            pnlMasraf.Controls.Add(new Label
            {
                Text = $"📋 {ayAd} {_yil} Ayı Masrafları",
                Location = new Point(15, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = Tema.Primary
            });

            var lstMasraf = new ListView
            {
                Location = new Point(15, 42),
                Size = new Size(670, 145),
                View = View.Details,
                FullRowSelect = true,
                GridLines = false,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5f),
                HeaderStyle = ColumnHeaderStyle.Nonclickable
            };
            lstMasraf.Columns.Add("Tarih", 95);
            lstMasraf.Columns.Add("Kategori", 170);
            lstMasraf.Columns.Add("Açıklama", 270);
            lstMasraf.Columns.Add("Tutar", 130, HorizontalAlignment.Right);
            foreach (var m in _ayMasraflari.OrderBy(m => m.Tarih))
            {
                var li = new ListViewItem(m.Tarih.ToString("dd.MM.yyyy"));
                li.SubItems.Add(m.Kategori);
                li.SubItems.Add(m.Aciklama);
                li.SubItems.Add($"{m.Tutar:N2} ₺");
                lstMasraf.Items.Add(li);
            }
            pnlMasraf.Controls.Add(lstMasraf);
            icerik.Controls.Add(pnlMasraf);

            // HESAPLAMA KUTUSU (büyük, renkli)
            var pnlHesap = new Panel
            {
                Location = new Point(0, 215),
                Size = new Size(700, 195),
                BackColor = Tema.AlacakliYesilAcik
            };
            pnlHesap.Paint += (s, e) =>
            {
                using var pen = new Pen(Tema.AlacakliYesil, 2);
                e.Graphics.DrawRectangle(pen, 0, 0, pnlHesap.Width - 1, pnlHesap.Height - 1);
            };

            pnlHesap.Controls.Add(new Label
            {
                Text = "🧮 AİDAT HESAPLAMASI",
                Location = new Point(20, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Tema.AlacakliYesil
            });

            // Satır 1: Toplam masraf
            pnlHesap.Controls.Add(new Label
            {
                Text = "Toplam Masraf:",
                Location = new Point(30, 50),
                AutoSize = true,
                Font = new Font("Segoe UI", 11f),
                ForeColor = Tema.KoyuYazi
            });
            pnlHesap.Controls.Add(new Label
            {
                Text = $"{_ayMasrafToplam:N2} ₺",
                Location = new Point(450, 50),
                AutoSize = true,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Tema.KoyuYazi
            });

            // Satır 2: Bölü daire
            pnlHesap.Controls.Add(new Label
            {
                Text = "÷ Daire Sayısı:",
                Location = new Point(30, 82),
                AutoSize = true,
                Font = new Font("Segoe UI", 11f),
                ForeColor = Tema.KoyuYazi
            });
            pnlHesap.Controls.Add(new Label
            {
                Text = $"{_daireSayisi} daire",
                Location = new Point(450, 82),
                AutoSize = true,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Tema.KoyuYazi
            });
            // Boş daire uyarısı
            if (_daireSayisi > _kayitliDaire)
            {
                pnlHesap.Controls.Add(new Label
                {
                    Text = $"(Tanımlı toplam. {_kayitliDaire} kayıtlı + {_daireSayisi - _kayitliDaire} boş)",
                    Location = new Point(540, 86),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                    ForeColor = Tema.GriYazi
                });
            }

            // Ayraç çizgi
            var ayrac = new Panel { Location = new Point(30, 118), Size = new Size(640, 2), BackColor = Tema.AlacakliYesil };
            pnlHesap.Controls.Add(ayrac);

            // SONUÇ
            pnlHesap.Controls.Add(new Label
            {
                Text = "= DAİRE BAŞINA AİDAT:",
                Location = new Point(30, 135),
                AutoSize = true,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Tema.AlacakliYesil
            });
            pnlHesap.Controls.Add(new Label
            {
                Text = $"{_daireBasiTutar:N2} ₺",
                Location = new Point(380, 130),
                AutoSize = true,
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = Tema.AlacakliYesil
            });

            icerik.Controls.Add(pnlHesap);

            // FORM ALANLARI (sadece tarih ve açıklama)
            int xLbl = 0, xCtrl = 200, y = 430;

            icerik.Controls.Add(new Label
            {
                Text = "Son Ödeme Tarihi:",
                Location = new Point(xLbl, y + 6),
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Tema.KoyuYazi
            });
            dpSon = new TarihKutusu
            {
                Location = new Point(xCtrl, y),
                Width = 220, Height = 30
            };
            dpSon.Value = new DateTime(_yil, _ay, Math.Min(15, DateTime.DaysInMonth(_yil, _ay)));
            icerik.Controls.Add(dpSon);

            y += 50;
            icerik.Controls.Add(new Label
            {
                Text = "Açıklama:",
                Location = new Point(xLbl, y + 6),
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Tema.KoyuYazi
            });
            tAcik = new TextBox
            {
                Location = new Point(xCtrl, y),
                Width = 480, Height = 30,
                Font = new Font("Segoe UI", 10.5f),
                Text = $"{ayAd} {_yil} Aidatı"
            };
            icerik.Controls.Add(tAcik);
        }

        Controls.Add(icerik);
        Controls.Add(pnlBtn);
        Controls.Add(pnlUst);
        AcceptButton = btnTahakkuk;
        CancelButton = btnIptal;
    }

    private void Tahakkuk_Click(object? sender, EventArgs e)
    {
        if (_daireBasiTutar <= 0)
        {
            MessageBox.Show("Tahakkuk edilecek tutar 0! Lütfen önce masraf girin.");
            return;
        }
        try
        {
            int eklenen = AidatRepo.TopluTahakkuk(_yil, _ay, _daireBasiTutar, dpSon.Value, tAcik.Text.Trim(), "Aidat");
            if (eklenen == 0)
            {
                MessageBox.Show("Bu dönem için zaten tahakkuk yapılmış.\n\nYeniden yapmak istiyorsanız önce mevcut kayıtları silin.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    $"✓ Aidat tahakkuk edildi!\n\n" +
                    $"   • Toplam Masraf: {_ayMasrafToplam:N2} ₺\n" +
                    $"   • Daire Sayısı: {_daireSayisi}\n" +
                    $"   • Daire Başına: {_daireBasiTutar:N2} ₺\n" +
                    $"   • Tahakkuk Edilen Daire: {eklenen}",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
    }
}
