namespace ApartmanAidat.Models;

public class Kisi
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";
    public string Telefon { get; set; } = "";
    public string Telefon2 { get; set; } = "";
    public string Email { get; set; } = "";
    public string TC { get; set; } = "";
    public string Adres { get; set; } = "";
    public string Notlar { get; set; } = "";
    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    public override string ToString() => AdSoyad;
}
