using ApartmanAidat.Data;
using ApartmanAidat.Helpers;
using ApartmanAidat.Models;

namespace ApartmanAidat.Forms;

public class DairelerPaneli : UserControl
{
    private DataGridView grid = null!;
    public event EventHandler? VeriDegisti;

    public DairelerPaneli()
    {
        BackColor = Tema.Arkaplan;
        BuildUI();
        Load += (_, _) => YenidenYukle();
    }

    private void BuildUI()
    {
        var ust = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Tema.Arkaplan, Padding = new Padding(25, 20, 25, 15) };

        var btnEkle = Tema.ButonOlustur("➕ Yeni Daire", Tema.Primary, Color.White, 150);
        btnEkle.Location = new Point(25, 21);
        btnEkle.Click += (_, _) => Duzenle(null);

        var btnDuzenle = Tema.ButonOlustur("✏ Düzenle", Color.FromArgb(108, 117, 125), Color.White, 120);
        btnDuzenle.Location = new Point(185, 21);
        btnDuzenle.Click += (_, _) => SecileniDuzenle();

        var btnSil = Tema.ButonOlustur("🗑 Sil", Tema.BorcluKirmizi, Color.White, 90);
        btnSil.Location = new Point(315, 21);
        btnSil.Click += (_, _) => SecileniSil();

        var btnYenile = Tema.ButonOlustur("↻ Yenile", Color.FromArgb(108, 117, 125), Color.White, 110);
        btnYenile.Location = new Point(415, 21);
        btnYenile.Click += (_, _) => YenidenYukle();

        // YENİ: Belgeler
        var btnBelgeler = Tema.ButonOlustur("📁 Belgeler", Color.FromArgb(23, 162, 184), Color.White, 130);
        btnBelgeler.Location = new Point(535, 21);
        btnBelgeler.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        btnBelgeler.Click += (_, _) =>
        {
            var id = SecimId();
            if (id == null) { MessageBox.Show("Lütfen bir daire seçin."); return; }
            using var d = new DaireBelgelerDialog(id.Value);
            d.ShowDialog(this);
        };

        // YENİ: Kira Sözleşmesi Oluştur
        var btnKira = Tema.ButonOlustur("📄 Kira Sözleşmesi", Color.FromArgb(255, 140, 60), Color.White, 180);
        btnKira.Location = new Point(675, 21);
        btnKira.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        btnKira.Click += (_, _) =>
        {
            var id = SecimId();
            if (id == null) { MessageBox.Show("Lütfen bir daire seçin."); return; }
            using var d = new KiraSozlesmesiOlusturDialog(id.Value);
            d.ShowDialog(this);
        };

        ust.Controls.AddRange(new Control[] { btnEkle, btnDuzenle, btnSil, btnYenile, btnBelgeler, btnKira });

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

        var gridContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(25, 0, 25, 25), BackColor = Tema.Arkaplan };
        gridContainer.Controls.Add(grid);

        Controls.Add(gridContainer);
        Controls.Add(ust);
    }

    public void YenidenYukle()
    {
        var liste = DaireRepo.Hepsi();
        var tablo = new System.Data.DataTable();
        tablo.Columns.Add("Id", typeof(int));
        tablo.Columns.Add("Daire No");
        tablo.Columns.Add("Kat", typeof(int));
        tablo.Columns.Add("Tip");
        tablo.Columns.Add("m²");
        tablo.Columns.Add("Sahip");
        tablo.Columns.Add("Telefon");
        tablo.Columns.Add("Durum");
        tablo.Columns.Add("Kiracı");
        tablo.Columns.Add("Foto");
        foreach (var d in liste)
        {
            tablo.Rows.Add(d.Id, d.DaireNo, d.Kat,
                string.IsNullOrEmpty(d.DaireTipi) ? "-" : d.DaireTipi,
                d.M2 > 0 ? d.M2.ToString() : "-",
                d.SahipAdSoyad, d.Telefon,
                d.Kirada ? "Kirada" : "Sahip kullanıyor",
                d.Kirada ? $"{d.KiraciAdSoyad} ({d.KiraciTelefon})" : "-",
                string.IsNullOrEmpty(d.FotografYolu) ? "✗" : "✓");
        }
        grid.DataSource = tablo;
        if (grid.Columns["Id"] != null) grid.Columns["Id"]!.Visible = false;
        VeriDegisti?.Invoke(this, EventArgs.Empty);
    }

    private int? SecimId()
    {
        if (grid.SelectedRows.Count == 0) return null;
        return Convert.ToInt32(grid.SelectedRows[0].Cells["Id"].Value);
    }

    private void SecileniDuzenle()
    {
        var id = SecimId();
        if (id == null) { MessageBox.Show("Lütfen bir daire seçin."); return; }
        var d = DaireRepo.Getir(id.Value);
        if (d != null) Duzenle(d);
    }

    private void SecileniSil()
    {
        var id = SecimId();
        if (id == null) { MessageBox.Show("Lütfen bir daire seçin."); return; }
        if (MessageBox.Show("Bu daireyi silmek istediğinize emin misiniz?\n\nDikkat: Daireye ait TÜM aidat ve ödeme kayıtları da silinecek!",
            "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            DaireRepo.Sil(id.Value);
            YenidenYukle();
        }
    }

    private void Duzenle(Daire? mevcut)
    {
        using var dlg = new DaireDuzenleDialog(mevcut);
        if (dlg.ShowDialog(this) == DialogResult.OK) YenidenYukle();
    }
}

