using ApartmanAidat.Data;
using ApartmanAidat.Helpers;
using ApartmanAidat.Models;

namespace ApartmanAidat.Forms;

public class DashboardPaneli : UserControl
{
    private Label lblApartman = null!;
    private Panel pnlIstatistik = null!;
    private FlowLayoutPanel pnlKartlar = null!;
    private BinaGorunumu binaGorunumu = null!;
    private Panel pnlIcerikKonteyneri = null!;
    private TextBox txtArama = null!;
    private ComboBox cbFiltre = null!;
    private Button btnKartGorunum = null!, btnBinaGorunum = null!;
    private bool _binaGorunumAktif = false;

    public DashboardPaneli()
    {
        BackColor = Tema.Arkaplan;
        BuildUI();
        Load += (_, _) => YenidenYukle();
    }

    private void BuildUI()
    {
        // EN ÜST: Apartman başlığı ve ayarlar (yüksek, ferah)
        var ustSerit = new Panel
        {
            Dock = DockStyle.Top,
            Height = 90,
            BackColor = Tema.Primary
        };

        lblApartman = new Label
        {
            Text = "🏢 Apartman Yönetimi",
            Font = new Font("Segoe UI", 20f, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(35, 0, 0, 0)
        };

        var pnlSagBtn = new Panel { Dock = DockStyle.Right, Width = 160, BackColor = Tema.Primary };
        var btnAyar = new Button
        {
            Text = "⚙ Ayarlar",
            BackColor = Tema.PrimaryDark,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Width = 130,
            Height = 40,
            Location = new Point(15, 25),
            Cursor = Cursors.Hand
        };
        btnAyar.FlatAppearance.BorderSize = 0;
        btnAyar.Click += (_, _) => { using var d = new AyarDialog(); if (d.ShowDialog(this) == DialogResult.OK) YenidenYukle(); };
        pnlSagBtn.Controls.Add(btnAyar);

        ustSerit.Controls.Add(pnlSagBtn);
        ustSerit.Controls.Add(lblApartman);

        // İstatistik şeridi
        pnlIstatistik = new Panel
        {
            Dock = DockStyle.Top,
            Height = 140,
            BackColor = Tema.Arkaplan,
            Padding = new Padding(30, 25, 30, 10)
        };

        // Arama ve filtre şeridi
        var pnlAraFiltre = new Panel
        {
            Dock = DockStyle.Top,
            Height = 75,
            BackColor = Tema.Arkaplan,
            Padding = new Padding(30, 15, 30, 15)
        };
        var lblBaslik = new Label
        {
            Text = "🏠 Daireler",
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = Tema.KoyuYazi,
            AutoSize = true,
            Location = new Point(30, 25)
        };

        // GÖRÜNÜM DEĞİŞTİRME BUTONLARI
        btnKartGorunum = new Button
        {
            Text = "▦ Kart",
            Size = new Size(80, 32),
            Location = new Point(180, 22),
            BackColor = Tema.Primary,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnKartGorunum.FlatAppearance.BorderSize = 0;
        btnKartGorunum.Click += (_, _) => GorunumDegistir(false);

        btnBinaGorunum = new Button
        {
            Text = "🏢 Bina",
            Size = new Size(80, 32),
            Location = new Point(262, 22),
            BackColor = Color.FromArgb(200, 210, 225),
            ForeColor = Tema.PrimaryDark,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnBinaGorunum.FlatAppearance.BorderSize = 0;
        btnBinaGorunum.Click += (_, _) => GorunumDegistir(true);

        txtArama = new TextBox
        {
            PlaceholderText = "🔍 İsim veya daire no ara...",
            Width = 280,
            Height = 32,
            Font = new Font("Segoe UI", 10.5f)
        };
        txtArama.TextChanged += (_, _) => YenidenYukle();

        cbFiltre = new ComboBox
        {
            Width = 180,
            Height = 32,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10.5f)
        };
        cbFiltre.Items.AddRange(new[] { "Tüm Daireler", "Sadece Borçlular", "Sadece Ödeyenler", "Alacaklılar" });
        cbFiltre.SelectedIndex = 0;
        cbFiltre.SelectedIndexChanged += (_, _) => YenidenYukle();

        pnlAraFiltre.Resize += (_, _) =>
        {
            txtArama.Location = new Point(pnlAraFiltre.Width - 310, 20);
            cbFiltre.Location = new Point(pnlAraFiltre.Width - 310 - 200, 20);
        };
        pnlAraFiltre.Controls.Add(lblBaslik);
        pnlAraFiltre.Controls.Add(btnKartGorunum);
        pnlAraFiltre.Controls.Add(btnBinaGorunum);
        pnlAraFiltre.Controls.Add(txtArama);
        pnlAraFiltre.Controls.Add(cbFiltre);

        // İçerik konteyneri - hem kartları hem bina görünümünü tutar
        pnlIcerikKonteyneri = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.Arkaplan
        };

        // Kart konteyneri
        pnlKartlar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Tema.Arkaplan,
            Padding = new Padding(22, 0, 22, 22),
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Visible = true
        };

        // Bina görünümü
        binaGorunumu = new BinaGorunumu
        {
            Dock = DockStyle.Fill,
            Visible = false
        };
        binaGorunumu.DaireTiklandi += DaireDetayAc;

        pnlIcerikKonteyneri.Controls.Add(pnlKartlar);
        pnlIcerikKonteyneri.Controls.Add(binaGorunumu);

        Controls.Add(pnlIcerikKonteyneri);
        Controls.Add(pnlAraFiltre);
        Controls.Add(pnlIstatistik);
        Controls.Add(ustSerit);
    }

