using ApartmanAidat.Helpers;

namespace ApartmanAidat.Forms;

public class HakkindaDialog : Form
{
    public HakkindaDialog()
    {
        Text = "Hakkında";
        Width = 560;
        Height = 640;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Color.FromArgb(15, 15, 15); // Logo arka planı ile uyumlu koyu zemin
        Icon = LogoHelper.IkonYukle();

        // ÜST: Logo + isim
        var pnlLogo = new Panel
        {
            Dock = DockStyle.Top,
            Height = 240,
            BackColor = Color.FromArgb(15, 15, 15)
        };

        var picLogo = new PictureBox
        {
            Size = new Size(180, 180),
            Location = new Point((Width - 180) / 2 - 8, 25),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent,
            Image = LogoHelper.BoyutluYukle(180, 180)
        };
        pnlLogo.Controls.Add(picLogo);

        // BEYAZ İÇERİK PANELİ
        var icerik = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(35, 25, 35, 15)
        };

        int y = 0;

        // Program adı
        var lblProgramAd = new Label
        {
            Text = "Apartman Aidat Takip Sistemi",
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            ForeColor = Color.FromArgb(33, 87, 165),
            AutoSize = true,
            Location = new Point(0, y)
        };
        icerik.Controls.Add(lblProgramAd);

        y += 32;
        var lblVersiyon = new Label
        {
            Text = "Sürüm 1.0",
            Font = new Font("Segoe UI", 10f),
            ForeColor = Color.FromArgb(108, 117, 125),
            AutoSize = true,
            Location = new Point(0, y)
        };
        icerik.Controls.Add(lblVersiyon);

        y += 35;
        // Ayraç
        icerik.Controls.Add(new Panel
        {
            Location = new Point(0, y),
            Size = new Size(490, 1),
            BackColor = Color.FromArgb(225, 230, 237)
        });

        y += 15;
        // Geliştirici bölümü
        icerik.Controls.Add(new Label
        {
            Text = "👤  GELİŞTİRİCİ",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(108, 117, 125),
            AutoSize = true,
            Location = new Point(0, y)
        });

        y += 25;
        icerik.Controls.Add(new Label
        {
            Text = "Bülent YAVUZ",
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = Color.FromArgb(33, 37, 41),
            AutoSize = true,
            Location = new Point(0, y)
        });

        y += 28;
        icerik.Controls.Add(new Label
        {
            Text = "Financial Software Engineer",
            Font = new Font("Segoe UI", 10.5f, FontStyle.Italic),
            ForeColor = Color.FromArgb(108, 117, 125),
            AutoSize = true,
            Location = new Point(0, y)
        });

        y += 32;
        // Ayraç
        icerik.Controls.Add(new Panel
        {
            Location = new Point(0, y),
            Size = new Size(490, 1),
            BackColor = Color.FromArgb(225, 230, 237)
        });

        y += 15;
        // Lisans bölümü
        var pnlLisans = new Panel
        {
            Location = new Point(0, y),
            Size = new Size(490, 95),
            BackColor = Color.FromArgb(212, 237, 218),
            Padding = new Padding(15, 12, 15, 12)
        };

        pnlLisans.Controls.Add(new Label
        {
            Text = "✓  ÜCRETSİZ KULLANIM",
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = Color.FromArgb(40, 167, 69),
            AutoSize = true,
            Location = new Point(0, 0)
        });

        pnlLisans.Controls.Add(new Label
        {
            Text = "Bu program tamamen ücretsizdir. Süre sınırı yoktur.\n" +
                   "Hiçbir kısıtlama olmadan istediğiniz kadar kullanabilirsiniz.",
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Color.FromArgb(33, 37, 41),
            AutoSize = true,
            Location = new Point(0, 28)
        });
        icerik.Controls.Add(pnlLisans);

        // ALT: Kapat butonu
        var pnlBtn = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.White };
        var btnKapat = new Button
        {
            Text = "Kapat",
            Width = 130, Height = 38,
            DialogResult = DialogResult.OK,
            BackColor = Color.FromArgb(33, 87, 165),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnKapat.FlatAppearance.BorderSize = 0;
        pnlBtn.Resize += (_, _) => btnKapat.Location = new Point((pnlBtn.Width - 130) / 2, 10);
        btnKapat.Location = new Point((Width - 130) / 2 - 8, 10);
        pnlBtn.Controls.Add(btnKapat);

        Controls.Add(icerik);
        Controls.Add(pnlBtn);
        Controls.Add(pnlLogo);
        AcceptButton = btnKapat;
        CancelButton = btnKapat;
    }
}
