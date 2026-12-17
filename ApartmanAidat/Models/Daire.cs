namespace ApartmanAidat.Models;

public class Daire
{
    public int Id { get; set; }
    public string DaireNo { get; set; } = "";
    public int Kat { get; set; }
    public string SahipAdSoyad { get; set; } = "";
    public string Telefon { get; set; } = "";
    public bool Kirada { get; set; }
    public string KiraciAdSoyad { get; set; } = "";
    public string KiraciTelefon { get; set; } = "";
    public string Notlar { get; set; } = "";
    public string FotografYolu { get; set; } = "";
    public string DaireTipi { get; set; } = "";
    public int M2 { get; set; }                       // Brüt m² (eskiden M2 idi)
    public int NetM2 { get; set; }                    // Net m² (faydalı alan)
    public decimal ArsaPayi { get; set; }             // Arsa payı oranı (1/100, 1/120 gibi - decimal olarak)
    public bool SadeceMalik { get; set; }             // True ise sadece kat maliki, kiracı yansıtılmaz (örn dükkanlarda)

    // Eski kod uyumluluğu için
    public int BrutM2 => M2;

    public static readonly string[] DaireTipleri = new[]
    {
        "1+0 (Stüdyo)", "1+1", "2+1", "3+1", "4+1", "4+2", "5+1",
        "Dubleks", "Dükkan", "İşyeri", "Ofis", "Depo", "Garaj", "Diğer"
    };

    public string GoruntulenenAdSoyad =>
        Kirada && !string.IsNullOrWhiteSpace(KiraciAdSoyad)
            ? KiraciAdSoyad
            : SahipAdSoyad;

    public string GoruntulenenTelefon =>
        Kirada && !string.IsNullOrWhiteSpace(KiraciTelefon)
            ? KiraciTelefon
            : Telefon;

    public string DurumEtiketi => Kirada ? "Kiracı" : "Sahip";

    public override string ToString() => $"Daire {DaireNo} - {GoruntulenenAdSoyad}";
}
