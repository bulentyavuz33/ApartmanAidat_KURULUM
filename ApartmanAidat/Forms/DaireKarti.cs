using ApartmanAidat.Data;
using ApartmanAidat.Helpers;
using ApartmanAidat.Models;

namespace ApartmanAidat.Forms;

public class DaireKarti : Panel
{
    public event EventHandler? KartaTiklandi;
    public event EventHandler? OdemeAlIstendi;
    public Daire Daire { get; }
    public decimal Bakiye { get; }

    public DaireKarti(Daire daire, decimal bakiye)
    {
        Daire = daire;
        Bakiye = bakiye;

        Width = 300;          // Eskiden 260
        Height = 210;         // Eskiden 170 — ferah!
        Margin = new Padding(12);  // Eskiden 8
        BackColor = Tema.KartArkaplan;
        Cursor = Cursors.Hand;

        Color seritRenk;
        Color rozetArkaplan;
        string durumYazi;
        if (bakiye > 0.01m)
        {
            seritRenk = Tema.BorcluKirmizi;
            rozetArkaplan = Tema.BorcluKirmiziAcik;
            durumYazi = $"BORÇLU: {bakiye:N2} ₺";
        }
        else if (bakiye < -0.01m)
        {
            seritRenk = Tema.AlacakliYesil;
            rozetArkaplan = Tema.AlacakliYesilAcik;
            durumYazi = $"ALACAKLI: {Math.Abs(bakiye):N2} ₺";
        }
        else
        {
            seritRenk = Tema.AlacakliYesil;
            rozetArkaplan = Tema.AlacakliYesilAcik;
            durumYazi = "BORÇ YOK ✓";
        }

        // Sol renkli şerit (daha kalın)
        var serit = new Panel { Dock = DockStyle.Left, Width = 10, BackColor = seritRenk };
        Controls.Add(serit);

        // Avatar
        var avatarBoyut = 72;
        var avatarRenk = FotografHelper.IsmeGoreRenk(daire.GoruntulenenAdSoyad);
        var avatarPic = new PictureBox
        {
            Width = avatarBoyut,
            Height = avatarBoyut,
            Location = new Point(25, 22),
            SizeMode = PictureBoxSizeMode.StretchImage,
            BackColor = Tema.KartArkaplan,
            Image = FotografHelper.AvatarOlustur(daire.FotografYolu, daire.GoruntulenenAdSoyad, avatarBoyut, avatarRenk)
        };
        Controls.Add(avatarPic);

        // Daire numarası rozeti
        var daireNoLbl = new Label
        {
            Text = $"D-{daire.DaireNo}",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Tema.Primary,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(25 + avatarBoyut - 26, 22),
            Size = new Size(32, 20)
        };
        Controls.Add(daireNoLbl);
        daireNoLbl.BringToFront();

        // Ad soyad
        var adLbl = new Label
        {
            Text = daire.GoruntulenenAdSoyad,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = Tema.KoyuYazi,
            Location = new Point(112, 28),
            Size = new Size(170, 24),
            AutoEllipsis = true
        };
        Controls.Add(adLbl);

        // Sahip/Kiracı + Kat + Tip
        var tipMetni = "";
        if (!string.IsNullOrEmpty(daire.DaireTipi))
            tipMetni = $" • {daire.DaireTipi}";
        if (daire.M2 > 0)
            tipMetni += $" • {daire.M2}m²";

        var altLbl = new Label
        {
            Text = $"{daire.DurumEtiketi} • Kat {daire.Kat}{tipMetni}",
            Font = new Font("Segoe UI", 9f),
            ForeColor = Tema.GriYazi,
            Location = new Point(112, 55),
            Size = new Size(170, 18),
            AutoEllipsis = true
        };
        Controls.Add(altLbl);

        // Telefon
        var telLbl = new Label
        {
            Text = string.IsNullOrWhiteSpace(daire.Telefon) ? "📞 -" : $"📞 {daire.Telefon}",
            Font = new Font("Segoe UI", 9f),
            ForeColor = Tema.GriYazi,
            Location = new Point(112, 76),
            Size = new Size(170, 18),
            AutoEllipsis = true
        };
        Controls.Add(telLbl);

        // Durum rozeti
        var rozet = new Label
        {
            Text = durumYazi,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            ForeColor = seritRenk,
            BackColor = rozetArkaplan,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(22, 115),
            Size = new Size(260, 38)
        };
        Controls.Add(rozet);

        // Buton
        if (bakiye > 0.01m)
        {
            var btnOdeme = new Button
            {
                Text = "💵 Ödeme Al",
                Location = new Point(22, 162),
                Size = new Size(260, 34),
                BackColor = Tema.Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnOdeme.FlatAppearance.BorderSize = 0;
            btnOdeme.Click += (s, e) => OdemeAlIstendi?.Invoke(this, EventArgs.Empty);
            Controls.Add(btnOdeme);
        }
        else
        {
            var btnDetay = new Button
            {
                Text = "Detayları Gör",
                Location = new Point(22, 162),
                Size = new Size(260, 34),
                BackColor = Color.FromArgb(230, 236, 245),
                ForeColor = Tema.Primary,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDetay.FlatAppearance.BorderSize = 0;
            btnDetay.Click += (s, e) => KartaTiklandi?.Invoke(this, EventArgs.Empty);
            Controls.Add(btnDetay);
        }

        foreach (Control c in new Control[] { avatarPic, adLbl, altLbl, telLbl })
        {
            c.Cursor = Cursors.Hand;
            c.Click += (_, _) => KartaTiklandi?.Invoke(this, EventArgs.Empty);
        }
        Click += (_, _) => KartaTiklandi?.Invoke(this, EventArgs.Empty);

        Paint += DaireKarti_Paint;
    }

    private void DaireKarti_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var pen = new Pen(Tema.KenarRenk, 1);
        g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}
