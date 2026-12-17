using ApartmanAidat.Data;
using ApartmanAidat.Helpers;
using ApartmanAidat.Models;

namespace ApartmanAidat.Forms;

public class DaireOdemeDialog : Form
{
    private readonly int _daireId;
    private readonly List<Aidat> _aidatlar;
    private ListBox lstAidat = null!;
    private NumericUpDown nTutar = null!;
    private TarihKutusu dpTarih = null!;
    private ComboBox cbYontem = null!;
    private TextBox tAcik = null!;
    private CheckBox cbMakbuz = null!;
    private CheckBox cbFIFO = null!;
    private Label lblBilgi = null!;

    public DaireOdemeDialog(int daireId, List<Aidat> odenmemisAidatlar)
    {
        _daireId = daireId;
        _aidatlar = odenmemisAidatlar;

        Text = "Ödeme Al";
        Width = 640;
        Height = 660;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Tema.Arkaplan;
        Icon = LogoHelper.IkonYukle();
        BuildUI();
    }

    private void BuildUI()
    {
        var daire = DaireRepo.Getir(_daireId);

        // ÜST: Başlık
        var pnlUst = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Tema.Primary };
        pnlUst.Controls.Add(new Label
        {
            Text = $"💵 Ödeme Al - Daire {daire?.DaireNo} ({daire?.GoruntulenenAdSoyad})",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(30, 0, 0, 0)
        });

        // ALT: Butonlar
        var pnlBtn = new Panel { Dock = DockStyle.Bottom, Height = 75, BackColor = Tema.Arkaplan };
        var btnIptal = new Button
        {
            Text = "İptal",
            Width = 110, Height = 42,
            DialogResult = DialogResult.Cancel,
            Font = new Font("Segoe UI", 10f),
            Location = new Point(30, 17)
        };
        var btnKaydet = new Button
        {
            Text = "✓ Ödeme Al",
            Width = 160, Height = 42,
            BackColor = Tema.AlacakliYesil, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            Location = new Point(150, 17),
            Cursor = Cursors.Hand
        };
        btnKaydet.FlatAppearance.BorderSize = 0;
        btnKaydet.Click += Kaydet;
        pnlBtn.Controls.Add(btnIptal);
        pnlBtn.Controls.Add(btnKaydet);

