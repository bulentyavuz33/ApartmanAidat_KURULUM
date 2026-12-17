using ApartmanAidat.Data;
using ApartmanAidat.Helpers;
using ApartmanAidat.Models;

namespace ApartmanAidat.Forms;

public class MasraflarPaneli : UserControl
{
    private DataGridView grid = null!;
    private TarihKutusu dpBas = null!, dpBit = null!;
    private Label lblToplam = null!;

    public MasraflarPaneli()
    {
        BackColor = Tema.Arkaplan;
        BuildUI();
        Load += (_, _) => YenidenYukle();
    }

    private void BuildUI()
    {
        // Üst şerit
        var ust = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Tema.Arkaplan, Padding = new Padding(25, 20, 25, 15) };

        ust.Controls.Add(new Label
        {
            Text = "Başlangıç:",
            Location = new Point(25, 28),
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
        });
        dpBas = new TarihKutusu
        {
            Location = new Point(125, 24),
            Width = 150, Height = 32
        };
        dpBas.Value = new DateTime(DateTime.Now.Year, 1, 1);
        dpBas.ValueChanged += (_, _) => YenidenYukle();
        ust.Controls.Add(dpBas);

        ust.Controls.Add(new Label
        {
            Text = "Bitiş:",
            Location = new Point(290, 28),
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
        });
        dpBit = new TarihKutusu
        {
            Location = new Point(345, 24),
            Width = 150, Height = 32
        };
        dpBit.Value = new DateTime(DateTime.Now.Year, 12, 31);
        dpBit.ValueChanged += (_, _) => YenidenYukle();
        ust.Controls.Add(dpBit);

