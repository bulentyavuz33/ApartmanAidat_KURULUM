namespace ApartmanAidat.Helpers;

public static class Tema
{
    // Ana renkler
    public static readonly Color Primary = Color.FromArgb(33, 87, 165);
    public static readonly Color PrimaryDark = Color.FromArgb(24, 65, 124);
    public static readonly Color PrimaryLight = Color.FromArgb(217, 230, 247);
    public static readonly Color Arkaplan = Color.FromArgb(244, 247, 251);
    public static readonly Color KartArkaplan = Color.White;
    public static readonly Color KenarRenk = Color.FromArgb(225, 230, 237);

    // Durum renkleri
    public static readonly Color BorcluKirmizi = Color.FromArgb(220, 53, 69);
    public static readonly Color BorcluKirmiziAcik = Color.FromArgb(248, 215, 218);
    public static readonly Color AlacakliYesil = Color.FromArgb(40, 167, 69);
    public static readonly Color AlacakliYesilAcik = Color.FromArgb(212, 237, 218);
    public static readonly Color UyariSari = Color.FromArgb(255, 193, 7);
    public static readonly Color UyariSariAcik = Color.FromArgb(255, 243, 205);
    public static readonly Color BilgiMavi = Color.FromArgb(23, 162, 184);
    public static readonly Color GriYazi = Color.FromArgb(108, 117, 125);
    public static readonly Color KoyuYazi = Color.FromArgb(33, 37, 41);

    // Fontlar
    public static readonly Font BaslikFont = new("Segoe UI", 16f, FontStyle.Bold);
    public static readonly Font AltBaslikFont = new("Segoe UI", 11f, FontStyle.Bold);
    public static readonly Font NormalFont = new("Segoe UI", 10f);
    public static readonly Font EtiketFont = new("Segoe UI", 10f);
    public static readonly Font BuyukRakamFont = new("Segoe UI", 20f, FontStyle.Bold);
    public static readonly Font KucukFont = new("Segoe UI", 9f);

    // Boşluk standartları (ferah görünüm için)
    public const int IcPadding = 24;        // Panel iç padding'i
    public const int KontrolBosluk = 16;    // Kontroller arası dikey boşluk
    public const int KontrolYukseklik = 34; // Standart kontrol yüksekliği
    public const int ButonYukseklik = 38;
    public const int EtiketGenislik = 160;  // Sol etiket sütun genişliği

    // Yardımcı: Etiketle birlikte form satırı oluştur
    public static Label EtiketOlustur(string text, int x, int y)
    {
        return new Label
        {
            Text = text,
            Location = new Point(x, y + 6),
            AutoSize = true,
            Font = EtiketFont,
            ForeColor = KoyuYazi
        };
    }

    public static Button ButonOlustur(string text, Color bg, Color fg, int width)
    {
        var b = new Button
        {
            Text = text,
            Width = width,
            Height = ButonYukseklik,
            BackColor = bg,
            ForeColor = fg,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderSize = 0;
        return b;
    }
}