public class DaireDuzenleDialog : Form
{
    private TextBox tDaireNo = null!, tSahip = null!, tTel = null!, tKiraciAd = null!, tKiraciTel = null!, tNot = null!;
    private NumericUpDown nKat = null!, nM2 = null!, nNetM2 = null!, nArsaPayi = null!;
    private ComboBox cbDaireTipi = null!;
    private CheckBox cbKirada = null!, cbSadeceMalik = null!;
    private PictureBox picFoto = null!;
    private string _kaynakDosya = "";
    private Daire? _mevcut;

    public DaireDuzenleDialog(Daire? mevcut)
    {
        _mevcut = mevcut;

        Text = mevcut == null ? "Yeni Daire" : $"Daire Düzenle - {mevcut.DaireNo}";
        Width = 820;
        Height = 820;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Tema.Arkaplan;
        Icon = LogoHelper.IkonYukle();

        // ÜST: başlık
        var pnlUst = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Tema.Primary };
        pnlUst.Controls.Add(new Label
        {
            Text = mevcut == null ? "➕ Yeni Daire Ekle" : $"✏ Daire Düzenle - {mevcut.DaireNo}",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(25, 0, 0, 0)
        });

        // İÇERİK
        var icerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30, 30, 30, 20) };

        // SOL: Fotoğraf paneli
        var pnlFoto = new Panel { Location = new Point(30, 30), Size = new Size(200, 320), BackColor = Color.White };
        pnlFoto.Paint += (s, e) =>
        {
            using var pen = new Pen(Tema.KenarRenk, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlFoto.Width - 1, pnlFoto.Height - 1);
        };

        picFoto = new PictureBox
        {
            Size = new Size(170, 200),
            Location = new Point(15, 15),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.WhiteSmoke
        };

        var btnFotoYukle = new Button
        {
            Text = "📷 Fotoğraf Seç",
            Location = new Point(15, 225),
            Size = new Size(170, 38),
            BackColor = Tema.Primary, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnFotoYukle.FlatAppearance.BorderSize = 0;
        btnFotoYukle.Click += (_, _) => FotoSec();

        var btnFotoSil = new Button
        {
            Text = "🗑 Kaldır",
            Location = new Point(15, 270),
            Size = new Size(170, 32),
            BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f),
            Cursor = Cursors.Hand
        };
        btnFotoSil.FlatAppearance.BorderSize = 0;
        btnFotoSil.Click += (_, _) => FotoKaldir();

        pnlFoto.Controls.Add(picFoto);
        pnlFoto.Controls.Add(btnFotoYukle);
        pnlFoto.Controls.Add(btnFotoSil);

        // SAĞ: Form alanları (ferah!)
        int xLbl = 260, xCtrl = 410, y = 20;

        var lblNo = Tema.EtiketOlustur("Daire No:", xLbl, y);
        tDaireNo = new TextBox { Location = new Point(xCtrl, y + 3), Width = 220, Height = 30, Font = new Font("Segoe UI", 11f) };

        y += 48;
        var lblKat = Tema.EtiketOlustur("Kat:", xLbl, y);
        nKat = new NumericUpDown { Location = new Point(xCtrl, y + 3), Width = 100, Height = 30, Minimum = -5, Maximum = 50, Font = new Font("Segoe UI", 11f) };

        y += 48;
        var lblTip = Tema.EtiketOlustur("Daire Tipi:", xLbl, y);
        cbDaireTipi = new ComboBox
        {
            Location = new Point(xCtrl, y + 3),
            Width = 220, Height = 30,
            DropDownStyle = ComboBoxStyle.DropDown,
            Font = new Font("Segoe UI", 11f)
        };
        cbDaireTipi.Items.AddRange(Daire.DaireTipleri);

        y += 48;
        var lblM2 = Tema.EtiketOlustur("Brüt m²:", xLbl, y);
        nM2 = new NumericUpDown { Location = new Point(xCtrl, y + 3), Width = 90, Height = 30, Minimum = 0, Maximum = 9999, Font = new Font("Segoe UI", 11f) };
        var lblNetM2 = Tema.EtiketOlustur("Net m²:", xCtrl + 100, y);
        nNetM2 = new NumericUpDown { Location = new Point(xCtrl + 175, y + 3), Width = 90, Height = 30, Minimum = 0, Maximum = 9999, Font = new Font("Segoe UI", 11f) };

        y += 48;
        var lblArsa = Tema.EtiketOlustur("Arsa Payı:", xLbl, y);
        nArsaPayi = new NumericUpDown { Location = new Point(xCtrl, y + 3), Width = 110, Height = 30, Minimum = 0, Maximum = 100, DecimalPlaces = 4, Increment = 0.01M, Font = new Font("Segoe UI", 11f) };
        var lblArsaAciklama = new Label
        {
            Text = "(örn: 1/100 için 0.01 yazın)",
            Location = new Point(xCtrl + 120, y + 6),
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
            ForeColor = Tema.GriYazi
        };

        y += 48;
        cbSadeceMalik = new CheckBox
        {
            Text = "Demirbaş/ekstra giderlerde sadece kat malikine yansıt",
            Location = new Point(xCtrl, y + 3),
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Tema.KoyuYazi
        };

        y += 36;
        var lblSahip = Tema.EtiketOlustur("Sahip Ad Soyad:", xLbl, y);
        tSahip = new TextBox { Location = new Point(xCtrl, y + 3), Width = 250, Height = 30, Font = new Font("Segoe UI", 11f) };

        y += 48;
        var lblTel = Tema.EtiketOlustur("Sahip Telefon:", xLbl, y);
        tTel = new TextBox { Location = new Point(xCtrl, y + 3), Width = 250, Height = 30, Font = new Font("Segoe UI", 11f) };

        y += 48;
        cbKirada = new CheckBox
        {
            Text = "Daire kirada",
            Location = new Point(xCtrl, y + 3),
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Tema.Primary
        };
        cbKirada.CheckedChanged += (_, _) =>
        {
            tKiraciAd.Enabled = cbKirada.Checked;
            tKiraciTel.Enabled = cbKirada.Checked;
        };

        y += 38;
        var lblKAd = Tema.EtiketOlustur("Kiracı Ad Soyad:", xLbl, y);
        tKiraciAd = new TextBox { Location = new Point(xCtrl, y + 3), Width = 250, Height = 30, Font = new Font("Segoe UI", 11f), Enabled = false };

        y += 48;
        var lblKTel = Tema.EtiketOlustur("Kiracı Telefon:", xLbl, y);
        tKiraciTel = new TextBox { Location = new Point(xCtrl, y + 3), Width = 250, Height = 30, Font = new Font("Segoe UI", 11f), Enabled = false };

        y += 48;
        var lblNot = Tema.EtiketOlustur("Notlar:", xLbl, y);
        tNot = new TextBox { Location = new Point(xCtrl, y + 3), Width = 250, Height = 50, Multiline = true, Font = new Font("Segoe UI", 10f) };

        icerik.Controls.Add(pnlFoto);
        icerik.Controls.AddRange(new Control[]
        {
            lblNo, tDaireNo,
            lblKat, nKat,
            lblTip, cbDaireTipi,
            lblM2, nM2, lblNetM2, nNetM2,
            lblArsa, nArsaPayi, lblArsaAciklama,
            cbSadeceMalik,
            lblSahip, tSahip,
            lblTel, tTel,
            cbKirada,
            lblKAd, tKiraciAd,
            lblKTel, tKiraciTel,
            lblNot, tNot
        });

        // ALT: Butonlar
        var pnlBtn = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = Tema.Arkaplan };
        var btnIptal = new Button
        {
            Text = "İptal",
            DialogResult = DialogResult.Cancel,
            Width = 120, Height = 42,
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
            btnIptal.Location = new Point(pnlBtn.Width - 320, 15);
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
            tDaireNo.Text = mevcut.DaireNo;
            nKat.Value = mevcut.Kat;
            cbDaireTipi.Text = mevcut.DaireTipi;
            nM2.Value = mevcut.M2;
            nNetM2.Value = mevcut.NetM2;
            nArsaPayi.Value = mevcut.ArsaPayi;
            cbSadeceMalik.Checked = mevcut.SadeceMalik;
            tSahip.Text = mevcut.SahipAdSoyad;
            tTel.Text = mevcut.Telefon;
            cbKirada.Checked = mevcut.Kirada;
            tKiraciAd.Enabled = mevcut.Kirada;
            tKiraciTel.Enabled = mevcut.Kirada;
            tKiraciAd.Text = mevcut.KiraciAdSoyad;
            tKiraciTel.Text = mevcut.KiraciTelefon;
            tNot.Text = mevcut.Notlar;

            if (!string.IsNullOrEmpty(mevcut.FotografYolu))
            {
                picFoto.Image = FotografHelper.Yukle(mevcut.FotografYolu);
            }
        }
    }

    private void FotoSec()
    {
        using var ofd = new OpenFileDialog
        {
            Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp|Tüm Dosyalar|*.*",
            Title = "Fotoğraf Seç"
        };
        if (ofd.ShowDialog() == DialogResult.OK)
        {
            _kaynakDosya = ofd.FileName;
            try
            {
                using var fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read);
                picFoto.Image?.Dispose();
                picFoto.Image = Image.FromStream(fs);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Resim yüklenemedi: " + ex.Message);
            }
        }
    }

    private void FotoKaldir()
    {
        _kaynakDosya = "";
        picFoto.Image?.Dispose();
        picFoto.Image = null;
        if (_mevcut != null) _mevcut.FotografYolu = ""; // İşaretle
    }

    private void Kaydet(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(tDaireNo.Text))
        {
            MessageBox.Show("Daire No boş olamaz!");
            return;
        }

        try
        {
            var d = _mevcut ?? new Daire();
            d.DaireNo = tDaireNo.Text.Trim();
            d.Kat = (int)nKat.Value;
            d.DaireTipi = cbDaireTipi.Text.Trim();
            d.M2 = (int)nM2.Value;
            d.NetM2 = (int)nNetM2.Value;
            d.ArsaPayi = nArsaPayi.Value;
            d.SadeceMalik = cbSadeceMalik.Checked;
            d.SahipAdSoyad = tSahip.Text.Trim();
            d.Telefon = tTel.Text.Trim();
            d.Kirada = cbKirada.Checked;
            d.KiraciAdSoyad = tKiraciAd.Text.Trim();
            d.KiraciTelefon = tKiraciTel.Text.Trim();
            d.Notlar = tNot.Text.Trim();

            if (_mevcut == null)
            {
                d.FotografYolu = "";
                d.Id = DaireRepo.Ekle(d);
            }

            if (!string.IsNullOrEmpty(_kaynakDosya))
            {
                if (!string.IsNullOrEmpty(d.FotografYolu))
                {
                    var eskiYol = FotografHelper.TamYol(d.FotografYolu);
                    try { if (File.Exists(eskiYol)) File.Delete(eskiYol); } catch { }
                }

                picFoto.Image?.Dispose();
                picFoto.Image = null;
                d.FotografYolu = FotografHelper.KopyalaVeKaydet(_kaynakDosya, d.Id);
            }
            else if (picFoto.Image == null && _mevcut != null && !string.IsNullOrEmpty(_mevcut.FotografYolu))
            {
                var eskiYol = FotografHelper.TamYol(_mevcut.FotografYolu);
                try { if (File.Exists(eskiYol)) File.Delete(eskiYol); } catch { }
                d.FotografYolu = "";
            }

            DaireRepo.Guncelle(d);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kayıt hatası: " + ex.Message);
        }
    }
}