        // SAĞ: FlowLayoutPanel - butonlar
        var btnPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            AutoSize = true,
            Padding = new Padding(0, 20, 0, 0),
            BackColor = Tema.Arkaplan
        };

        var btnSil = Tema.ButonOlustur("🗑 Sil", Tema.BorcluKirmizi, Color.White, 90);
        btnSil.Margin = new Padding(6, 0, 0, 0);
        btnSil.Click += (_, _) => SecileniSil();

        var btnDuzenle = Tema.ButonOlustur("✏ Düzenle", Color.FromArgb(108, 117, 125), Color.White, 110);
        btnDuzenle.Margin = new Padding(6, 0, 0, 0);
        btnDuzenle.Click += (_, _) => SecileniDuzenle();

        var btnEkle = Tema.ButonOlustur("➕ Masraf Ekle", Tema.Primary, Color.White, 150);
        btnEkle.Margin = new Padding(6, 0, 0, 0);
        btnEkle.Click += (_, _) => { using var d = new MasrafDuzenleDialog(null); if (d.ShowDialog(this) == DialogResult.OK) YenidenYukle(); };

        // ANA BUTON: Aidat Tahakkuk Et
        var btnTahakkuk = Tema.ButonOlustur("💰 Aidatı Tahakkuk Et", Tema.AlacakliYesil, Color.White, 220);
        btnTahakkuk.Margin = new Padding(6, 0, 0, 0);
        btnTahakkuk.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        btnTahakkuk.Click += (_, _) => AidatTahakkukEt();

        // YENİ: Özel Tahakkuk (Pay Ölçer)
        var btnOzelTahakkuk = Tema.ButonOlustur("🔥 Özel Tahakkuk", Color.FromArgb(255, 140, 60), Color.White, 180);
        btnOzelTahakkuk.Margin = new Padding(6, 0, 0, 0);
        btnOzelTahakkuk.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        btnOzelTahakkuk.Click += (_, _) =>
        {
            if (DaireRepo.Sayisi() == 0)
            {
                MessageBox.Show("Henüz daire eklenmemiş!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var d = new OzelTahakkukDialog();
            if (d.ShowDialog(this) == DialogResult.OK) YenidenYukle();
        };

        btnPanel.Controls.Add(btnSil);
        btnPanel.Controls.Add(btnDuzenle);
        btnPanel.Controls.Add(btnEkle);
        btnPanel.Controls.Add(btnOzelTahakkuk);
        btnPanel.Controls.Add(btnTahakkuk);
        ust.Controls.Add(btnPanel);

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
            RowTemplate = { Height = 36 },
            DefaultCellStyle = { Padding = new Padding(8, 0, 8, 0) }
        };
        grid.CellDoubleClick += (_, _) => SecileniDuzenle();

        lblToplam = new Label
        {
            Dock = DockStyle.Bottom, Height = 50,
            TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(25, 0, 0, 0),
            BackColor = Tema.BorcluKirmiziAcik, ForeColor = Tema.BorcluKirmizi,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };

        var gridContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(25, 0, 25, 0), BackColor = Tema.Arkaplan };
        gridContainer.Controls.Add(grid);

        Controls.Add(gridContainer);
        Controls.Add(lblToplam);
        Controls.Add(ust);
    }

    public void YenidenYukle()
    {
        var liste = MasrafRepo.Hepsi(dpBas.Value.Date, dpBit.Value.Date);
        var tablo = new System.Data.DataTable();
        tablo.Columns.Add("Id", typeof(int));
        tablo.Columns.Add("Tarih");
        tablo.Columns.Add("Kategori");
        tablo.Columns.Add("Tutar", typeof(decimal));
        tablo.Columns.Add("Fatura No");
        tablo.Columns.Add("Açıklama");
        foreach (var m in liste)
            tablo.Rows.Add(m.Id, m.Tarih.ToString("dd.MM.yyyy"), m.Kategori, m.Tutar, m.FaturaNo, m.Aciklama);
        grid.DataSource = tablo;
        if (grid.Columns["Id"] != null) grid.Columns["Id"]!.Visible = false;
        grid.Columns["Tutar"]!.DefaultCellStyle.Format = "N2";

        var toplam = liste.Sum(m => m.Tutar);
        lblToplam.Text = $"   Toplam Masraf: {toplam:N2} ₺      ({liste.Count} kayıt)";
    }

    private int? SecimId()
    {
        if (grid.SelectedRows.Count == 0) return null;
        return Convert.ToInt32(grid.SelectedRows[0].Cells["Id"].Value);
    }

    private void SecileniDuzenle()
    {
        var id = SecimId();
        if (id == null) { MessageBox.Show("Lütfen bir masraf seçin."); return; }
        var m = MasrafRepo.Hepsi().FirstOrDefault(x => x.Id == id.Value);
        if (m == null) return;
        using var d = new MasrafDuzenleDialog(m);
        if (d.ShowDialog(this) == DialogResult.OK) YenidenYukle();
    }

    private void SecileniSil()
    {
        var id = SecimId();
        if (id == null) { MessageBox.Show("Lütfen bir masraf seçin."); return; }
        if (MessageBox.Show("Bu masraf kaydını silmek istediğinize emin misiniz?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            MasrafRepo.Sil(id.Value);
            YenidenYukle();
        }
    }

    /// <summary>
    /// Aidat Tahakkuk Etme - kullanıcıya hangi ay/yıl için yapacağını sorar
    /// </summary>
    private void AidatTahakkukEt()
    {
        // Önce daire kontrolü
        int daireSayisi = DaireRepo.Sayisi();
        if (daireSayisi == 0)
        {
            MessageBox.Show(
                "Henüz hiç daire eklenmemiş!\n\n" +
                "Önce 'Daireler' sekmesinden daireleri ekleyin\n" +
                "veya 'Ayarlar'dan apartman yapısını tanımlayın.",
                "Daire Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Ay/yıl seçim dialogu aç
        using var donemSec = new DonemSecimDialog();
        if (donemSec.ShowDialog(this) != DialogResult.OK) return;

        int yil = donemSec.SeciliYil;
        int ay = donemSec.SeciliAy;

        // Seçilen aya ait masrafları topla
        var ayMasraflari = MasrafRepo.AyaGore(yil, ay);
        decimal toplamMasraf = ayMasraflari.Sum(m => m.Tutar);

        var ayAd = new[] { "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran",
                           "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık" }[ay - 1];

        // Masraf yoksa uyar
        if (toplamMasraf <= 0)
        {
            MessageBox.Show(
                $"⚠ {ayAd} {yil} ayı için hiç masraf girilmemiş!\n\n" +
                "Önce o aya ait masrafları (elektrik, su, temizlik vb.) ekleyin,\n" +
                "sonra tahakkuk yapın.",
                "Masraf Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Dağıtım için tanımlı toplam birim sayısı (boş daireler dahil)
        int birimSayisi = AyarRepo.AidatBolmeSayisi;
        decimal daireBasi = Math.Round(toplamMasraf / birimSayisi, 2);

        // Onay sor
        var onayMesaj =
            $"📋 {ayAd} {yil} AİDAT TAHAKKUK ÖZETİ\n\n" +
            $"  Masraf Sayısı     : {ayMasraflari.Count} kayıt\n" +
            $"  Toplam Masraf     : {toplamMasraf:N2} ₺\n" +
            $"  ÷ Daire Sayısı    : {birimSayisi}\n" +
            $"  ─────────────────────────────\n" +
            $"  Daire Başı Aidat  : {daireBasi:N2} ₺\n\n" +
            $"Bu tutarda tahakkuk yapılsın mı?\n" +
            $"(Daha önce tahakkuk yapıldıysa atlanır, çift kayıt olmaz.)";

        var sonuc = MessageBox.Show(onayMesaj, "Tahakkuk Onayı",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (sonuc != DialogResult.Yes) return;

        // Tahakkuk yap
        try
        {
            var sonOdeme = new DateTime(yil, ay, Math.Min(AyarRepo.SonOdemeGunu, DateTime.DaysInMonth(yil, ay)));
            int eklenen = AidatRepo.TopluTahakkuk(yil, ay, daireBasi, sonOdeme,
                $"{ayAd} {yil} Aidatı", "Aidat");

            if (eklenen == 0)
            {
                MessageBox.Show(
                    "Bu dönem için zaten tahakkuk yapılmış. Yeni kayıt eklenmedi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    $"✓ Tahakkuk başarılı!\n\n" +
                    $"  • {eklenen} daireye aidat oluşturuldu\n" +
                    $"  • Her daire için: {daireBasi:N2} ₺\n" +
                    $"  • Son ödeme: {sonOdeme:dd.MM.yyyy}\n\n" +
                    "Aidatlar 'Aidatlar' sekmesinde görüntülenebilir.",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Tahakkuk hatası: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

// ============= DÖNEM SEÇİM DİYALOGU =============
public class DonemSecimDialog : Form
{
    private ComboBox cbAy = null!, cbYil = null!;

    public int SeciliYil => (int)cbYil.SelectedItem!;
    public int SeciliAy => cbAy.SelectedIndex + 1;

    public DonemSecimDialog()
    {
        Text = "Dönem Seçimi";
        Width = 480;
        Height = 280;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Tema.Arkaplan;
        Icon = LogoHelper.IkonYukle();

        var pnlUst = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Tema.Primary };
        pnlUst.Controls.Add(new Label
        {
            Text = "📅 Hangi ayı tahakkuk etmek istiyorsunuz?",
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(25, 0, 0, 0)
        });

        var icerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30, 25, 30, 15) };

        icerik.Controls.Add(new Label
        {
            Text = "Ay:",
            Location = new Point(0, 18),
            AutoSize = true,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        });
        cbAy = new ComboBox
        {
            Location = new Point(80, 15),
            Width = 160, Height = 32,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 11f)
        };
        cbAy.Items.AddRange(new object[]
        {
            "Ocak","Şubat","Mart","Nisan","Mayıs","Haziran",
            "Temmuz","Ağustos","Eylül","Ekim","Kasım","Aralık"
        });
        cbAy.SelectedIndex = DateTime.Now.Month - 1;
        icerik.Controls.Add(cbAy);

        icerik.Controls.Add(new Label
        {
            Text = "Yıl:",
            Location = new Point(0, 65),
            AutoSize = true,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        });
        cbYil = new ComboBox
        {
            Location = new Point(80, 62),
            Width = 130, Height = 32,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 11f)
        };
        for (int y = DateTime.Now.Year + 1; y >= DateTime.Now.Year - 3; y--)
            cbYil.Items.Add(y);
        cbYil.SelectedItem = DateTime.Now.Year;
        icerik.Controls.Add(cbYil);

        var pnlBtn = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Tema.Arkaplan };
        var btnIptal = new Button
        {
            Text = "İptal", DialogResult = DialogResult.Cancel,
            Width = 100, Height = 38, Font = new Font("Segoe UI", 10f),
            Location = new Point(0, 10)
        };
        var btnTamam = new Button
        {
            Text = "✓ Devam Et", Width = 140, Height = 38,
            BackColor = Tema.AlacakliYesil, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            DialogResult = DialogResult.OK,
            Location = new Point(0, 10)
        };
        btnTamam.FlatAppearance.BorderSize = 0;
        pnlBtn.Resize += (_, _) =>
        {
            btnTamam.Location = new Point(pnlBtn.Width - 165, 10);
            btnIptal.Location = new Point(pnlBtn.Width - 290, 10);
        };
        pnlBtn.Controls.Add(btnTamam);
        pnlBtn.Controls.Add(btnIptal);

        Controls.Add(icerik);
        Controls.Add(pnlBtn);
        Controls.Add(pnlUst);
        AcceptButton = btnTamam;
        CancelButton = btnIptal;
    }
}

public class MasrafDuzenleDialog : Form
{
    private TarihKutusu dpTarih = null!;
    private ComboBox cbKategori = null!;
    private ComboBox cbTedarikci = null!;
    private NumericUpDown nTutar = null!;
    private TextBox tFatura = null!, tAcik = null!;
    private CheckBox cbSadeceMalik = null!;
    private Label lblFaturaDosya = null!;
    private string _faturaDosyaYolu = "";
    private Masraf? _mevcut;

    public MasrafDuzenleDialog(Masraf? mevcut)
    {
        _mevcut = mevcut;
        Text = mevcut == null ? "Yeni Masraf" : "Masraf Düzenle";
        Width = 720;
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
            Text = mevcut == null ? "➕ Yeni Masraf Ekle" : "✏ Masraf Düzenle",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White, Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(25, 0, 0, 0)
        });

        // İÇERİK
        var icerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30, 25, 30, 20), AutoScroll = true };

        int xLbl = 30, xCtrl = 200, y = 20;

        icerik.Controls.Add(Tema.EtiketOlustur("Tarih:", xLbl, y));
        dpTarih = new TarihKutusu { Location = new Point(xCtrl, y), Width = 220, Height = 30 };
        dpTarih.Value = DateTime.Today;
        icerik.Controls.Add(dpTarih);

        y += 50;
        icerik.Controls.Add(Tema.EtiketOlustur("Kategori:", xLbl, y));
        cbKategori = new ComboBox
        {
            Location = new Point(xCtrl, y), Width = 280, Height = 30,
            DropDownStyle = ComboBoxStyle.DropDown,
            Font = new Font("Segoe UI", 10.5f)
        };
        cbKategori.Items.AddRange(Masraf.Kategoriler);
        cbKategori.SelectedIndex = 0;
        icerik.Controls.Add(cbKategori);

        y += 50;
        icerik.Controls.Add(Tema.EtiketOlustur("Tutar (₺):", xLbl, y));
        nTutar = new NumericUpDown
        {
            Location = new Point(xCtrl, y), Width = 220, Height = 32,
            DecimalPlaces = 2, Minimum = 0, Maximum = 9999999,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold)
        };
        icerik.Controls.Add(nTutar);

        y += 50;
        icerik.Controls.Add(Tema.EtiketOlustur("Fatura No:", xLbl, y));
        tFatura = new TextBox { Location = new Point(xCtrl, y), Width = 280, Height = 30, Font = new Font("Segoe UI", 10.5f) };
        icerik.Controls.Add(tFatura);

        y += 50;
        icerik.Controls.Add(Tema.EtiketOlustur("Açıklama:", xLbl, y));
        tAcik = new TextBox
        {
            Location = new Point(xCtrl, y), Width = 420, Height = 55,
            Multiline = true, Font = new Font("Segoe UI", 10f)
        };
        icerik.Controls.Add(tAcik);

        y += 70;
        // TEDARİKÇİ
        icerik.Controls.Add(Tema.EtiketOlustur("Tedarikçi:", xLbl, y));
        cbTedarikci = new ComboBox
        {
            Location = new Point(xCtrl, y), Width = 320, Height = 30,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10.5f)
        };
        cbTedarikci.Items.Add(new ComboItem(0, "(Yok)"));
        foreach (var t in TedarikciRepo.Hepsi())
            cbTedarikci.Items.Add(new ComboItem(t.Id, $"{t.Ad} ({t.Kategori})"));
        cbTedarikci.SelectedIndex = 0;
        icerik.Controls.Add(cbTedarikci);

        y += 48;
        // FATURA DOSYASI
        icerik.Controls.Add(Tema.EtiketOlustur("Fatura Dosyası:", xLbl, y));
        var btnFaturaSec = new Button
        {
            Text = "📎 Dosya Seç",
            Location = new Point(xCtrl, y),
            Width = 130, Height = 30,
            BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f)
        };
        btnFaturaSec.FlatAppearance.BorderSize = 0;
        btnFaturaSec.Click += (_, _) =>
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Resim/PDF Dosyaları|*.pdf;*.jpg;*.jpeg;*.png|Tüm Dosyalar|*.*",
                Title = "Fatura/Belge Seçin"
            };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                _faturaDosyaYolu = ofd.FileName;
                lblFaturaDosya.Text = Path.GetFileName(ofd.FileName);
                lblFaturaDosya.ForeColor = Tema.AlacakliYesil;
            }
        };
        icerik.Controls.Add(btnFaturaSec);
        lblFaturaDosya = new Label
        {
            Text = "(seçilmedi)",
            Location = new Point(xCtrl + 140, y + 6),
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Italic),
            ForeColor = Tema.GriYazi
        };
        icerik.Controls.Add(lblFaturaDosya);

        y += 48;
        // SADECE MALİK
        cbSadeceMalik = new CheckBox
        {
            Text = "💼 Sadece kat malikine yansıt (Demirbaş/Ekstra - Kiracıya yansıtılmasın)",
            Location = new Point(xLbl, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = Color.FromArgb(133, 100, 4),
            BackColor = Tema.UyariSariAcik
        };
        icerik.Controls.Add(cbSadeceMalik);

        // BİLGİ NOTU - artık otomatik tahakkuk var
        y += 35;
        var pnlBilgi = new Panel
        {
            Location = new Point(xLbl, y),
            Size = new Size(620, 60),
            BackColor = Tema.PrimaryLight,
            Padding = new Padding(15, 10, 15, 10)
        };
        pnlBilgi.Controls.Add(new Label
        {
            Text = "ℹ Bu masraflar otomatik olarak aidata yansır",
            Location = new Point(15, 6),
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Tema.PrimaryDark
        });
        pnlBilgi.Controls.Add(new Label
        {
            Text = "Aidatlar sekmesinden 'Toplu Aidat Tahakkuk' yaptığınızda otomatik dahil edilir.",
            Location = new Point(15, 28),
            AutoSize = true,
            Font = new Font("Segoe UI", 9f),
            ForeColor = Tema.PrimaryDark
        });
        icerik.Controls.Add(pnlBilgi);

        // ALT: Butonlar
        var pnlBtn = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = Tema.Arkaplan };
        var btnIptal = new Button
        {
            Text = "İptal",
            DialogResult = DialogResult.Cancel,
            Width = 110, Height = 42,
            Font = new Font("Segoe UI", 10f),
            Location = new Point(0, 15)
        };
        var btnKaydet = new Button
        {
            Text = "✓ Kaydet",
            Width = 150, Height = 42,
            BackColor = Tema.AlacakliYesil, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            Location = new Point(0, 15),
            Cursor = Cursors.Hand
        };
        btnKaydet.FlatAppearance.BorderSize = 0;
        btnKaydet.Click += Kaydet;
        pnlBtn.Resize += (_, _) =>
        {
            btnKaydet.Location = new Point(pnlBtn.Width - 180, 15);
            btnIptal.Location = new Point(pnlBtn.Width - 310, 15);
        };
        pnlBtn.Controls.Add(btnKaydet);
        pnlBtn.Controls.Add(btnIptal);

        Controls.Add(icerik);
        Controls.Add(pnlBtn);
        Controls.Add(pnlUst);
        AcceptButton = btnKaydet;
        CancelButton = btnIptal;

        if (mevcut != null)
        {
            dpTarih.Value = mevcut.Tarih;
            cbKategori.Text = mevcut.Kategori;
            nTutar.Value = mevcut.Tutar;
            tFatura.Text = mevcut.FaturaNo;
            tAcik.Text = mevcut.Aciklama;
            cbSadeceMalik.Checked = mevcut.SadeceMalikeYansir;
            if (mevcut.TedarikciId.HasValue)
            {
                for (int i = 0; i < cbTedarikci.Items.Count; i++)
                {
                    if (cbTedarikci.Items[i] is ComboItem ci && ci.Id == mevcut.TedarikciId.Value)
                    {
                        cbTedarikci.SelectedIndex = i;
                        break;
                    }
                }
            }
            if (!string.IsNullOrEmpty(mevcut.FaturaDosyaYolu))
            {
                lblFaturaDosya.Text = Path.GetFileName(mevcut.FaturaDosyaYolu);
                lblFaturaDosya.ForeColor = Tema.AlacakliYesil;
                _faturaDosyaYolu = "";  // mevcut korunsun, sadece yeni seçilirse değişsin
            }
        }
    }

    private record ComboItem(int Id, string Display)
    {
        public override string ToString() => Display;
    }

    private void Kaydet(object? sender, EventArgs e)
    {
        if (nTutar.Value <= 0) { MessageBox.Show("Tutar 0'dan büyük olmalı!"); return; }
        if (string.IsNullOrWhiteSpace(cbKategori.Text)) { MessageBox.Show("Kategori boş olamaz!"); return; }

        try
        {
            var m = _mevcut ?? new Masraf();
            m.Tarih = dpTarih.Value.Date;
            m.Kategori = cbKategori.Text.Trim();
            m.Tutar = nTutar.Value;
            m.FaturaNo = tFatura.Text.Trim();
            m.Aciklama = tAcik.Text.Trim();
            m.SadeceMalikeYansir = cbSadeceMalik.Checked;

            // Tedarikçi seçimi
            if (cbTedarikci.SelectedItem is ComboItem ci && ci.Id > 0)
                m.TedarikciId = ci.Id;
            else
                m.TedarikciId = null;

            // Fatura dosyası seçilmişse kopyala
            if (!string.IsNullOrEmpty(_faturaDosyaYolu) && File.Exists(_faturaDosyaYolu))
            {
                var uzanti = Path.GetExtension(_faturaDosyaYolu);
                var hedefAd = $"fatura_{DateTime.Now:yyyyMMdd_HHmmss}{uzanti}";
                var hedefYol = Path.Combine(Database.FaturalarKlasoru, hedefAd);
                File.Copy(_faturaDosyaYolu, hedefYol, true);
                m.FaturaDosyaYolu = hedefAd;
            }

            if (_mevcut == null) MasrafRepo.Ekle(m);
            else MasrafRepo.Guncelle(m);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
    }
}
