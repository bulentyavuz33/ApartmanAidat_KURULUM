namespace ApartmanAidat.Models;

public class Ayar
{
    public string ApartmanAdi { get; set; } = "Apartman Yönetimi";
    public int DaireSayisi { get; set; } = 0; // Toplam daire sayısı (masraf paylaştırma için)
    public decimal VarsayilanAidat { get; set; } = 500;
}
