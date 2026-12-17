using ApartmanAidat.Helpers;

namespace ApartmanAidat.Forms;

public class AnaForm : Form
{
    private Panel pnlIcerik = null!;
    private DashboardPaneli? dash;
    private DairelerPaneli? daireler;
    private KisilerPaneli? kisiler;
    private AidatlarPaneli? aidatlar;
    private MasraflarPaneli? masraflar;
    private TedarikcilerPaneli? tedarikciler;
    private KasaPaneli? kasa;
    private RaporlarPaneli? raporlar;

    private readonly List<Button> menuBtns = new();
    private Button? aktifBtn;

    public AnaForm()
    {
        // DPI ölçeklendirme uyumu - kırpılma sorununu önler
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96F, 96F);

        Text = "Apartman Aidat Takip Sistemi - Bülent YAVUZ";
        Width = 1400;
        Height = 850;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Tema.Arkaplan;
        MinimumSize = new Size(1200, 750);
        Icon = LogoHelper.IkonYukle();

        BuildUI();
        DashboardGoster();

        // Layout ölçeklendikten sonra maximize et
        Load += (_, _) => WindowState = FormWindowState.Maximized;
    }

    private void BuildUI()
    {
        // SOL MENÜ - daha geniş, daha ferah
        var solMenu = new Panel
        {
            Dock = DockStyle.Left,
            Width = 240,
            BackColor = Tema.PrimaryDark
        };

        // Logo paneli - BY5 logo görseli ile (logo üstte, yazı altında - dikey hizalı)
        var pnlLogo = new Panel { Dock = DockStyle.Top, Height = 205, BackColor = Color.FromArgb(15, 15, 15) };

        var picLogo = new PictureBox
        {
            Size = new Size(80, 80),
            Location = new Point((240 - 80) / 2, 18),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent,
            Image = LogoHelper.BoyutluYukle(80, 80)
        };
        pnlLogo.Controls.Add(picLogo);

        var lblBaslik = new Label
        {
            Text = "Apartman",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = false,
            Size = new Size(240, 32),
            Location = new Point(0, 112),
            TextAlign = ContentAlignment.MiddleCenter
        };
        pnlLogo.Controls.Add(lblBaslik);

        var lblAlt = new Label
        {
            Text = "Aidat Sistemi",
            Font = new Font("Segoe UI", 10.5f),
            ForeColor = Color.FromArgb(180, 200, 220),
            AutoSize = false,
            Size = new Size(240, 28),
            Location = new Point(0, 148),
            TextAlign = ContentAlignment.MiddleCenter
        };
        pnlLogo.Controls.Add(lblAlt);
        solMenu.Controls.Add(pnlLogo);

        // Menü butonları - logodan sonra başla
        int btnY = 215;       // pnlLogo height (205) + 10 boşluk
        int btnYukseklik = 48;
        int aralik = 3;

        var btnDash = MenuButton("🏠   Ana Sayfa", btnY);
        btnDash.Click += (s, e) => { AktifYap((Button)s!); DashboardGoster(); };

        btnY += btnYukseklik + aralik;
        var btnDaire = MenuButton("🏘   Daireler", btnY);
        btnDaire.Click += (s, e) => { AktifYap((Button)s!); DairelerGoster(); };

        btnY += btnYukseklik + aralik;
        var btnKisi = MenuButton("👤   Kişiler", btnY);
        btnKisi.Click += (s, e) => { AktifYap((Button)s!); KisilerGoster(); };

        btnY += btnYukseklik + aralik;
        var btnAidat = MenuButton("💰   Aidatlar", btnY);
        btnAidat.Click += (s, e) => { AktifYap((Button)s!); AidatlarGoster(); };

        btnY += btnYukseklik + aralik;
        var btnMasraf = MenuButton("🧾   Masraflar", btnY);
        btnMasraf.Click += (s, e) => { AktifYap((Button)s!); MasraflarGoster(); };

        btnY += btnYukseklik + aralik;
        var btnTedarikci = MenuButton("🏭   Tedarikçiler", btnY);
        btnTedarikci.Click += (s, e) => { AktifYap((Button)s!); TedarikcilerGoster(); };

        btnY += btnYukseklik + aralik;
        var btnKasa = MenuButton("💼   Kasa", btnY);
        btnKasa.Click += (s, e) => { AktifYap((Button)s!); KasaGoster(); };

        btnY += btnYukseklik + aralik;
        var btnRapor = MenuButton("📊   Raporlar", btnY);
        btnRapor.Click += (s, e) => { AktifYap((Button)s!); RaporlarGoster(); };

        solMenu.Controls.Add(btnDash);
        solMenu.Controls.Add(btnDaire);
        solMenu.Controls.Add(btnKisi);
        solMenu.Controls.Add(btnAidat);
        solMenu.Controls.Add(btnMasraf);
        solMenu.Controls.Add(btnTedarikci);
        solMenu.Controls.Add(btnKasa);
        solMenu.Controls.Add(btnRapor);

        menuBtns.AddRange(new[] { btnDash, btnDaire, btnKisi, btnAidat, btnMasraf, btnTedarikci, btnKasa, btnRapor });

        // Alt bilgi paneli - Geliştirici + Hakkında
        var pnlAlt = new Panel { Dock = DockStyle.Bottom, Height = 155, BackColor = Tema.PrimaryDark };

        // Hakkında butonu
        var btnHakkinda = new Button
        {
            Text = "ℹ  Hakkında",
            Location = new Point(15, 12),
            Size = new Size(210, 36),
            BackColor = Color.FromArgb(15, 30, 55),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand
        };
        btnHakkinda.FlatAppearance.BorderColor = Color.FromArgb(60, 90, 130);
        btnHakkinda.FlatAppearance.BorderSize = 1;
        btnHakkinda.FlatAppearance.MouseOverBackColor = Tema.Primary;
        btnHakkinda.Click += (_, _) => { using var d = new HakkindaDialog(); d.ShowDialog(this); };
        pnlAlt.Controls.Add(btnHakkinda);

        // Geliştirici bilgisi - merkezi hizalı, sığ
        pnlAlt.Controls.Add(new Label
        {
            Text = "Geliştirici:",
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(150, 170, 200),
            Location = new Point(0, 62),
            Size = new Size(240, 16),
            TextAlign = ContentAlignment.MiddleCenter
        });
        pnlAlt.Controls.Add(new Label
        {
            Text = "Bülent YAVUZ",
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(0, 80),
            Size = new Size(240, 20),
            TextAlign = ContentAlignment.MiddleCenter
        });
        pnlAlt.Controls.Add(new Label
        {
            Text = "v1.0  •  Ücretsiz",
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(120, 140, 170),
            Location = new Point(0, 128),
            Size = new Size(240, 16),
            TextAlign = ContentAlignment.MiddleCenter
        });

        solMenu.Controls.Add(pnlAlt);

        pnlIcerik = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Arkaplan };

        Controls.Add(pnlIcerik);
        Controls.Add(solMenu);

        AktifYap(btnDash);
    }

    private Button MenuButton(string text, int top)
    {
        var b = new Button
        {
            Text = text,
            Location = new Point(0, top),
            Size = new Size(240, 48),
            BackColor = Tema.PrimaryDark,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(28, 0, 0, 0),
            Font = new Font("Segoe UI", 10.5f),
            Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = Tema.Primary;
        return b;
    }

    private void AktifYap(Button btn)
    {
        if (aktifBtn != null)
        {
            aktifBtn.BackColor = Tema.PrimaryDark;
            aktifBtn.Font = new Font("Segoe UI", 11f);
        }
        aktifBtn = btn;
        aktifBtn.BackColor = Tema.Primary;
        aktifBtn.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
    }

    private void IcerigiDegistir(Control yeniIcerik)
    {
        pnlIcerik.SuspendLayout();
        pnlIcerik.Controls.Clear();
        yeniIcerik.Dock = DockStyle.Fill;
        pnlIcerik.Controls.Add(yeniIcerik);
        pnlIcerik.ResumeLayout();
    }

    private void DashboardGoster()
    {
        if (dash == null) dash = new DashboardPaneli();
        else dash.YenidenYukle();
        IcerigiDegistir(dash);
    }

    private void DairelerGoster()
    {
        if (daireler == null) daireler = new DairelerPaneli();
        else daireler.YenidenYukle();
        IcerigiDegistir(daireler);
    }

    private void AidatlarGoster()
    {
        if (aidatlar == null) aidatlar = new AidatlarPaneli();
        else aidatlar.YenidenYukle();
        IcerigiDegistir(aidatlar);
    }

    private void MasraflarGoster()
    {
        if (masraflar == null) masraflar = new MasraflarPaneli();
        else masraflar.YenidenYukle();
        IcerigiDegistir(masraflar);
    }

    private void KisilerGoster()
    {
        if (kisiler == null) kisiler = new KisilerPaneli();
        else kisiler.YenidenYukle();
        IcerigiDegistir(kisiler);
    }

    private void TedarikcilerGoster()
    {
        if (tedarikciler == null) tedarikciler = new TedarikcilerPaneli();
        else tedarikciler.YenidenYukle();
        IcerigiDegistir(tedarikciler);
    }

    private void KasaGoster()
    {
        if (kasa == null) kasa = new KasaPaneli();
        else kasa.YenidenYukle();
        IcerigiDegistir(kasa);
    }

    private void RaporlarGoster()
    {
        if (raporlar == null) raporlar = new RaporlarPaneli();
        IcerigiDegistir(raporlar);
    }
}
