using ApartmanAidat.Data;
using ApartmanAidat.Models;

namespace ApartmanAidat.Helpers;

/// <summary>
/// Finansal hesaplama mantığı:
/// - Aidat dağıtımı (eşit/m²/arsa payı)
/// - FIFO ödeme dağıtımı
/// - Gecikme faizi hesaplaması
/// </summary>
public static class FinansMotor
{
    /// <summary>
    /// Toplam masrafı dairelere dağıtır. Dağıtım yöntemine göre her dairenin payını hesaplar.
    /// </summary>
    /// <returns>DaireId → Pay tutarı map'i</returns>
    public static Dictionary<int, decimal> DagitimHesapla(decimal toplamMasraf, bool sadeceMalik = false)
    {
        var sonuc = new Dictionary<int, decimal>();
        var daireler = DaireRepo.Hepsi();
        if (daireler.Count == 0) return sonuc;

        // SadeceMalik flag'ı olan daireler (örn. dükkanlar) için ayrı filtreleme yapılır
        // Burada "sadeceMalik" parametresi → demirbaş/ekstra borçlar için, kiracıya yansıtılmasın

        string yontem = AyarRepo.DagitimYontemi;

        switch (yontem)
        {
            case "BrutM2":
                {
                    int toplamM2 = daireler.Sum(d => d.M2);
                    if (toplamM2 == 0) goto EsitDagit;
                    foreach (var d in daireler)
                    {
                        decimal oran = (decimal)d.M2 / toplamM2;
                        sonuc[d.Id] = Math.Round(toplamMasraf * oran, 2);
                    }
                    break;
                }
            case "NetM2":
                {
                    int toplamNetM2 = daireler.Sum(d => d.NetM2);
                    if (toplamNetM2 == 0) goto EsitDagit;
                    foreach (var d in daireler)
                    {
                        decimal oran = (decimal)d.NetM2 / toplamNetM2;
                        sonuc[d.Id] = Math.Round(toplamMasraf * oran, 2);
                    }
                    break;
                }
            case "ArsaPayi":
                {
                    decimal toplamPay = daireler.Sum(d => d.ArsaPayi);
                    if (toplamPay == 0) goto EsitDagit;
                    foreach (var d in daireler)
                    {
                        decimal oran = d.ArsaPayi / toplamPay;
                        sonuc[d.Id] = Math.Round(toplamMasraf * oran, 2);
                    }
                    break;
                }
            default:
                EsitDagit:
                {
                    // Eşit dağıtım - tanımlı toplam üzerinden
                    int bolen = Math.Max(daireler.Count, AyarRepo.AidatBolmeSayisi);
                    decimal payTutari = Math.Round(toplamMasraf / bolen, 2);
                    foreach (var d in daireler)
                        sonuc[d.Id] = payTutari;
                    break;
                }
        }

        return sonuc;
    }

    /// <summary>
    /// Bir dairenin tüm açık borçlarına (en eskiden yeniye) FIFO mantığıyla ödeme dağıtır.
    /// Önce faizler, sonra ana paralar (her dönem için).
    /// </summary>
    /// <returns>Hangi aidatlara ne kadar dağıtıldığının listesi</returns>
    public static List<(int AidatId, decimal AnaParaOdenen, decimal FaizOdenen)> FIFODagit(
        int daireId, decimal odenenTutar, DateTime odemeTarihi)
    {
        var sonuc = new List<(int, decimal, decimal)>();

        // Açık aidatları en eskiden yeniye sırala
        var acikAidatlar = AidatRepo.DaireyeGore(daireId)
            .Where(a => !a.TamOdendi || a.Kalan > 0 || (a.BirikenFaiz - a.OdenenFaiz) > 0)
            .OrderBy(a => a.Yil).ThenBy(a => a.Ay)
            .ToList();

        decimal kalanOdeme = odenenTutar;

        foreach (var aidat in acikAidatlar)
        {
            if (kalanOdeme <= 0) break;

            // ÖNCE FAİZ
            decimal kalanFaiz = aidat.BirikenFaiz - aidat.OdenenFaiz;
            decimal faizeOdenen = 0;
            if (kalanFaiz > 0)
            {
                faizeOdenen = Math.Min(kalanFaiz, kalanOdeme);
                kalanOdeme -= faizeOdenen;
            }

            // SONRA ANA PARA
            decimal kalanAnaPara = aidat.Tutar - aidat.OdenenTutar;
            decimal anaParayaOdenen = 0;
            if (kalanAnaPara > 0 && kalanOdeme > 0)
            {
                anaParayaOdenen = Math.Min(kalanAnaPara, kalanOdeme);
                kalanOdeme -= anaParayaOdenen;
            }

            if (faizeOdenen > 0 || anaParayaOdenen > 0)
            {
                sonuc.Add((aidat.Id, anaParayaOdenen, faizeOdenen));
            }
        }

        return sonuc;
    }

    /// <summary>
    /// Geciken aidatlar için faiz tutarını hesaplar (henüz kaydetmez).
    /// Formül: AnaPara × AylıkOran × (GecikenGün / 30)
    /// </summary>
    public static decimal FaizHesapla(decimal anaPara, int gecikenGun, decimal aylikOranYuzde)
    {
        if (gecikenGun <= 0 || anaPara <= 0) return 0;
        decimal aylikOran = aylikOranYuzde / 100m;
        decimal aylikFaiz = anaPara * aylikOran;
        decimal gunlukFaiz = aylikFaiz / 30m;
        return Math.Round(gunlukFaiz * gecikenGun, 2);
    }

    /// <summary>
    /// Tüm geciken aidatlara faiz tahakkuk eder. Önceden tahakkuk edilen faiz varsa farkı ekler.
    /// </summary>
    public static int TumGeciktirenleriFaizlendir(DateTime bugun)
    {
        decimal aylikOran = AyarRepo.GecikmeFaizOrani;
        if (aylikOran <= 0) return 0;

        int islemSayisi = 0;
        var tumAidatlar = AidatRepo.Borclular();

        foreach (var aidat in tumAidatlar)
        {
            int gecikenGun = (bugun.Date - aidat.SonOdemeTarihi.Date).Days;
            if (gecikenGun <= 0) continue;

            decimal kalanAnaPara = aidat.Tutar - aidat.OdenenTutar;
            if (kalanAnaPara <= 0) continue;

            decimal hesaplanacakFaiz = FaizHesapla(kalanAnaPara, gecikenGun, aylikOran);
            decimal mevcutFaiz = aidat.BirikenFaiz;

            if (hesaplanacakFaiz > mevcutFaiz)
            {
                // Faiz farkı kaydet
                AidatRepo.FaizGuncelle(aidat.Id, hesaplanacakFaiz);
                islemSayisi++;
            }
        }
        return islemSayisi;
    }
}