    private void GorunumDegistir(bool binaModuna)
    {
        _binaGorunumAktif = binaModuna;

        // Buton stillerini güncelle
        if (binaModuna)
        {
            btnBinaGorunum.BackColor = Tema.Primary;
            btnBinaGorunum.ForeColor = Color.White;
            btnKartGorunum.BackColor = Color.FromArgb(200, 210, 225);
            btnKartGorunum.ForeColor = Tema.PrimaryDark;
            // Arama/filtre bina modunda anlamsız - gizle
            txtArama.Visible = false;
            cbFiltre.Visible = false;
        }
        else
        {
            btnKartGorunum.BackColor = Tema.Primary;
            btnKartGorunum.ForeColor = Color.White;
            btnBinaGorunum.BackColor = Color.FromArgb(200, 210, 225);
            btnBinaGorunum.ForeColor = Tema.PrimaryDark;
            txtArama.Visible = true;
            cbFiltre.Visible = true;
        }

        pnlKartlar.Visible = !binaModuna;
        binaGorunumu.Visible = binaModuna;

        if (binaModuna) binaGorunumu.Yenile();
        else YenidenYukle();
    }

    public void YenidenYukle()
    {
        lblApartman.Text = "🏢 " + AyarRepo.ApartmanAdi;

        var daireler = DaireRepo.Hepsi();

        decimal toplamBorc = 0, toplamAlacak = 0;
        int borcluSayisi = 0;
        var bakiyeMap = new Dictionary<int, decimal>();
        foreach (var d in daireler)
        {
            var b = AidatRepo.DaireBakiye(d.Id);
            bakiyeMap[d.Id] = b;
            if (b > 0.01m) { toplamBorc += b; borcluSayisi++; }
            else if (b < -0.01m) toplamAlacak += Math.Abs(b);
        }

        // İstatistik kartları (5 kart: Daire, Borçlu, Borç, Alacak, Kasa)
        pnlIstatistik.Controls.Clear();
        pnlIstatistik.Controls.Add(IstatistikKarti("🏠 Toplam Daire", daireler.Count.ToString(), Tema.Primary));
        pnlIstatistik.Controls.Add(IstatistikKarti("⚠ Borçlu Daire", borcluSayisi.ToString(), Tema.BorcluKirmizi));
        pnlIstatistik.Controls.Add(IstatistikKarti("💰 Toplam Borç", $"{toplamBorc:N2} ₺", Tema.BorcluKirmizi));
        pnlIstatistik.Controls.Add(IstatistikKarti("✓ Alacaklı", $"{toplamAlacak:N2} ₺", Tema.AlacakliYesil));

        // Kasa bakiyesi
        var kasaBakiye = KasaRepo.AnlikBakiye();
        var kasaRenk = kasaBakiye >= 0 ? Tema.AlacakliYesil : Tema.BorcluKirmizi;
        pnlIstatistik.Controls.Add(IstatistikKarti("💼 Kasa Bakiye", $"{kasaBakiye:N2} ₺", kasaRenk));

        pnlIstatistik.Resize -= IstatistikYerlestir!;
        pnlIstatistik.Resize += IstatistikYerlestir!;
        IstatistikYerlestir(pnlIstatistik, EventArgs.Empty);

        // Bina görünümü aktifse onu yenile, gerisini atla
        if (_binaGorunumAktif)
        {
            binaGorunumu.Yenile();
            return;
        }

        // Daire kartları
        var arama = txtArama.Text.Trim().ToLower();
        int filtre = cbFiltre.SelectedIndex;

        pnlKartlar.SuspendLayout();
        pnlKartlar.Controls.Clear();

        foreach (var d in daireler)
        {
            var b = bakiyeMap[d.Id];

            if (filtre == 1 && b <= 0.01m) continue;
            if (filtre == 2 && b > 0.01m) continue;
            if (filtre == 3 && b >= -0.01m) continue;

            if (!string.IsNullOrEmpty(arama))
            {
                var hedef = ($"{d.DaireNo} {d.SahipAdSoyad} {d.KiraciAdSoyad} {d.Telefon}").ToLower();
                if (!hedef.Contains(arama)) continue;
            }

            var kart = new DaireKarti(d, b);
            kart.KartaTiklandi += (_, _) => DaireDetayAc(d.Id);
            kart.OdemeAlIstendi += (_, _) => DaireOdemeAl(d.Id);
            pnlKartlar.Controls.Add(kart);
        }

        if (pnlKartlar.Controls.Count == 0)
        {
            var bos = new Label
            {
                Text = daireler.Count == 0
                    ? "📭 Henüz daire eklenmemiş.\n\n'Daireler' sekmesinden ekleyebilirsiniz."
                    : "🔍 Filtreye uygun daire bulunamadı.",
                Font = new Font("Segoe UI", 12f),
                ForeColor = Tema.GriYazi,
                AutoSize = false,
                Width = 700, Height = 120,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(50, 80, 0, 0)
            };
            pnlKartlar.Controls.Add(bos);
        }

        pnlKartlar.ResumeLayout();
    }

