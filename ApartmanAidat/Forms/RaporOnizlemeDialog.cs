using ApartmanAidat.Helpers;
using System.Diagnostics;

namespace ApartmanAidat.Forms;

/// <summary>
/// Rapor önizleme dialogu - PDF üretir ve Aç/Yazdır/Kaydet sunar.
/// </summary>
public class RaporOnizlemeDialog : Form
{
    private readonly string _raporBasligi;
    private readonly string _altBaslik;
    private readonly DataGridView _grid;
    private readonly string _ozet;
    private readonly bool _yatay;
    private string? _pdfYolu;

    private Label lblDurum = null!;
    private Button btnAc = null!, btnYazdir = null!, btnKaydet = null!;

    public RaporOnizlemeDialog(string raporBasligi, string altBaslik, DataGridView grid, string ozet, bool yatay = false)
    {
        _raporBasligi = raporBasligi;
        _altBaslik = altBaslik;
        _grid = grid;
        _ozet = ozet;
        _yatay = yatay;

        Text = $"📄 Yazdır / Önizle - {raporBasligi}";
        Width = 520; Height = 400;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Tema.Arkaplan;
        Icon = LogoHelper.IkonYukle();

        BuildUI();
        Shown += (_, _) => PdfHazirla();
    }

    private void BuildUI()
    {
        // Kapat butonu (Bottom)
        var pnlAlt = new Panel { Dock = DockStyle.Bottom, Height = 55, BackColor = Tema.Arkaplan };
        var btnKapat = new Button
        {
            Text = "Kapat",
            DialogResult = DialogResult.Cancel,
            Width = 110, Height = 36,
            Font = new Font("Segoe UI", 10f),
            Location = new Point(0, 10)
        };
        pnlAlt.Resize += (_, _) => btnKapat.Location = new Point(pnlAlt.Width - 135, 10);
        pnlAlt.Controls.Add(btnKapat);

        // Başlık (Top)
        var pnlUst = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Tema.Primary };
        pnlUst.Controls.Add(new Label
        {
            Text = "📄  Rapor Önizleme",
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(20, 12), AutoSize = true
        });
        pnlUst.Controls.Add(new Label
        {
            Text = _raporBasligi,
            Font = new Font("Segoe UI", 10f),
            ForeColor = Color.FromArgb(200, 220, 255),
            Location = new Point(22, 42), AutoSize = true
        });

        // İçerik (Fill)
        var pnlIcerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30, 20, 30, 10), BackColor = Tema.Arkaplan };

        lblDurum = new Label
        {
            Text = "⏳ PDF hazırlanıyor...",
            Location = new Point(0, 5),
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Italic),
            ForeColor = Tema.GriYazi
        };
        pnlIcerik.Controls.Add(lblDurum);

        int satirSay = 0;
        foreach (DataGridViewRow r in _grid.Rows) if (!r.IsNewRow) satirSay++;
        pnlIcerik.Controls.Add(new Label
        {
            Text = $"📊 Kayıt Sayısı: {satirSay}",
            Location = new Point(0, 40), AutoSize = true,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Tema.KoyuYazi
        });
        pnlIcerik.Controls.Add(new Label
        {
            Text = $"📐 Sayfa: {(_yatay ? "A4 Yatay" : "A4 Dikey")}",
            Location = new Point(0, 65), AutoSize = true,
            Font = new Font("Segoe UI", 10.5f),
            ForeColor = Tema.KoyuYazi
        });

        int btnY = 105;
        btnAc = YapiButon("👁  PDF'i Aç (Ön İzleme)", Color.FromArgb(23, 162, 184), btnY);
        btnAc.Click += (_, _) => PdfAc();
        pnlIcerik.Controls.Add(btnAc);

        btnYazdir = YapiButon("🖨  Yazdır", Tema.AlacakliYesil, btnY + 52);
        btnYazdir.Click += (_, _) => Yazdir();
        pnlIcerik.Controls.Add(btnYazdir);

        btnKaydet = YapiButon("💾  Farklı Kaydet (PDF)", Color.FromArgb(108, 117, 125), btnY + 104);
        btnKaydet.Click += (_, _) => FarkliKaydet();
        pnlIcerik.Controls.Add(btnKaydet);

        // SIRALAMA: Fill → Bottom → Top
        Controls.Add(pnlIcerik);
        Controls.Add(pnlAlt);
        Controls.Add(pnlUst);

        CancelButton = btnKapat;
    }

    private Button YapiButon(string metin, Color renk, int y)
    {
        var b = new Button
        {
            Text = metin,
            Location = new Point(0, y), Size = new Size(430, 42),
            BackColor = renk, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Enabled = false,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(20, 0, 0, 0)
        };
        b.FlatAppearance.BorderSize = 0;
        return b;
    }

    private void PdfHazirla()
    {
        try
        {
            var klasor = Path.Combine(Path.GetTempPath(), "ApartmanAidat_Raporlar");
            Directory.CreateDirectory(klasor);
            var temizAd = string.Join("_", _raporBasligi.Split(Path.GetInvalidFileNameChars()));
            _pdfYolu = Path.Combine(klasor, $"{temizAd}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");

            RaporPdfOlusturucu.GridPdf(_pdfYolu, _raporBasligi, _altBaslik, _grid, _ozet, _yatay);

            lblDurum.Text = "✓ PDF hazır!";
            lblDurum.ForeColor = Tema.AlacakliYesil;
            lblDurum.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);

            btnAc.Enabled = true;
            btnYazdir.Enabled = true;
            btnKaydet.Enabled = true;
        }
        catch (Exception ex)
        {
            lblDurum.Text = "✗ Hata: " + ex.Message;
            lblDurum.ForeColor = Tema.BorcluKirmizi;
            MessageBox.Show($"PDF hazırlanamadı:\n\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PdfAc()
    {
        if (string.IsNullOrEmpty(_pdfYolu) || !File.Exists(_pdfYolu)) return;
        try
        {
            Process.Start(new ProcessStartInfo { FileName = _pdfYolu, UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show("PDF açılamadı. PDF görüntüleyici kurulu olmalı.\n\n" + ex.Message, "Hata");
        }
    }

    private void Yazdir()
    {
        if (string.IsNullOrEmpty(_pdfYolu) || !File.Exists(_pdfYolu)) return;
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = _pdfYolu, Verb = "print",
                UseShellExecute = true, CreateNoWindow = true
            });
            MessageBox.Show("🖨 Yazdırma komutu gönderildi.", "Yazdır");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Yazdırılamadı: " + ex.Message, "Hata");
        }
    }

    private void FarkliKaydet()
    {
        if (string.IsNullOrEmpty(_pdfYolu) || !File.Exists(_pdfYolu)) return;
        using var sfd = new SaveFileDialog
        {
            Filter = "PDF Dosyası|*.pdf",
            FileName = $"{_raporBasligi}_{DateTime.Now:yyyyMMdd}.pdf"
        };
        if (sfd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                File.Copy(_pdfYolu, sfd.FileName, true);
                MessageBox.Show($"✓ Kaydedildi:\n{sfd.FileName}", "Başarılı");
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }
    }
}
