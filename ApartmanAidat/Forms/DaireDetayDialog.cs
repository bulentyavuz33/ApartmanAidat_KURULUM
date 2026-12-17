using ApartmanAidat.Data;
using ApartmanAidat.Helpers;
using ApartmanAidat.Models;

namespace ApartmanAidat.Forms;

public class DaireDetayDialog : Form
{
    private readonly int _daireId;
    private Daire _daire = null!;
    private DataGridView grid = null!;
    private Label lblBakiye = null!;

    public DaireDetayDialog(int daireId)
    {
        _daireId = daireId;
        Width = 950;
        Height = 680;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Tema.Arkaplan;
        Icon = LogoHelper.IkonYukle();
        BuildUI();
        YenidenYukle();
    }

    private void BuildUI()
    {
        var d = DaireRepo.Getir(_daireId);
        if (d == null) { MessageBox.Show("Daire bulunamadı."); Close(); return; }
        _daire = d;
        Text = $"Daire {d.DaireNo} - {d.GoruntulenenAdSoyad}";

        // ÜST BAŞLIK (büyük, ferah)
        var pnlUst = new Panel { Dock = DockStyle.Top, Height = 140, BackColor = Tema.Primary };

        var avatarRenk = FotografHelper.IsmeGoreRenk(d.GoruntulenenAdSoyad);
        var pic = new PictureBox
        {
            Size = new Size(90, 90),
            Location = new Point(30, 25),
            SizeMode = PictureBoxSizeMode.StretchImage,
            Image = FotografHelper.AvatarOlustur(d.FotografYolu, d.GoruntulenenAdSoyad, 90, avatarRenk)
        };
        pnlUst.Controls.Add(pic);

        pnlUst.Controls.Add(new Label
        {
            Text = d.GoruntulenenAdSoyad,
            Font = new Font("Segoe UI", 18f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(140, 28),
            AutoSize = true
        });
        // Tip bilgisini hesapla
        var tipMetni = "";
        if (!string.IsNullOrEmpty(d.DaireTipi))
            tipMetni = $"  •  {d.DaireTipi}";
        if (d.M2 > 0)
            tipMetni += $"  •  {d.M2} m²";

        pnlUst.Controls.Add(new Label
        {
            Text = $"Daire {d.DaireNo}  •  Kat {d.Kat}  •  {d.DurumEtiketi}{tipMetni}",
            Font = new Font("Segoe UI", 11f),
            ForeColor = Color.FromArgb(200, 220, 240),
            Location = new Point(140, 65),
            AutoSize = true
        });
        pnlUst.Controls.Add(new Label
        {
            Text = $"📞 {(string.IsNullOrWhiteSpace(d.Telefon) ? "-" : d.Telefon)}" +
                   (d.Kirada && !string.IsNullOrWhiteSpace(d.KiraciTelefon) ? $"     •     Kiracı: {d.KiraciTelefon}" : ""),
            Font = new Font("Segoe UI", 10.5f),
            ForeColor = Color.FromArgb(200, 220, 240),
            Location = new Point(140, 92),
            AutoSize = true
        });

        // BAKİYE PANELİ
        var pnlBakiye = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Tema.Arkaplan, Padding = new Padding(25, 12, 25, 12) };
        lblBakiye = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };
        pnlBakiye.Controls.Add(lblBakiye);