    private void IstatistikYerlestir(object sender, EventArgs e)
    {
        if (pnlIstatistik.Controls.Count != 5) return;
        int aralik = 14;
        int genislik = (pnlIstatistik.ClientSize.Width - 60 - aralik * 4) / 5;
        int yukseklik = 100;
        for (int i = 0; i < 5; i++)
        {
            var c = pnlIstatistik.Controls[i];
            c.Location = new Point(30 + i * (genislik + aralik), 15);
            c.Size = new Size(genislik, yukseklik);
        }
    }

    private Panel IstatistikKarti(string baslik, string deger, Color renk)
    {
        var p = new Panel { BackColor = Tema.KartArkaplan };
        var serit = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = renk };
        var lblBaslik = new Label
        {
            Text = baslik,
            Font = new Font("Segoe UI", 10f),
            ForeColor = Tema.GriYazi,
            Location = new Point(20, 18),
            AutoSize = true
        };
        var lblDeger = new Label
        {
            Text = deger,
            Font = new Font("Segoe UI", 20f, FontStyle.Bold),
            ForeColor = renk,
            Location = new Point(20, 45),
            AutoSize = true
        };
        p.Controls.Add(serit);
        p.Controls.Add(lblBaslik);
        p.Controls.Add(lblDeger);
        p.Paint += (s, e) =>
        {
            using var pen = new Pen(Tema.KenarRenk, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
        };
        return p;
    }

    private void DaireDetayAc(int daireId)
    {
        using var dlg = new DaireDetayDialog(daireId);
        dlg.ShowDialog(this);
        YenidenYukle();
    }

    private void DaireOdemeAl(int daireId)
    {
        var aidatlar = AidatRepo.DaireyeGore(daireId).Where(a => !a.TamOdendi).OrderBy(a => a.Yil).ThenBy(a => a.Ay).ToList();
        if (aidatlar.Count == 0)
        {
            MessageBox.Show("Bu dairenin ödenmemiş aidatı yok!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dlg = new DaireOdemeDialog(daireId, aidatlar);
        if (dlg.ShowDialog(this) == DialogResult.OK) YenidenYukle();
    }
}