        // İÇERİK: ferah padding'lerle
        var icerik = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Arkaplan, Padding = new Padding(30, 25, 30, 10) };

        int xLbl = 30;
        int xCtrl = 200;
        int y = 25;

        // Aidat seçimi
        icerik.Controls.Add(new Label
        {
            Text = "Ödenecek Aidat:",
            Location = new Point(xLbl, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
        });
        y += 28;
        lstAidat = new ListBox
        {
            Location = new Point(xLbl, y),
            Width = 540, Height = 110,
            Font = new Font("Segoe UI", 10f)
        };
        foreach (var a in _aidatlar)
        {
            var durum = a.Gecikti ? "⚠ GECİKTİ" : (a.KismiOdendi ? "↻ Kısmi" : "● Bekliyor");
            lstAidat.Items.Add($"{a.Donem} - {a.Tip} - {a.Aciklama,-25}  Kalan: {a.Kalan,9:N2} ₺  [{durum}]");
        }
        if (lstAidat.Items.Count > 0) lstAidat.SelectedIndex = 0;
        lstAidat.SelectedIndexChanged += (_, _) => SecimDegisti();
        icerik.Controls.Add(lstAidat);

        y += 125;
        lblBilgi = new Label
        {
            Location = new Point(xLbl, y),
            Width = 540, Height = 42,
            BackColor = Tema.PrimaryLight,
            ForeColor = Tema.PrimaryDark,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(15, 0, 0, 0),
            Font = new Font("Segoe UI", 10f, FontStyle.Bold)
        };
        icerik.Controls.Add(lblBilgi);

        y += 60;

        // Tutar
        icerik.Controls.Add(Tema.EtiketOlustur("Ödenen Tutar (₺):", xLbl, y));
        nTutar = new NumericUpDown
        {
            Location = new Point(xCtrl, y),
            Width = 200, Height = 30,
            DecimalPlaces = 2,
            Minimum = 0.01M, Maximum = 999999,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };
        icerik.Controls.Add(nTutar);

        y += 42;
        // Tarih - ELLE YAZILABİLEN KUTU
        icerik.Controls.Add(Tema.EtiketOlustur("Ödeme Tarihi:", xLbl, y));
        dpTarih = new TarihKutusu
        {
            Location = new Point(xCtrl, y),
            Width = 200, Height = 30
        };
        dpTarih.Value = DateTime.Today;
        icerik.Controls.Add(dpTarih);

        y += 42;
        // Ödeme yöntemi
        icerik.Controls.Add(Tema.EtiketOlustur("Ödeme Yöntemi:", xLbl, y));
        cbYontem = new ComboBox
        {
            Location = new Point(xCtrl, y),
            Width = 250, Height = 30,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10.5f)
        };
        cbYontem.Items.AddRange(new[] { "Nakit", "Havale/EFT", "Kredi Kartı", "Diğer" });
        cbYontem.SelectedIndex = 0;
        icerik.Controls.Add(cbYontem);

        y += 42;
        // Açıklama
        icerik.Controls.Add(Tema.EtiketOlustur("Açıklama:", xLbl, y));
        tAcik = new TextBox
        {
            Location = new Point(xCtrl, y),
            Width = 350, Height = 30,
            Font = new Font("Segoe UI", 10.5f)
        };
        icerik.Controls.Add(tAcik);

        y += 42;
        cbMakbuz = new CheckBox
        {
            Text = "📄 Ödeme sonrası makbuz PDF oluştur",
            Location = new Point(xCtrl, y),
            AutoSize = true,
            Checked = true,
            Font = new Font("Segoe UI", 10f)
        };
        icerik.Controls.Add(cbMakbuz);

        // FIFO MOD
        cbFIFO = new CheckBox
        {
            Text = "🔄 Tüm açık borçlara otomatik dağıt (FIFO - eski borçtan başlayarak)",
            Location = new Point(xCtrl, y + 30),
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Tema.Primary,
            BackColor = Tema.PrimaryLight
        };
        cbFIFO.CheckedChanged += (_, _) =>
        {
            lstAidat.Enabled = !cbFIFO.Checked;
            if (cbFIFO.Checked)
            {
                lblBilgi.Text = $"   🔄 FIFO MOD: Yatırılan tutar, en eski borçtan başlayarak otomatik dağıtılacak.";
                lblBilgi.ForeColor = Tema.Primary;
            }
            else
            {
                SecimDegisti();
                lblBilgi.ForeColor = Tema.PrimaryDark;
            }
        };
        icerik.Controls.Add(cbFIFO);

        Controls.Add(icerik);
        Controls.Add(pnlBtn);
        Controls.Add(pnlUst);
        AcceptButton = btnKaydet;
        CancelButton = btnIptal;

        SecimDegisti();
    }

    private void SecimDegisti()
    {
        if (lstAidat.SelectedIndex < 0) return;
        var a = _aidatlar[lstAidat.SelectedIndex];
        lblBilgi.Text = $"   📌 {a.Donem} {a.Tip}:  Tutar {a.Tutar:N2} ₺   |   Ödenen {a.OdenenTutar:N2} ₺   |   KALAN {a.Kalan:N2} ₺";
        nTutar.Value = a.Kalan;
    }

    private void Kaydet(object? sender, EventArgs e)
    {
        if (nTutar.Value <= 0) { MessageBox.Show("Tutar 0'dan büyük olmalı."); return; }

        // FIFO MOD
        if (cbFIFO.Checked)
        {
            try
            {
                int sayi = OdemeRepo.FIFOOdemeAl(_daireId, nTutar.Value, dpTarih.Value.Date,
                    (string)cbYontem.SelectedItem!,
                    string.IsNullOrWhiteSpace(tAcik.Text) ? "FIFO Toplu Ödeme" : tAcik.Text.Trim());

                if (sayi == 0)
                {
                    MessageBox.Show("Bu daire için açık borç bulunamadı veya dağıtım yapılamadı.",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                MessageBox.Show(
                    $"✓ {nTutar.Value:N2} ₺ ödeme FIFO mantığıyla {sayi} aidata dağıtıldı.\n" +
                    $"   (Önce gecikme faizleri, sonra ana paralar - eski borçtan yeniye)",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
                return;
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); return; }
        }

        // NORMAL TEK AİDAT ÖDEME
        if (lstAidat.SelectedIndex < 0) { MessageBox.Show("Lütfen bir aidat seçin."); return; }
        var aidat = _aidatlar[lstAidat.SelectedIndex];

        if (nTutar.Value > aidat.Kalan)
        {
            var c = MessageBox.Show($"Ödenen tutar kalan borçtan fazla ({nTutar.Value:N2} > {aidat.Kalan:N2}).\nDevam edilsin mi?",
                "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (c != DialogResult.Yes) return;
        }

        try
        {
            var o = new Odeme
            {
                AidatId = aidat.Id,
                OdemeTarihi = dpTarih.Value.Date,
                Tutar = nTutar.Value,
                OdemeYontemi = (string)cbYontem.SelectedItem!,
                Aciklama = tAcik.Text.Trim()
            };
            var yeniId = OdemeRepo.Ekle(o);
            o.Id = yeniId;

            if (cbMakbuz.Checked)
            {
                var daire = DaireRepo.Getir(_daireId);
                if (daire != null)
                {
                    using var sfd = new SaveFileDialog
                    {
                        Filter = "PDF Dosyası|*.pdf",
                        FileName = $"Makbuz_D{daire.DaireNo}_{aidat.Yil}-{aidat.Ay:D2}.pdf"
                    };
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        MakbuzOlusturucu.MakbuzOlustur(sfd.FileName, daire, aidat, o, AyarRepo.ApartmanAdi);
                        if (MessageBox.Show("Makbuz oluşturuldu. Açmak ister misiniz?", "Başarılı",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                        }
                    }
                }
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Hata: " + ex.Message);
        }
    }
}
