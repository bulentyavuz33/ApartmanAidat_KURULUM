using ApartmanAidat.Data;
using ApartmanAidat.Helpers;
using ApartmanAidat.Models;

namespace ApartmanAidat.Forms;

/// <summary>
/// Kira sözleşmesi oluşturma formu - PDF üretir, daire arşivine kaydeder.
/// </summary>
public class KiraSozlesmesiOlusturDialog : Form
{
    private readonly int _daireId;
    private readonly Daire? _daire;

    private TextBox tSahipAd = null!, tSahipTC = null!, tSahipTel = null!, tSahipAdres = null!;
    private TextBox tKiraciAd = null!, tKiraciTC = null!, tKiraciTel = null!;
    private TextBox tApAdres = null!;
    private TarihKutusu dpBas = null!;
    private NumericUpDown nSure = null!, nKira = null!, nDepozito = null!;
    private ComboBox cbOdemeGunu = null!;

    public KiraSozlesmesiOlusturDialog(int daireId)
    {
        _daireId = daireId;
        _daire = DaireRepo.Getir(daireId);

        Text = "📄 Kira Sözleşmesi Oluştur";
        Width = 780; Height = 780;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Tema.Arkaplan;
        Icon = LogoHelper.IkonYukle();

        BuildUI();
        BilgileriDoldur();
    }

    private void BuildUI()
    {
        var pnlBaslik = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Tema.Primary };
        pnlBaslik.Controls.Add(new Label
        {
            Text = "📄  Kira Sözleşmesi Oluştur",
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(20, 8), AutoSize = true
        });
        pnlBaslik.Controls.Add(new Label
        {
            Text = "Bilgileri doldurun, PDF olarak üretilip daire arşivine kaydedilecek.",
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Color.FromArgb(200, 220, 255),
            Location = new Point(22, 36), AutoSize = true
        });

        var pnlAlt = new Panel { Dock = DockStyle.Bottom, Height = 65, BackColor = Tema.Arkaplan, Padding = new Padding(20, 12, 20, 12) };
        var btnIptal = new Button
        {
            Text = "İptal", DialogResult = DialogResult.Cancel,
            Width = 110, Height = 40,
            Font = new Font("Segoe UI", 10f)
        };
        var btnUret = new Button
        {
            Text = "✓ PDF Üret ve Arşive Kaydet",
            Width = 280, Height = 40,
            BackColor = Tema.AlacakliYesil, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnUret.FlatAppearance.BorderSize = 0;
        btnUret.Click += (_, _) => Uret();
        pnlAlt.Resize += (_, _) =>
        {
            btnUret.Location = new Point(pnlAlt.Width - 300, 12);
            btnIptal.Location = new Point(pnlAlt.Width - 430, 12);
        };
        pnlAlt.Controls.Add(btnUret);
        pnlAlt.Controls.Add(btnIptal);

        var pnlIcerik = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(25, 15, 25, 15), BackColor = Color.White };

        int y = 0;
        y = BolumBasligi(pnlIcerik, "1. KİRAYA VEREN (Ev Sahibi)", y);
        y = SatirEkle(pnlIcerik, "Ad Soyad *:", y, out tSahipAd, 400);
        y = SatirEkle(pnlIcerik, "T.C. Kimlik No:", y, out tSahipTC, 250);
        tSahipTC.MaxLength = 11;
        y = SatirEkle(pnlIcerik, "Telefon:", y, out tSahipTel, 250);
        y = SatirEkle(pnlIcerik, "Adres:", y, out tSahipAdres, 500);
        y += 15;

        y = BolumBasligi(pnlIcerik, "2. KİRACI", y);
        y = SatirEkle(pnlIcerik, "Ad Soyad *:", y, out tKiraciAd, 400);
        y = SatirEkle(pnlIcerik, "T.C. Kimlik No:", y, out tKiraciTC, 250);
        tKiraciTC.MaxLength = 11;
        y = SatirEkle(pnlIcerik, "Telefon:", y, out tKiraciTel, 250);
        y += 15;

        y = BolumBasligi(pnlIcerik, "3. TAŞINMAZ BİLGİSİ", y);
        y = SatirEkle(pnlIcerik, "Bina Adresi:", y, out tApAdres, 500);
        y += 15;

        y = BolumBasligi(pnlIcerik, "4. KİRA ŞARTLARI", y);

        pnlIcerik.Controls.Add(new Label { Text = "Başlangıç Tarihi:", Location = new Point(0, y + 6), AutoSize = true, Font = new Font("Segoe UI", 10.5f) });
        dpBas = new TarihKutusu { Location = new Point(160, y + 3), Width = 180, Height = 32 };
        dpBas.Value = DateTime.Today;
        pnlIcerik.Controls.Add(dpBas);
        y += 46;

