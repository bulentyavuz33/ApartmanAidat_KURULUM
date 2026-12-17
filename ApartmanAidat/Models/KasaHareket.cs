namespace ApartmanAidat.Models;

public class KasaHareket
{
    public int Id { get; set; }
    public DateTime Tarih { get; set; }
    public string Tip { get; set; } = "Gelir";  // "Gelir" veya "Gider"
    public string Kategori { get; set; } = "Diğer";
    public decimal Tutar { get; set; }
    public string Aciklama { get; set; } = "";

    public static readonly string[] GelirKategorileri = new[]
    {
        "Devir (Önceki Dönem)", "Banka Faizi", "Ek Gelir", "Bağış",
        "Geri Ödeme", "Kira Geliri", "Diğer"
    };

    public static readonly string[] GiderKategorileri = new[]
    {
        "Banka Masrafı", "Vergi", "İade", "Bağış", "Diğer"
    };
}
