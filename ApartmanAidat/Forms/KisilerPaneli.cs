using ApartmanAidat.Data;
using ApartmanAidat.Helpers;
using ApartmanAidat.Models;

namespace ApartmanAidat.Forms;

public class KisilerPaneli : UserControl
{
    private DataGridView grid = null!;
    private TextBox txtArama = null!;
    private Label lblOzet = null!;

    public KisilerPaneli()
    {
        BackColor = Tema.Arkaplan;
        BuildUI();
        Load += (_, _) => YenidenYukle();
    }

    private void BuildUI()
    {
        // ÜST: Başlık + butonlar
        var ust = new Panel { Dock = DockStyle.Top, Height = 75, BackColor = Tema.Arkaplan, Padding = new Padding(25, 18, 25, 12) };

        // SOL: Başlık ve arama
        var lblBaslik = new Label
        {
            Text = "👤 Kişiler",
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            ForeColor = Tema.KoyuYazi,
            AutoSize = true,
            Location = new Point(25, 18)
        };
        ust.Controls.Add(lblBaslik);

        txtArama = new TextBox
        {
            PlaceholderText = "🔍 Ad, telefon veya TC ara...",
            Location = new Point(180, 22),
            Width = 280, Height = 32,
            Font = new Font("Segoe UI", 10.5f)
        };
        txtArama.TextChanged += (_, _) => YenidenYukle();
        ust.Controls.Add(txtArama);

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

        var btnSil = Tema.ButonOlustur("🗑 Sil", Tema.BorcluKirmizi, Color.White, 95);
        btnSil.Margin = new Padding(8, 0, 0, 0);
        btnSil.Click += (_, _) => SecileniSil();

        var btnDuzenle = Tema.ButonOlustur("✏ Düzenle", Tema.Primary, Color.White, 120);
        btnDuzenle.Margin = new Padding(8, 0, 0, 0);
        btnDuzenle.Click += (_, _) => SecileniDuzenle();

        var btnEkle = Tema.ButonOlustur("➕ Yeni Kişi", Tema.AlacakliYesil, Color.White, 140);
        btnEkle.Margin = new Padding(8, 0, 0, 0);
        btnEkle.Click += (_, _) => YeniEkle();

        // RightToLeft akış: önce eklenen en sağda
        btnPanel.Controls.Add(btnSil);
        btnPanel.Controls.Add(btnDuzenle);
        btnPanel.Controls.Add(btnEkle);
        ust.Controls.Add(btnPanel);

        // ÖZET
        var pnlOzet = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = Tema.UyariSariAcik };
        lblOzet = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(133, 100, 4),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(25, 0, 0, 0)
        };
        pnlOzet.Controls.Add(lblOzet);

        // GRID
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
            RowTemplate = { Height = 32 }
        };
        grid.CellDoubleClick += (_, _) => SecileniDuzenle();

        var container = new Panel { Dock = DockStyle.Fill, Padding = new Padding(25, 0, 25, 25), BackColor = Tema.Arkaplan };
        container.Controls.Add(grid);

        Controls.Add(container);
        Controls.Add(pnlOzet);
        Controls.Add(ust);
    }

    private int? SecimId()
    {
        if (grid.SelectedRows.Count == 0) return null;
        return Convert.ToInt32(grid.SelectedRows[0].Cells["Id"].Value);
    }

    public void YenidenYukle()
    {
        var liste = KisiRepo.Hepsi();
        var arama = txtArama.Text.Trim().ToLower();
        if (!string.IsNullOrEmpty(arama))
        {
            liste = liste.Where(k =>
                k.AdSoyad.ToLower().Contains(arama) ||
                k.Telefon.Contains(arama) ||
                k.TC.Contains(arama)
            ).ToList();
        }

        var tablo = new System.Data.DataTable();
        tablo.Columns.Add("Id", typeof(int));
        tablo.Columns.Add("Ad Soyad");
        tablo.Columns.Add("Telefon");
        tablo.Columns.Add("Email");
        tablo.Columns.Add("TC No");
        tablo.Columns.Add("Daire Sayısı");
        foreach (var k in liste)
        {
            int daireSay = DaireSakinRepo.KisiyeAit(k.Id).Count(x => x.Aktif);
            tablo.Rows.Add(k.Id, k.AdSoyad, k.Telefon, k.Email, k.TC, daireSay);
        }
        grid.DataSource = tablo;
        if (grid.Columns["Id"] != null) grid.Columns["Id"]!.Visible = false;

        lblOzet.Text = $"   👥 Toplam {liste.Count} kişi kayıtlı";
    }

    private void YeniEkle()
    {
        using var d = new KisiDuzenleDialog(null);
        if (d.ShowDialog(this) == DialogResult.OK) YenidenYukle();
    }

    private void SecileniDuzenle()
    {
        var id = SecimId();
        if (id == null) { MessageBox.Show("Lütfen bir kişi seçin."); return; }
        var k = KisiRepo.Getir(id.Value);
        if (k == null) return;
        using var d = new KisiDuzenleDialog(k);
        if (d.ShowDialog(this) == DialogResult.OK) YenidenYukle();
    }

    private void SecileniSil()
    {
        var id = SecimId();
        if (id == null) { MessageBox.Show("Lütfen bir kişi seçin."); return; }

        var k = KisiRepo.Getir(id.Value);
        if (k == null) return;

        var daireler = DaireSakinRepo.KisiyeAit(id.Value);
        var aktifDaireler = daireler.Where(x => x.Aktif).ToList();
        if (aktifDaireler.Any())
        {
            MessageBox.Show(
                $"Bu kişi şu anda aktif olarak {aktifDaireler.Count} dairede tanımlı.\n" +
                "Önce daire-sakin ilişkilerini silmelisiniz.",
                "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show($"'{k.AdSoyad}' kişisini silmek istediğinize emin misiniz?\n\nDikkat: Geçmiş kayıtları da silinecek!",
            "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            KisiRepo.Sil(id.Value);
            YenidenYukle();
        }
    }
}