        // ALT: Butonlar
        var pnlBtn = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = Tema.Arkaplan };
        var btnOdeme = new Button
        {
            Text = "💵 Ödeme Al",
            Width = 150, Height = 42,
            BackColor = Tema.Primary, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            Location = new Point(25, 15),
            Cursor = Cursors.Hand
        };
        btnOdeme.FlatAppearance.BorderSize = 0;
        btnOdeme.Click += (_, _) => OdemeAl();

        var btnMakbuz = new Button
        {
            Text = "📄 Son Ödeme Makbuzu",
            Width = 210, Height = 42,
            BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f),
            Location = new Point(185, 15),
            Cursor = Cursors.Hand
        };
        btnMakbuz.FlatAppearance.BorderSize = 0;
        btnMakbuz.Click += (_, _) => SonOdemeMakbuzu();

        var btnKapat = new Button
        {
            Text = "Kapat",
            Width = 120, Height = 42,
            DialogResult = DialogResult.OK,
            Font = new Font("Segoe UI", 10f),
            Location = new Point(0, 15)
        };
        pnlBtn.Resize += (_, _) => btnKapat.Location = new Point(pnlBtn.Width - 145, 15);
        pnlBtn.Controls.Add(btnOdeme);
        pnlBtn.Controls.Add(btnMakbuz);
        pnlBtn.Controls.Add(btnKapat);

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
            RowTemplate = { Height = 34 },
            DefaultCellStyle = { Padding = new Padding(8, 0, 8, 0) }
        };
        grid.CellFormatting += Grid_CellFormatting;

        var gridContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(25, 0, 25, 0), BackColor = Tema.Arkaplan };
        gridContainer.Controls.Add(grid);

        Controls.Add(gridContainer);
        Controls.Add(pnlBtn);
        Controls.Add(pnlBakiye);
        Controls.Add(pnlUst);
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

    private void YenidenYukle()
    {
        var aidatlar = AidatRepo.DaireyeGore(_daireId);
        var tablo = new System.Data.DataTable();
        tablo.Columns.Add("Id", typeof(int));
        tablo.Columns.Add("Dönem");
        tablo.Columns.Add("Tip");
        tablo.Columns.Add("Açıklama");
        tablo.Columns.Add("Tutar", typeof(decimal));
        tablo.Columns.Add("Ödenen", typeof(decimal));
        tablo.Columns.Add("Kalan", typeof(decimal));
        tablo.Columns.Add("Durum");
        foreach (var a in aidatlar)
            tablo.Rows.Add(a.Id, a.Donem, a.Tip, a.Aciklama, a.Tutar, a.OdenenTutar, a.Kalan, a.Durum);
        grid.DataSource = tablo;
        if (grid.Columns["Id"] != null) grid.Columns["Id"]!.Visible = false;
        grid.Columns["Tutar"]!.DefaultCellStyle.Format = "N2";
        grid.Columns["Ödenen"]!.DefaultCellStyle.Format = "N2";
        grid.Columns["Kalan"]!.DefaultCellStyle.Format = "N2";

        var bakiye = AidatRepo.DaireBakiye(_daireId);
        if (bakiye > 0.01m)
        {
            lblBakiye.Text = $"   💰 Toplam Borç: {bakiye:N2} ₺";
            lblBakiye.ForeColor = Tema.BorcluKirmizi;
        }
        else if (bakiye < -0.01m)
        {
            lblBakiye.Text = $"   ✓ Alacaklı: {Math.Abs(bakiye):N2} ₺ (fazla ödeme)";
            lblBakiye.ForeColor = Tema.AlacakliYesil;
        }
        else
        {
            lblBakiye.Text = "   ✓ Borç Yok - Hesabı temiz";
            lblBakiye.ForeColor = Tema.AlacakliYesil;
        }
    }

    private void OdemeAl()
    {
        var aidatlar = AidatRepo.DaireyeGore(_daireId).Where(a => !a.TamOdendi).OrderBy(a => a.Yil).ThenBy(a => a.Ay).ToList();
        if (aidatlar.Count == 0) { MessageBox.Show("Bu dairenin ödenmemiş aidatı yok!"); return; }
        using var dlg = new DaireOdemeDialog(_daireId, aidatlar);
        if (dlg.ShowDialog(this) == DialogResult.OK) YenidenYukle();
    }

    private void SonOdemeMakbuzu()
    {
        var aidatlar = AidatRepo.DaireyeGore(_daireId);
        Odeme? sonOdeme = null;
        Aidat? sonAidat = null;
        foreach (var a in aidatlar)
        {
            var odemeler = OdemeRepo.AidataGore(a.Id);
            foreach (var o in odemeler)
            {
                if (sonOdeme == null || o.OdemeTarihi > sonOdeme.OdemeTarihi)
                {
                    sonOdeme = o;
                    sonAidat = a;
                }
            }
        }
        if (sonOdeme == null || sonAidat == null) { MessageBox.Show("Bu daireye ait ödeme bulunamadı."); return; }

        try
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "PDF Dosyası|*.pdf",
                FileName = $"Makbuz_D{_daire.DaireNo}_{sonAidat.Yil}-{sonAidat.Ay:D2}.pdf"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            MakbuzOlusturucu.MakbuzOlustur(sfd.FileName, _daire, sonAidat, sonOdeme, AyarRepo.ApartmanAdi);
            if (MessageBox.Show("Makbuz oluşturuldu. Açmak ister misiniz?", "Başarılı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
            }
        }
        catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
    }
}
