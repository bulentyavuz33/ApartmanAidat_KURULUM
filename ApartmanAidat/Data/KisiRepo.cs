using ApartmanAidat.Models;
using Microsoft.Data.Sqlite;

namespace ApartmanAidat.Data;

public static class KisiRepo
{
    public static List<Kisi> Hepsi()
    {
        var liste = new List<Kisi>();
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Kisiler ORDER BY AdSoyad";
        using var r = cmd.ExecuteReader();
        while (r.Read()) liste.Add(Map(r));
        return liste;
    }

    public static Kisi? Getir(int id)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Kisiler WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        using var r = cmd.ExecuteReader();
        return r.Read() ? Map(r) : null;
    }

    public static int Ekle(Kisi k)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Kisiler (AdSoyad, Telefon, Telefon2, Email, TC, Adres, Notlar, KayitTarihi)
            VALUES (@ad, @t1, @t2, @e, @tc, @a, @n, @kt);
            SELECT last_insert_rowid();";
        Doldur(cmd, k);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public static void Guncelle(Kisi k)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE Kisiler SET
                AdSoyad = @ad, Telefon = @t1, Telefon2 = @t2, Email = @e,
                TC = @tc, Adres = @a, Notlar = @n
            WHERE Id = @id";
        Doldur(cmd, k);
        cmd.Parameters.AddWithValue("@id", k.Id);
        cmd.ExecuteNonQuery();
    }

    public static void Sil(int id)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "PRAGMA foreign_keys = ON; DELETE FROM Kisiler WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Bir kişiye ait tüm daireleri (sahip/kiracı olarak) döner.
    /// </summary>
    public static List<DaireSakin> KisiDaireleri(int kisiId)
    {
        return DaireSakinRepo.KisiyeAit(kisiId);
    }

    private static void Doldur(SqliteCommand cmd, Kisi k)
    {
        cmd.Parameters.AddWithValue("@ad", k.AdSoyad);
        cmd.Parameters.AddWithValue("@t1", k.Telefon);
        cmd.Parameters.AddWithValue("@t2", k.Telefon2);
        cmd.Parameters.AddWithValue("@e", k.Email);
        cmd.Parameters.AddWithValue("@tc", k.TC);
        cmd.Parameters.AddWithValue("@a", k.Adres);
        cmd.Parameters.AddWithValue("@n", k.Notlar);
        cmd.Parameters.AddWithValue("@kt", k.KayitTarihi.ToString("yyyy-MM-dd HH:mm:ss"));
    }

    private static Kisi Map(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("Id")),
        AdSoyad = r.GetString(r.GetOrdinal("AdSoyad")),
        Telefon = r.GetString(r.GetOrdinal("Telefon")),
        Telefon2 = r.GetString(r.GetOrdinal("Telefon2")),
        Email = r.GetString(r.GetOrdinal("Email")),
        TC = r.GetString(r.GetOrdinal("TC")),
        Adres = r.GetString(r.GetOrdinal("Adres")),
        Notlar = r.GetString(r.GetOrdinal("Notlar")),
        KayitTarihi = DateTime.TryParse(r.GetString(r.GetOrdinal("KayitTarihi")), out var d) ? d : DateTime.Now
    };
}
