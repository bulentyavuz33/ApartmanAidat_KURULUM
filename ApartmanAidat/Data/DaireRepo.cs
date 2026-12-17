using ApartmanAidat.Models;
using Microsoft.Data.Sqlite;

namespace ApartmanAidat.Data;

public static class DaireRepo
{
    public static List<Daire> Hepsi()
    {
        var liste = new List<Daire>();
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Daireler ORDER BY Kat, CAST(DaireNo AS INTEGER), DaireNo";
        using var r = cmd.ExecuteReader();
        while (r.Read()) liste.Add(Map(r));
        return liste;
    }

    public static int Sayisi()
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Daireler";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public static Daire? Getir(int id)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Daireler WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        using var r = cmd.ExecuteReader();
        return r.Read() ? Map(r) : null;
    }

    public static int Ekle(Daire d)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Daireler (DaireNo, Kat, SahipAdSoyad, Telefon, Kirada, KiraciAdSoyad, KiraciTelefon, Notlar, FotografYolu, DaireTipi, M2, NetM2, ArsaPayi, SadeceMalik)
            VALUES (@no, @kat, @sahip, @tel, @kirada, @kAd, @kTel, @notlar, @foto, @tip, @m2, @nm2, @ap, @sm);
            SELECT last_insert_rowid();";
        DoldurParametre(cmd, d);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public static void Guncelle(Daire d)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE Daireler SET
                DaireNo = @no, Kat = @kat, SahipAdSoyad = @sahip, Telefon = @tel,
                Kirada = @kirada, KiraciAdSoyad = @kAd, KiraciTelefon = @kTel, Notlar = @notlar,
                FotografYolu = @foto, DaireTipi = @tip, M2 = @m2, NetM2 = @nm2, ArsaPayi = @ap, SadeceMalik = @sm
            WHERE Id = @id";
        DoldurParametre(cmd, d);
        cmd.Parameters.AddWithValue("@id", d.Id);
        cmd.ExecuteNonQuery();
    }

    public static void Sil(int id)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "PRAGMA foreign_keys = ON; DELETE FROM Daireler WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static void DoldurParametre(SqliteCommand cmd, Daire d)
    {
        cmd.Parameters.AddWithValue("@no", d.DaireNo);
        cmd.Parameters.AddWithValue("@kat", d.Kat);
        cmd.Parameters.AddWithValue("@sahip", d.SahipAdSoyad);
        cmd.Parameters.AddWithValue("@tel", d.Telefon);
        cmd.Parameters.AddWithValue("@kirada", d.Kirada ? 1 : 0);
        cmd.Parameters.AddWithValue("@kAd", d.KiraciAdSoyad);
        cmd.Parameters.AddWithValue("@kTel", d.KiraciTelefon);
        cmd.Parameters.AddWithValue("@notlar", d.Notlar);
        cmd.Parameters.AddWithValue("@foto", d.FotografYolu);
        cmd.Parameters.AddWithValue("@tip", d.DaireTipi);
        cmd.Parameters.AddWithValue("@m2", d.M2);
        cmd.Parameters.AddWithValue("@nm2", d.NetM2);
        cmd.Parameters.AddWithValue("@ap", (double)d.ArsaPayi);
        cmd.Parameters.AddWithValue("@sm", d.SadeceMalik ? 1 : 0);
    }

    private static Daire Map(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("Id")),
        DaireNo = r.GetString(r.GetOrdinal("DaireNo")),
        Kat = r.GetInt32(r.GetOrdinal("Kat")),
        SahipAdSoyad = r.GetString(r.GetOrdinal("SahipAdSoyad")),
        Telefon = r.GetString(r.GetOrdinal("Telefon")),
        Kirada = r.GetInt32(r.GetOrdinal("Kirada")) == 1,
        KiraciAdSoyad = r.GetString(r.GetOrdinal("KiraciAdSoyad")),
        KiraciTelefon = r.GetString(r.GetOrdinal("KiraciTelefon")),
        Notlar = r.GetString(r.GetOrdinal("Notlar")),
        FotografYolu = r.GetString(r.GetOrdinal("FotografYolu")),
        DaireTipi = SafeString(r, "DaireTipi"),
        M2 = SafeInt(r, "M2"),
        NetM2 = SafeInt(r, "NetM2"),
        ArsaPayi = SafeDecimal(r, "ArsaPayi"),
        SadeceMalik = SafeInt(r, "SadeceMalik") == 1
    };

    private static string SafeString(SqliteDataReader r, string col)
    {
        try { return r.GetString(r.GetOrdinal(col)); } catch { return ""; }
    }
    private static int SafeInt(SqliteDataReader r, string col)
    {
        try { return r.GetInt32(r.GetOrdinal(col)); } catch { return 0; }
    }
    private static decimal SafeDecimal(SqliteDataReader r, string col)
    {
        try { return (decimal)r.GetDouble(r.GetOrdinal(col)); } catch { return 0m; }
    }
}
