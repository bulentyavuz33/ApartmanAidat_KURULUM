namespace ApartmanAidat.Models;

public class GecikmeFaizi
{
    public int Id { get; set; }
    public int AidatId { get; set; }
    public DateTime TahakkukTarihi { get; set; }
    public decimal AnaPara { get; set; }       // Hangi tutar üzerinden hesaplandı
    public int GecikenGun { get; set; }
    public decimal AylikOran { get; set; }     // %5 ise 0.05
    public decimal FaizTutari { get; set; }
    public decimal OdenenTutar { get; set; }   // Faizden ödenen
    public string Aciklama { get; set; } = "";

    public decimal Kalan => FaizTutari - OdenenTutar;
    public bool TamOdendi => OdenenTutar >= FaizTutari;
}
