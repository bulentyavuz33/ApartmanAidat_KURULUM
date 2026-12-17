using ApartmanAidat.Models;
using Microsoft.Data.Sqlite;

namespace ApartmanAidat.Data;

public static class KasaRepo
{
    // ============= MANUEL KASA HAREKETLERİ =============

    public static List<KasaHareket> Hepsi(DateTime? baslangic = null, DateTime? bitis = null)
    {
        var liste = new List<KasaHareket>();
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        if (baslangic.HasValue && bitis.HasValue)
        {
            cmd.CommandText = @"SELECT * FROM KasaHareketleri
                                WHERE Tarih BETWEEN @b AND @s
                                ORDER BY Tarih DESC, Id DESC";
            cmd.Parameters.AddWithValue("@b", baslangic.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@s", bitis.Value.ToString("yyyy-MM-dd"));
        }
        else
        {
            cmd.CommandText = "SELECT * FROM KasaHareketleri ORDER BY Tarih DESC, Id DESC";
        }
        using var r = cmd.ExecuteReader();
        while (r.Read()) liste.Add(Map(r));
        return liste;
    }

    public static int Ekle(KasaHareket h)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO KasaHareketleri (Tarih, Tip, Kategori, Tutar, Aciklama)
            VALUES (@t, @tip, @kat, @tu, @a);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("@t", h.Tarih.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@tip", h.Tip);
        cmd.Parameters.AddWithValue("@kat", h.Kategori);
        cmd.Parameters.AddWithValue("@tu", (double)h.Tutar);
        cmd.Parameters.AddWithValue("@a", h.Aciklama);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public static void Sil(int id)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM KasaHareketleri WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public static decimal ManuelGelirToplami(DateTime? baslangic = null, DateTime? bitis = null)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        if (baslangic.HasValue && bitis.HasValue)
        {
            cmd.CommandText = @"SELECT COALESCE(SUM(Tutar),0) FROM KasaHareketleri
                                WHERE Tip='Gelir' AND Tarih BETWEEN @b AND @s";
            cmd.Parameters.AddWithValue("@b", baslangic.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@s", bitis.Value.ToString("yyyy-MM-dd"));
        }
        else
        {
            cmd.CommandText = "SELECT COALESCE(SUM(Tutar),0) FROM KasaHareketleri WHERE Tip='Gelir'";
        }
        return (decimal)Convert.ToDouble(cmd.ExecuteScalar() ?? 0.0);
    }

    public static decimal ManuelGiderToplami(DateTime? baslangic = null, DateTime? bitis = null)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        if (baslangic.HasValue && bitis.HasValue)
        {
            cmd.CommandText = @"SELECT COALESCE(SUM(Tutar),0) FROM KasaHareketleri
                                WHERE Tip='Gider' AND Tarih BETWEEN @b AND @s";
            cmd.Parameters.AddWithValue("@b", baslangic.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@s", bitis.Value.ToString("yyyy-MM-dd"));
        }
        else
        {
            cmd.CommandText = "SELECT COALESCE(SUM(Tutar),0) FROM KasaHareketleri WHERE Tip='Gider'";
        }
        return (decimal)Convert.ToDouble(cmd.ExecuteScalar() ?? 0.0);
    }

    // ============= GENEL KASA HESAPLAMALARI =============

    /// <summary>
    /// Tüm zamanlardaki kasa bakiyesi.
    /// = Tüm ödemeler + Manuel gelirler - Tüm masraflar - Manuel giderler
    /// </summary>
    public static decimal AnlikBakiye()
    {
        using var conn = Database.GetConnection();

        decimal tahsilat = 0, masraf = 0, manuelGelir = 0, manuelGider = 0;

        using (var c = conn.CreateCommand())
        {
            c.CommandText = "SELECT COALESCE(SUM(Tutar),0) FROM Odemeler";
            tahsilat = (decimal)Convert.ToDouble(c.ExecuteScalar() ?? 0.0);
        }
        using (var c = conn.CreateCommand())
        {
            c.CommandText = "SELECT COALESCE(SUM(Tutar),0) FROM Masraflar";
            masraf = (decimal)Convert.ToDouble(c.ExecuteScalar() ?? 0.0);
        }
        using (var c = conn.CreateCommand())
        {
            c.CommandText = "SELECT COALESCE(SUM(Tutar),0) FROM KasaHareketleri WHERE Tip='Gelir'";
            manuelGelir = (decimal)Convert.ToDouble(c.ExecuteScalar() ?? 0.0);
        }
        using (var c = conn.CreateCommand())
        {
            c.CommandText = "SELECT COALESCE(SUM(Tutar),0) FROM KasaHareketleri WHERE Tip='Gider'";
            manuelGider = (decimal)Convert.ToDouble(c.ExecuteScalar() ?? 0.0);
        }

        return (tahsilat + manuelGelir) - (masraf + manuelGider);
    }

    /// <summary>
    /// Kasa özet bilgileri - tek bir struct.
    /// </summary>
    public record KasaOzet(
        decimal ToplamTahsilat,     // Sakinlerin ödediği aidatlar
        decimal ToplamMasraf,        // Apartmanın giderleri
        decimal ManuelGelir,         // Devir, banka faizi vs.
        decimal ManuelGider,         // Banka masrafı, ek gider vs.
        decimal ToplamTahakkuk,      // Tahakkuk edilen toplam aidat
        decimal ToplamBekleyenBorc   // Henüz tahsil edilmemiş aidat
    )
    {
        public decimal ToplamGelir => ToplamTahsilat + ManuelGelir;
        public decimal ToplamGider => ToplamMasraf + ManuelGider;
        public decimal Bakiye => ToplamGelir - ToplamGider;
    }

    public static KasaOzet OzetGetir(DateTime? baslangic = null, DateTime? bitis = null)
    {
        using var conn = Database.GetConnection();
        decimal tahsilat = 0, masraf = 0, manuelGelir = 0, manuelGider = 0;
        decimal tahakkuk = 0, kalan = 0;

        // Ödemeler (tahsilat)
        using (var c = conn.CreateCommand())
        {
            if (baslangic.HasValue && bitis.HasValue)
            {
                c.CommandText = "SELECT COALESCE(SUM(Tutar),0) FROM Odemeler WHERE OdemeTarihi BETWEEN @b AND @s";
                c.Parameters.AddWithValue("@b", baslangic.Value.ToString("yyyy-MM-dd"));
                c.Parameters.AddWithValue("@s", bitis.Value.ToString("yyyy-MM-dd"));
            }
            else
            {
                c.CommandText = "SELECT COALESCE(SUM(Tutar),0) FROM Odemeler";
            }
            tahsilat = (decimal)Convert.ToDouble(c.ExecuteScalar() ?? 0.0);
        }

        // Masraflar
        using (var c = conn.CreateCommand())
        {
            if (baslangic.HasValue && bitis.HasValue)
            {
                c.CommandText = "SELECT COALESCE(SUM(Tutar),0) FROM Masraflar WHERE Tarih BETWEEN @b AND @s";
                c.Parameters.AddWithValue("@b", baslangic.Value.ToString("yyyy-MM-dd"));
                c.Parameters.AddWithValue("@s", bitis.Value.ToString("yyyy-MM-dd"));
            }
            else
            {
                c.CommandText = "SELECT COALESCE(SUM(Tutar),0) FROM Masraflar";
            }
            masraf = (decimal)Convert.ToDouble(c.ExecuteScalar() ?? 0.0);
        }

        manuelGelir = ManuelGelirToplami(baslangic, bitis);
        manuelGider = ManuelGiderToplami(baslangic, bitis);

        // Tahakkuk ve bekleyen borç (her zaman tüm zamanlardan)
        using (var c = conn.CreateCommand())
        {
            c.CommandText = "SELECT COALESCE(SUM(Tutar),0), COALESCE(SUM(Tutar-OdenenTutar),0) FROM Aidatlar";
            using var r = c.ExecuteReader();
            if (r.Read())
            {
                tahakkuk = (decimal)r.GetDouble(0);
                kalan = (decimal)r.GetDouble(1);
            }
        }

        return new KasaOzet(tahsilat, masraf, manuelGelir, manuelGider, tahakkuk, kalan);
    }

    /// <summary>
    /// Tüm hareketleri (ödeme + masraf + manuel) birleşik bir listede döner.
    /// Kronolojik sıralı, hareket defteri görünümü için.
    /// </summary>
    public record KasaHareketSatir(
        DateTime Tarih,
        string Tip,         // "Gelir" / "Gider"
        string Kaynak,      // "Aidat Ödemesi" / "Masraf" / "Manuel"
        string Aciklama,
        decimal Tutar,
        decimal Bakiye      // O ana kadarki kümülatif bakiye
    );

    public static List<KasaHareketSatir> HareketDefteri(DateTime? baslangic = null, DateTime? bitis = null)
    {
        var sonuc = new List<KasaHareketSatir>();
        using var conn = Database.GetConnection();

        string tarihFiltre1 = "", tarihFiltre2 = "", tarihFiltre3 = "";
        if (baslangic.HasValue && bitis.HasValue)
        {
            tarihFiltre1 = " WHERE o.OdemeTarihi BETWEEN @b AND @s";
            tarihFiltre2 = " WHERE Tarih BETWEEN @b AND @s";
            tarihFiltre3 = " WHERE Tarih BETWEEN @b AND @s";
        }

        // Tüm hareketleri tek listede topla
        var hepsi = new List<(DateTime tarih, string tip, string kaynak, string aciklama, decimal tutar)>();

        // ÖDEMELER (gelir)
        using (var c = conn.CreateCommand())
        {
            c.CommandText = $@"
                SELECT o.OdemeTarihi, o.Tutar, o.Aciklama, d.DaireNo, d.SahipAdSoyad, d.KiraciAdSoyad, d.Kirada, a.Yil, a.Ay
                FROM Odemeler o
                INNER JOIN Aidatlar a ON o.AidatId = a.Id
                INNER JOIN Daireler d ON a.DaireId = d.Id
                {tarihFiltre1}
                ORDER BY o.OdemeTarihi";
            if (baslangic.HasValue && bitis.HasValue)
            {
                c.Parameters.AddWithValue("@b", baslangic.Value.ToString("yyyy-MM-dd"));
                c.Parameters.AddWithValue("@s", bitis.Value.ToString("yyyy-MM-dd"));
            }
            using var r = c.ExecuteReader();
            while (r.Read())
            {
                var tarih = DateTime.Parse(r.GetString(0));
                var tutar = (decimal)r.GetDouble(1);
                var dNo = r.GetString(3);
                var kirada = r.GetInt32(6) == 1;
                var sahip = r.GetString(4);
                var kiraci = r.GetString(5);
                var ad = kirada && !string.IsNullOrWhiteSpace(kiraci) ? kiraci : sahip;
                var yil = r.GetInt32(7);
                var ay = r.GetInt32(8);
                var aciklama = $"D{dNo} ({ad}) - {ay:D2}/{yil} aidat ödemesi";
                hepsi.Add((tarih, "Gelir", "Aidat Ödemesi", aciklama, tutar));
            }
        }

        // MASRAFLAR (gider)
        using (var c = conn.CreateCommand())
        {
            c.CommandText = $"SELECT Tarih, Kategori, Aciklama, Tutar FROM Masraflar{tarihFiltre2} ORDER BY Tarih";
            if (baslangic.HasValue && bitis.HasValue)
            {
                c.Parameters.AddWithValue("@b", baslangic.Value.ToString("yyyy-MM-dd"));
                c.Parameters.AddWithValue("@s", bitis.Value.ToString("yyyy-MM-dd"));
            }
            using var r = c.ExecuteReader();
            while (r.Read())
            {
                var tarih = DateTime.Parse(r.GetString(0));
                var kat = r.GetString(1);
                var aciklama = r.GetString(2);
                var tutar = (decimal)r.GetDouble(3);
                var aciklamaText = string.IsNullOrWhiteSpace(aciklama) ? kat : $"{kat} - {aciklama}";
                hepsi.Add((tarih, "Gider", "Masraf", aciklamaText, tutar));
            }
        }

        // MANUEL HAREKETLER
        using (var c = conn.CreateCommand())
        {
            c.CommandText = $"SELECT Tarih, Tip, Kategori, Tutar, Aciklama FROM KasaHareketleri{tarihFiltre3} ORDER BY Tarih";
            if (baslangic.HasValue && bitis.HasValue)
            {
                c.Parameters.AddWithValue("@b", baslangic.Value.ToString("yyyy-MM-dd"));
                c.Parameters.AddWithValue("@s", bitis.Value.ToString("yyyy-MM-dd"));
            }
            using var r = c.ExecuteReader();
            while (r.Read())
            {
                var tarih = DateTime.Parse(r.GetString(0));
                var tip = r.GetString(1);
                var kat = r.GetString(2);
                var tutar = (decimal)r.GetDouble(3);
                var aciklama = r.GetString(4);
                var aciklamaText = string.IsNullOrWhiteSpace(aciklama) ? kat : $"{kat} - {aciklama}";
                hepsi.Add((tarih, tip, "Manuel", aciklamaText, tutar));
            }
        }

        // Tarihe göre sırala (eskiden yeniye) ve kümülatif bakiye hesapla
        var sirali = hepsi.OrderBy(x => x.tarih).ToList();
        decimal bakiye = 0;
        foreach (var h in sirali)
        {
            if (h.tip == "Gelir") bakiye += h.tutar;
            else bakiye -= h.tutar;
            sonuc.Add(new KasaHareketSatir(h.tarih, h.tip, h.kaynak, h.aciklama, h.tutar, bakiye));
        }

        // Yeniden eskiye doğru göstermek için ters çevir
        sonuc.Reverse();
        return sonuc;
    }

    private static KasaHareket Map(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("Id")),
        Tarih = DateTime.Parse(r.GetString(r.GetOrdinal("Tarih"))),
        Tip = r.GetString(r.GetOrdinal("Tip")),
        Kategori = r.GetString(r.GetOrdinal("Kategori")),
        Tutar = (decimal)r.GetDouble(r.GetOrdinal("Tutar")),
        Aciklama = r.GetString(r.GetOrdinal("Aciklama"))
    };
}
