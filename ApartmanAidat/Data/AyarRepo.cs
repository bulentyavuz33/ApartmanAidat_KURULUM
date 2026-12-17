using Microsoft.Data.Sqlite;

namespace ApartmanAidat.Data;

public static class AyarRepo
{
    public static string Oku(string anahtar, string varsayilan = "")
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Deger FROM Ayarlar WHERE Anahtar = @a";
        cmd.Parameters.AddWithValue("@a", anahtar);
        var sonuc = cmd.ExecuteScalar();
        return sonuc?.ToString() ?? varsayilan;
    }

    public static void Yaz(string anahtar, string deger)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Ayarlar (Anahtar, Deger) VALUES (@a, @d)
            ON CONFLICT(Anahtar) DO UPDATE SET Deger = @d";
        cmd.Parameters.AddWithValue("@a", anahtar);
        cmd.Parameters.AddWithValue("@d", deger);
        cmd.ExecuteNonQuery();
    }

    public static string ApartmanAdi
    {
        get => Oku("ApartmanAdi", "Apartman Yönetimi");
        set => Yaz("ApartmanAdi", value);
    }

    public static decimal VarsayilanAidat
    {
        get => decimal.TryParse(Oku("VarsayilanAidat", "500"), out var v) ? v : 500;
        set => Yaz("VarsayilanAidat", value.ToString());
    }

    /// <summary>Binadaki toplam kat sayısı (dairelerin bulunduğu en üst kat).</summary>
    public static int ToplamKat
    {
        get => int.TryParse(Oku("ToplamKat", "0"), out var v) ? v : 0;
        set => Yaz("ToplamKat", value.ToString());
    }

    /// <summary>Her katta kaç daire/dükkan olduğu (kat numarası → sayı).</summary>
    public static int KatBasinaDaire
    {
        get => int.TryParse(Oku("KatBasinaDaire", "0"), out var v) ? v : 0;
        set => Yaz("KatBasinaDaire", value.ToString());
    }

    /// <summary>Zemin katında dükkan sayısı (ayrı olarak, varsa).</summary>
    public static int ZeminDukkanSayisi
    {
        get => int.TryParse(Oku("ZeminDukkanSayisi", "0"), out var v) ? v : 0;
        set => Yaz("ZeminDukkanSayisi", value.ToString());
    }

    /// <summary>
    /// Aidat hesaplarken kullanılacak toplam birim sayısı.
    /// Tanımlanmış toplam varsa onu, yoksa kayıtlı daire sayısını döner.
    /// </summary>
    public static int AidatBolmeSayisi
    {
        get
        {
            // Tanımlı yapı varsa onu kullan
            int tanimli = (ToplamKat * KatBasinaDaire) + ZeminDukkanSayisi;
            if (tanimli > 0) return tanimli;
            // Yoksa kayıtlı daire sayısı
            return DaireRepo.Sayisi();
        }
    }

    /// <summary>
    /// Aidat dağıtım yöntemi: "Esit", "BrutM2", "NetM2", "ArsaPayi"
    /// </summary>
    public static string DagitimYontemi
    {
        get => Oku("DagitimYontemi", "Esit");
        set => Yaz("DagitimYontemi", value);
    }

    /// <summary>
    /// Aylık gecikme faizi oranı (varsayılan %5)
    /// </summary>
    public static decimal GecikmeFaizOrani
    {
        get => decimal.TryParse(Oku("GecikmeFaizOrani", "5"), out var v) ? v : 5m;
        set => Yaz("GecikmeFaizOrani", value.ToString());
    }

    /// <summary>
    /// Aylık aidatın son ödeme günü (ayın 15'i gibi)
    /// </summary>
    public static int SonOdemeGunu
    {
        get => int.TryParse(Oku("SonOdemeGunu", "15"), out var v) ? v : 15;
        set => Yaz("SonOdemeGunu", value.ToString());
    }
}
