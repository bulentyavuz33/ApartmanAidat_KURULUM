using ApartmanAidat.Models;
using Microsoft.Data.Sqlite;

namespace ApartmanAidat.Data;

public static class TedarikciRepo
{
    public static List<Tedarikci> Hepsi()
    {
        var liste = new List<Tedarikci>();
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Tedarikciler ORDER BY Ad";
        using var r = cmd.ExecuteReader();
        while (r.Read()) liste.Add(Map(r));
        return liste;
    }

    public static Tedarikci? Getir(int id)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Tedarikciler WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        using var r = cmd.ExecuteReader();
        return r.Read() ? Map(r) : null;
    }

    public static int Ekle(Tedarikci t)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Tedarikciler (Ad, Kategori, Yetkili, Telefon, Email, VergiNo, Adres, Notlar, KayitTarihi)
            VALUES (@a, @k, @y, @t, @e, @v, @ad, @n, @kt);
            SELECT last_insert_rowid();";
        Doldur(cmd, t);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public static void Guncelle(Tedarikci t)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE Tedarikciler SET
                Ad = @a, Kategori = @k, Yetkili = @y, Telefon = @t, Email = @e,
                VergiNo = @v, Adres = @ad, Notlar = @n
            WHERE Id = @id";
        Doldur(cmd, t);
        cmd.Parameters.AddWithValue("@id", t.Id);
        cmd.ExecuteNonQuery();
    }

    public static void Sil(int id)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Tedarikciler WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Bir tedarikçiye ödenen toplam tutarı döner.
    /// </summary>
    public static decimal ToplamHarcama(int tedarikciId)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COALESCE(SUM(Tutar),0) FROM Masraflar WHERE TedarikciId = @id";
        cmd.Parameters.AddWithValue("@id", tedarikciId);
        return (decimal)Convert.ToDouble(cmd.ExecuteScalar() ?? 0.0);
    }

    private static void Doldur(SqliteCommand cmd, Tedarikci t)
    {
        cmd.Parameters.AddWithValue("@a", t.Ad);
        cmd.Parameters.AddWithValue("@k", t.Kategori);
        cmd.Parameters.AddWithValue("@y", t.Yetkili);
        cmd.Parameters.AddWithValue("@t", t.Telefon);
        cmd.Parameters.AddWithValue("@e", t.Email);
        cmd.Parameters.AddWithValue("@v", t.VergiNo);
        cmd.Parameters.AddWithValue("@ad", t.Adres);
        cmd.Parameters.AddWithValue("@n", t.Notlar);
        cmd.Parameters.AddWithValue("@kt", t.KayitTarihi.ToString("yyyy-MM-dd HH:mm:ss"));
    }

    private static Tedarikci Map(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("Id")),
        Ad = r.GetString(r.GetOrdinal("Ad")),
        Kategori = r.GetString(r.GetOrdinal("Kategori")),
        Yetkili = r.GetString(r.GetOrdinal("Yetkili")),
        Telefon = r.GetString(r.GetOrdinal("Telefon")),
        Email = r.GetString(r.GetOrdinal("Email")),
        VergiNo = r.GetString(r.GetOrdinal("VergiNo")),
        Adres = r.GetString(r.GetOrdinal("Adres")),
        Notlar = r.GetString(r.GetOrdinal("Notlar")),
        KayitTarihi = DateTime.TryParse(r.GetString(r.GetOrdinal("KayitTarihi")), out var d) ? d : DateTime.Now
    };
}
