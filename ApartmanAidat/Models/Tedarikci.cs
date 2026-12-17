namespace ApartmanAidat.Models;

public class Tedarikci
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string Kategori { get; set; } = "";  // Asansörcü, Boyacı, Temizlikçi vs.
    public string Yetkili { get; set; } = "";
    public string Telefon { get; set; } = "";
    public string Email { get; set; } = "";
    public string VergiNo { get; set; } = "";
    public string Adres { get; set; } = "";
    public string Notlar { get; set; } = "";
    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    public static readonly string[] Kategoriler = new[]
    {
        "Asansör Bakım", "Boyacı", "Temizlik Firması", "Su Tesisatçısı",
        "Elektrikçi", "Kapıcı/Personel", "Bahçıvan", "Güvenlik",
        "Sigorta", "Muhasebeci", "Doğalgaz Bakım", "Çatı/İzolasyon",
        "Tamir/Onarım", "Diğer"
    };
}
