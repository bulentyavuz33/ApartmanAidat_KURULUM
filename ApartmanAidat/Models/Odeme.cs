namespace ApartmanAidat.Models;

public class Odeme
{
    public int Id { get; set; }
    public int AidatId { get; set; }
    public DateTime OdemeTarihi { get; set; }
    public decimal Tutar { get; set; }
    public string OdemeYontemi { get; set; } = "Nakit";
    public string Aciklama { get; set; } = "";

    public string DaireNo { get; set; } = "";
    public string AdSoyad { get; set; } = "";
    public string Donem { get; set; } = "";
}