// ============= KİŞİ DÜZENLEME DİALOG =============
public class KisiDuzenleDialog : Form
{
    private TextBox tAd = null!, tTel = null!, tTel2 = null!, tEmail = null!, tTC = null!, tAdres = null!, tNot = null!;
    private Kisi? _mevcut;

    public KisiDuzenleDialog(Kisi? mevcut)
    {
        _mevcut = mevcut;
        Text = mevcut == null ? "Yeni Kişi" : $"Kişi Düzenle - {mevcut.AdSoyad}";
        Width = 600;
        Height = 590;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Tema.Arkaplan;
        Icon = LogoHelper.IkonYukle();

        var pnlUst = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Tema.Primary };
        pnlUst.Controls.Add(new Label
        {
            Text = mevcut == null ? "➕ Yeni Kişi Ekle" : "✏ Kişi Düzenle",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(25, 0, 0, 0)
        });

        var icerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30, 25, 30, 15) };
        int xLbl = 0, xCtrl = 150, y = 10;

        icerik.Controls.Add(Tema.EtiketOlustur("Ad Soyad: *", xLbl, y));
        tAd = new TextBox { Location = new Point(xCtrl, y), Width = 380, Height = 30, Font = new Font("Segoe UI", 11f) };
        icerik.Controls.Add(tAd);

        y += 48;
        icerik.Controls.Add(Tema.EtiketOlustur("Telefon:", xLbl, y));
        tTel = new TextBox { Location = new Point(xCtrl, y), Width = 240, Height = 30, Font = new Font("Segoe UI", 11f) };
        icerik.Controls.Add(tTel);

        y += 48;
        icerik.Controls.Add(Tema.EtiketOlustur("Telefon 2:", xLbl, y));
        tTel2 = new TextBox { Location = new Point(xCtrl, y), Width = 240, Height = 30, Font = new Font("Segoe UI", 11f) };
        icerik.Controls.Add(tTel2);

        y += 48;
        icerik.Controls.Add(Tema.EtiketOlustur("E-posta:", xLbl, y));
        tEmail = new TextBox { Location = new Point(xCtrl, y), Width = 300, Height = 30, Font = new Font("Segoe UI", 11f) };
        icerik.Controls.Add(tEmail);

        y += 48;
        icerik.Controls.Add(Tema.EtiketOlustur("TC Kimlik No:", xLbl, y));
        tTC = new TextBox { Location = new Point(xCtrl, y), Width = 200, Height = 30, MaxLength = 11, Font = new Font("Segoe UI", 11f) };
        icerik.Controls.Add(tTC);

        y += 48;
        icerik.Controls.Add(Tema.EtiketOlustur("Adres:", xLbl, y));
        tAdres = new TextBox { Location = new Point(xCtrl, y), Width = 380, Height = 50, Multiline = true, Font = new Font("Segoe UI", 10f) };
        icerik.Controls.Add(tAdres);

        y += 68;
        icerik.Controls.Add(Tema.EtiketOlustur("Notlar:", xLbl, y));
        tNot = new TextBox { Location = new Point(xCtrl, y), Width = 380, Height = 55, Multiline = true, Font = new Font("Segoe UI", 10f) };
        icerik.Controls.Add(tNot);

        if (mevcut != null)
        {
            tAd.Text = mevcut.AdSoyad;
            tTel.Text = mevcut.Telefon;
            tTel2.Text = mevcut.Telefon2;
            tEmail.Text = mevcut.Email;
            tTC.Text = mevcut.TC;
            tAdres.Text = mevcut.Adres;
            tNot.Text = mevcut.Notlar;
        }

        // BUTONLAR
        var pnlBtn = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = Tema.Arkaplan };
        var btnIptal = new Button { Text = "İptal", DialogResult = DialogResult.Cancel, Width = 110, Height = 42, Font = new Font("Segoe UI", 10f), Location = new Point(0, 15) };
        var btnKaydet = new Button { Text = "✓ Kaydet", Width = 140, Height = 42, BackColor = Tema.AlacakliYesil, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11f, FontStyle.Bold), Cursor = Cursors.Hand, Location = new Point(0, 15) };
        btnKaydet.FlatAppearance.BorderSize = 0;
        btnKaydet.Click += Kaydet;
        pnlBtn.Resize += (_, _) =>
        {
            btnKaydet.Location = new Point(pnlBtn.Width - 170, 15);
            btnIptal.Location = new Point(pnlBtn.Width - 300, 15);
        };
        pnlBtn.Controls.Add(btnKaydet);
        pnlBtn.Controls.Add(btnIptal);

        Controls.Add(icerik);
        Controls.Add(pnlBtn);
        Controls.Add(pnlUst);
        AcceptButton = btnKaydet;
        CancelButton = btnIptal;
    }

    private void Kaydet(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(tAd.Text))
        {
            MessageBox.Show("Ad Soyad zorunlu!");
            return;
        }
        try
        {
            var k = _mevcut ?? new Kisi();
            k.AdSoyad = tAd.Text.Trim();
            k.Telefon = tTel.Text.Trim();
            k.Telefon2 = tTel2.Text.Trim();
            k.Email = tEmail.Text.Trim();
            k.TC = tTC.Text.Trim();
            k.Adres = tAdres.Text.Trim();
            k.Notlar = tNot.Text.Trim();
            if (_mevcut == null) KisiRepo.Ekle(k);
            else KisiRepo.Guncelle(k);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
    }
}