        pnlIcerik.Controls.Add(new Label { Text = "Süre (Ay):", Location = new Point(0, y + 6), AutoSize = true, Font = new Font("Segoe UI", 10.5f) });
        nSure = new NumericUpDown
        {
            Location = new Point(160, y + 3), Width = 100, Height = 32,
            Minimum = 1, Maximum = 120, Value = 12,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };
        pnlIcerik.Controls.Add(nSure);
        pnlIcerik.Controls.Add(new Label { Text = "(varsayılan: 12 ay)", Location = new Point(270, y + 6), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Italic), ForeColor = Tema.GriYazi });
        y += 46;

        pnlIcerik.Controls.Add(new Label { Text = "Aylık Kira (₺) *:", Location = new Point(0, y + 6), AutoSize = true, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold) });
        nKira = new NumericUpDown
        {
            Location = new Point(160, y + 3), Width = 180, Height = 32,
            Minimum = 0, Maximum = 9999999, DecimalPlaces = 2, Increment = 100,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold)
        };
        pnlIcerik.Controls.Add(nKira);
        y += 46;

        pnlIcerik.Controls.Add(new Label { Text = "Ödeme Günü:", Location = new Point(0, y + 6), AutoSize = true, Font = new Font("Segoe UI", 10.5f) });
        cbOdemeGunu = new ComboBox
        {
            Location = new Point(160, y + 3), Width = 100, Height = 32,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 11f)
        };
        for (int i = 1; i <= 28; i++) cbOdemeGunu.Items.Add(i.ToString());
        cbOdemeGunu.SelectedIndex = 4;
        pnlIcerik.Controls.Add(cbOdemeGunu);
        pnlIcerik.Controls.Add(new Label { Text = "(her ayın kaçında)", Location = new Point(270, y + 6), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Italic), ForeColor = Tema.GriYazi });
        y += 46;

        pnlIcerik.Controls.Add(new Label { Text = "Depozito (₺):", Location = new Point(0, y + 6), AutoSize = true, Font = new Font("Segoe UI", 10.5f) });
        nDepozito = new NumericUpDown
        {
            Location = new Point(160, y + 3), Width = 180, Height = 32,
            Minimum = 0, Maximum = 9999999, DecimalPlaces = 2, Increment = 100,
            Font = new Font("Segoe UI", 11f)
        };
        pnlIcerik.Controls.Add(nDepozito);

        // Sıra: Fill → Bottom → Top
        Controls.Add(pnlIcerik);
        Controls.Add(pnlAlt);
        Controls.Add(pnlBaslik);

        AcceptButton = btnUret;
        CancelButton = btnIptal;
    }

    private int BolumBasligi(Panel pnl, string metin, int y)
    {
        pnl.Controls.Add(new Label
        {
            Text = metin,
            Location = new Point(0, y), AutoSize = true,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = Tema.Primary
        });
        pnl.Controls.Add(new Panel
        {
            Location = new Point(0, y + 24),
            Size = new Size(660, 1),
            BackColor = Color.FromArgb(210, 220, 230)
        });
        return y + 34;
    }

    private int SatirEkle(Panel pnl, string etiket, int y, out TextBox tb, int genislik)
    {
        pnl.Controls.Add(new Label
        {
            Text = etiket, Location = new Point(0, y + 6),
            AutoSize = true, Font = new Font("Segoe UI", 10.5f)
        });
        tb = new TextBox
        {
            Location = new Point(160, y + 3),
            Width = genislik, Height = 30,
            Font = new Font("Segoe UI", 10.5f)
        };
        pnl.Controls.Add(tb);
        return y + 42;
    }

    private void BilgileriDoldur()
    {
        if (_daire == null) return;
        tSahipAd.Text = _daire.SahipAdSoyad;
        tSahipTel.Text = _daire.Telefon;
        tKiraciAd.Text = _daire.KiraciAdSoyad;
        tKiraciTel.Text = _daire.KiraciTelefon;
    }

    private void Uret()
    {
        if (string.IsNullOrWhiteSpace(tSahipAd.Text))
        { MessageBox.Show("Ev sahibinin adı zorunlu!", "Eksik Bilgi"); return; }
        if (string.IsNullOrWhiteSpace(tKiraciAd.Text))
        { MessageBox.Show("Kiracı adı zorunlu!", "Eksik Bilgi"); return; }
        if (nKira.Value <= 0)
        { MessageBox.Show("Aylık kira 0'dan büyük olmalı!", "Eksik Bilgi"); return; }

        try
        {
            var bilgi = new KiraSozlesmesiUretici.SozlesmeBilgi
            {
                ApartmanAdi = AyarRepo.ApartmanAdi,
                ApartmanAdresi = tApAdres.Text.Trim(),
                DaireNo = _daire?.DaireNo ?? "-",
                Kat = _daire?.Kat ?? 0,
                DaireTipi = _daire?.DaireTipi ?? "",
                M2 = _daire?.M2 ?? 0,
                KiralayanAdSoyad = tSahipAd.Text.Trim(),
                KiralayanTC = tSahipTC.Text.Trim(),
                KiralayanTelefon = tSahipTel.Text.Trim(),
                KiralayanAdres = tSahipAdres.Text.Trim(),
                KiraciAdSoyad = tKiraciAd.Text.Trim(),
                KiraciTC = tKiraciTC.Text.Trim(),
                KiraciTelefon = tKiraciTel.Text.Trim(),
                BaslangicTarihi = dpBas.Value,
                SureAy = (int)nSure.Value,
                AylikKira = nKira.Value,
                OdemeGunu = cbOdemeGunu.SelectedItem?.ToString() ?? "5",
                Depozito = nDepozito.Value
            };

            var klasor = DaireBelgeHelper.KategoriKlasoru(_daireId, DaireBelgeHelper.KATEGORI_SOZLESME);
            var dosyaAdi = $"Kira_Sozlesmesi_{dpBas.Value:yyyyMMdd}_{DateTime.Now:HHmmss}.pdf";
            var yol = Path.Combine(klasor, dosyaAdi);

            KiraSozlesmesiUretici.SozlesmeOlustur(yol, bilgi);

            var sonuc = MessageBox.Show(
                $"✓ Kira sözleşmesi PDF'i oluşturuldu!\n\nKonum:\n{yol}\n\nŞimdi açmak ister misiniz?",
                "Başarılı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (sonuc == DialogResult.Yes)
            {
                try { DaireBelgeHelper.Ac(yol); }
                catch (Exception ex) { MessageBox.Show("PDF açılamadı: " + ex.Message); }
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Sözleşme üretilemedi:\n\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
