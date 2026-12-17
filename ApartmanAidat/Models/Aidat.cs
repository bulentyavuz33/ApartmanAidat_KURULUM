namespace ApartmanAidat.Models;

public class Aidat
{
    public int Id { get; set; }
    public int DaireId { get; set; }
    public int Yil { get; set; }
    public int Ay { get; set; }
    public decimal Tutar { get; set; }
    public decimal OdenenTutar { get; set; }
    public DateTime SonOdemeTarihi { get; set; }
    public string Aciklama { get; set; } = "";
    public string Tip { get; set; } = "Aidat"; // Aidat, Demirbaş, Ekstra
    public bool SadeceMalikeYansir { get; set; } // Demirbaş/ekstra giderler için
    public decimal BirikenFaiz { get; set; }   // Bu aidata bağlı toplam gecikme faizi
    public decimal OdenenFaiz { get; set; }    // Bu aidata bağlı ödenmiş faiz

    public decimal Kalan => Tutar - OdenenTutar;
    public bool TamOdendi => OdenenTutar >= Tutar;
    public bool KismiOdendi => OdenenTutar > 0 && OdenenTutar < Tutar;
    public bool Gecikti => !TamOdendi && DateTime.Today > SonOdemeTarihi;

    public string Durum
    {
        get
        {
            if (TamOdendi) return "Ödendi";
            if (KismiOdendi) return "Kısmi";
            if (Gecikti) return "Gecikti";
            return "Bekliyor";
        }
    }

    public string AyAdi => Ay switch
    {
        1 => "Ocak", 2 => "Şubat", 3 => "Mart", 4 => "Nisan",
        5 => "Mayıs", 6 => "Haziran", 7 => "Temmuz", 8 => "Ağustos",
        9 => "Eylül", 10 => "Ekim", 11 => "Kasım", 12 => "Aralık",
        _ => "?"
    };

    public string Donem => $"{AyAdi} {Yil}";

    public string DaireNo { get; set; } = "";
    public string AdSoyad { get; set; } = "";
}
