using ApartmanAidat.Data;
using ApartmanAidat.Helpers;
using ApartmanAidat.Models;

namespace ApartmanAidat.Forms;

public class TedarikcilerPaneli : UserControl
{
    private DataGridView grid = null!;
    private TextBox txtArama = null!;
    private Label lblOzet = null!;

    public TedarikcilerPaneli()
    {
        BackColor = Tema.Arkaplan;
        BuildUI();
        Load += (_, _) => YenidenYukle();
    }

    private void BuildUI()
    {
        var ust = new Panel { Dock = DockStyle.Top, Height = 75, BackColor = Tema.Arkaplan, Padding = new Padding(25, 18, 25, 12) };

        ust.Controls.Add(new Label
        {
            Text = "🏭 Tedarikçiler",
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            ForeColor = Tema.KoyuYazi,
            AutoSize = true,
            Location = new Point(25, 18)
        });

        txtArama = new TextBox
        {
            PlaceholderText = "🔍 Firma adı veya kategori ara...",
            Location = new Point(220, 22),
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

        var btnEkle = Tema.ButonOlustur("➕ Yeni Tedarikçi", Tema.AlacakliYesil, Color.White, 170);
        btnEkle.Margin = new Padding(8, 0, 0, 0);
        btnEkle.Click += (_, _) => YeniEkle();

        btnPanel.Controls.Add(btnSil);
        btnPanel.Controls.Add(btnDuzenle);
        btnPanel.Controls.Add(btnEkle);
        ust.Controls.Add(btnPanel);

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
        var liste = TedarikciRepo.Hepsi();
        var arama = txtArama.Text.Trim().ToLower();
        if (!string.IsNullOrEmpty(arama))
        {
            liste = liste.Where(t =>
                t.Ad.ToLower().Contains(arama) ||
                t.Kategori.ToLower().Contains(arama)
            ).ToList();
        }

        var tablo = new System.Data.DataTable();
        tablo.Columns.Add("Id", typeof(int));
        tablo.Columns.Add("Firma Adı");
        tablo.Columns.Add("Kategori");
        tablo.Columns.Add("Yetkili");
        tablo.Columns.Add("Telefon");
        tablo.Columns.Add("Toplam Harcama", typeof(decimal));
        decimal grandToplam = 0;
        foreach (var t in liste)
        {
            decimal harcama = TedarikciRepo.ToplamHarcama(t.Id);
            grandToplam += harcama;
            tablo.Rows.Add(t.Id, t.Ad, t.Kategori, t.Yetkili, t.Telefon, harcama);
        }
        grid.DataSource = tablo;
        if (grid.Columns["Id"] != null) grid.Columns["Id"]!.Visible = false;
        grid.Columns["Toplam Harcama"]!.DefaultCellStyle.Format = "N2";

        lblOzet.Text = $"   🏭 {liste.Count} tedarikçi   •   Toplam Harcama: {grandToplam:N2} ₺";
    }

    private void YeniEkle()
    {
        using var d = new TedarikciDuzenleDialog(null);
        if (d.ShowDialog(this) == DialogResult.OK) YenidenYukle();
    }

    private void SecileniDuzenle()
    {
        var id = SecimId();
        if (id == null) { MessageBox.Show("Lütfen bir tedarikçi seçin."); return; }
        var t = TedarikciRepo.Getir(id.Value);
        if (t == null) return;
        using var d = new TedarikciDuzenleDialog(t);
        if (d.ShowDialog(this) == DialogResult.OK) YenidenYukle();
    }

    private void SecileniSil()
    {
        var id = SecimId();
        if (id == null) { MessageBox.Show("Lütfen bir tedarikçi seçin."); return; }
        var t = TedarikciRepo.Getir(id.Value);
        if (t == null) return;

        if (MessageBox.Show($"'{t.Ad}' tedarikçisini silmek istediğinize emin misiniz?",
            "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            try
            {
                TedarikciRepo.Sil(id.Value);
                YenidenYukle();
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }
    }
}

// ============= TEDARİKÇİ DÜZENLEME DİALOG =============
public class TedarikciDuzenleDialog : Form
{
    private TextBox tAd = null!, tYetkili = null!, tTel = null!, tEmail = null!, tVergi = null!, tAdres = null!, tNot = null!;
    private ComboBox cbKategori = null!;
    private Tedarikci? _mevcut;

    public TedarikciDuzenleDialog(Tedarikci? mevcut)
    {
        _mevcut = mevcut;
        Text = mevcut == null ? "Yeni Tedarikçi" : $"Tedarikçi Düzenle - {mevcut.Ad}";
        Width = 620;
        Height = 640;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Tema.Arkaplan;
        Icon = LogoHelper.IkonYukle();

        var pnlUst = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Tema.Primary };
        pnlUst.Controls.Add(new Label
        {
            Text = mevcut == null ? "🏭 Yeni Tedarikçi" : "✏ Tedarikçi Düzenle",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(25, 0, 0, 0)
        });

        var icerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30, 25, 30, 15) };
        int xLbl = 0, xCtrl = 160, y = 10;

        icerik.Controls.Add(Tema.EtiketOlustur("Firma Adı: *", xLbl, y));
        tAd = new TextBox { Location = new Point(xCtrl, y), Width = 380, Height = 30, Font = new Font("Segoe UI", 11f) };
        icerik.Controls.Add(tAd);

        y += 48;
        icerik.Controls.Add(Tema.EtiketOlustur("Kategori:", xLbl, y));
        cbKategori = new ComboBox { Location = new Point(xCtrl, y), Width = 280, Height = 30, DropDownStyle = ComboBoxStyle.DropDown, Font = new Font("Segoe UI", 11f) };
        cbKategori.Items.AddRange(Tedarikci.Kategoriler);
        icerik.Controls.Add(cbKategori);

        y += 48;
        icerik.Controls.Add(Tema.EtiketOlustur("Yetkili:", xLbl, y));
        tYetkili = new TextBox { Location = new Point(xCtrl, y), Width = 280, Height = 30, Font = new Font("Segoe UI", 11f) };
        icerik.Controls.Add(tYetkili);

        y += 48;
        icerik.Controls.Add(Tema.EtiketOlustur("Telefon:", xLbl, y));
        tTel = new TextBox { Location = new Point(xCtrl, y), Width = 240, Height = 30, Font = new Font("Segoe UI", 11f) };
        icerik.Controls.Add(tTel);

        y += 48;
        icerik.Controls.Add(Tema.EtiketOlustur("E-posta:", xLbl, y));
        tEmail = new TextBox { Location = new Point(xCtrl, y), Width = 300, Height = 30, Font = new Font("Segoe UI", 11f) };
        icerik.Controls.Add(tEmail);

        y += 48;
        icerik.Controls.Add(Tema.EtiketOlustur("Vergi No:", xLbl, y));
        tVergi = new TextBox { Location = new Point(xCtrl, y), Width = 200, Height = 30, Font = new Font("Segoe UI", 11f) };
        icerik.Controls.Add(tVergi);

        y += 48;
        icerik.Controls.Add(Tema.EtiketOlustur("Adres:", xLbl, y));
        tAdres = new TextBox { Location = new Point(xCtrl, y), Width = 380, Height = 50, Multiline = true, Font = new Font("Segoe UI", 10f) };
        icerik.Controls.Add(tAdres);

        y += 68;
        icerik.Controls.Add(Tema.EtiketOlustur("Notlar:", xLbl, y));
        tNot = new TextBox { Location = new Point(xCtrl, y), Width = 380, Height = 50, Multiline = true, Font = new Font("Segoe UI", 10f) };
        icerik.Controls.Add(tNot);

        if (mevcut != null)
        {
            tAd.Text = mevcut.Ad;
            cbKategori.Text = mevcut.Kategori;
            tYetkili.Text = mevcut.Yetkili;
            tTel.Text = mevcut.Telefon;
            tEmail.Text = mevcut.Email;
            tVergi.Text = mevcut.VergiNo;
            tAdres.Text = mevcut.Adres;
            tNot.Text = mevcut.Notlar;
        }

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
            MessageBox.Show("Firma Adı zorunlu!");
            return;
        }
        try
        {
            var t = _mevcut ?? new Tedarikci();
            t.Ad = tAd.Text.Trim();
            t.Kategori = cbKategori.Text.Trim();
            t.Yetkili = tYetkili.Text.Trim();
            t.Telefon = tTel.Text.Trim();
            t.Email = tEmail.Text.Trim();
            t.VergiNo = tVergi.Text.Trim();
            t.Adres = tAdres.Text.Trim();
            t.Notlar = tNot.Text.Trim();
            if (_mevcut == null) TedarikciRepo.Ekle(t);
            else TedarikciRepo.Guncelle(t);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
    }
}
