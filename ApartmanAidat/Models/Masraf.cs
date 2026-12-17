namespace ApartmanAidat.Models;

public class Masraf
{
    public int Id { get; set; }
    public DateTime Tarih { get; set; }
    public string Kategori { get; set; } = "";
    public decimal Tutar { get; set; }
    public string Aciklama { get; set; } = "";
    public string FaturaNo { get; set; } = "";
    public int? TedarikciId { get; set; }       // null olabilir - tedarikçi opsiyonel
    public string FaturaDosyaYolu { get; set; } = "";  // faturalar/ klasöründe
    public bool SadeceMalikeYansir { get; set; }  // Demirbaş/ekstra için

    // Eski alanlar (kullanılmıyor ama DB uyumu için tutuluyor)
    public bool DairelereDagit { get; set; }
    public int TahakkukYil { get; set; }
    public int TahakkukAy { get; set; }

    public static readonly string[] Kategoriler = new[]
    {
        "Elektrik", "Su", "Doğalgaz", "Temizlik", "Asansör Bakım",
        "Kapıcı Maaşı", "Bahçe", "Tamir/Onarım", "Sigorta", "Çöp", "Diğer"
    };
}
