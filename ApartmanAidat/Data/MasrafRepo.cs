using ApartmanAidat.Models;
using Microsoft.Data.Sqlite;

namespace ApartmanAidat.Data;

public static class MasrafRepo
{
    public static List<Masraf> Hepsi(DateTime? baslangic = null, DateTime? bitis = null)
    {
        var liste = new List<Masraf>();
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        if (baslangic.HasValue && bitis.HasValue)
        {
            cmd.CommandText = @"SELECT * FROM Masraflar
                                WHERE Tarih BETWEEN @b AND @s
                                ORDER BY Tarih DESC";
            cmd.Parameters.AddWithValue("@b", baslangic.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@s", bitis.Value.ToString("yyyy-MM-dd"));
        }
        else
        {
            cmd.CommandText = "SELECT * FROM Masraflar ORDER BY Tarih DESC";
        }
        using var r = cmd.ExecuteReader();
        while (r.Read()) liste.Add(Map(r));
        return liste;
    }

    /// <summary>
    /// Belirli bir ayın masraflarını döner (tarih o ay/yıl içinde).
    /// </summary>
    public static List<Masraf> AyaGore(int yil, int ay)
    {
        var bas = new DateTime(yil, ay, 1);
        var bit = bas.AddMonths(1).AddDays(-1);
        return Hepsi(bas, bit);
    }

    /// <summary>
    /// Belirli ay/yıl için toplam masraf tutarını döner.
    /// </summary>
    public static decimal AyToplamMasraf(int yil, int ay)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT COALESCE(SUM(Tutar),0) FROM Masraflar
                            WHERE strftime('%Y', Tarih)=@y AND strftime('%m', Tarih)=@a";
        cmd.Parameters.AddWithValue("@y", yil.ToString());
        cmd.Parameters.AddWithValue("@a", ay.ToString("D2"));
        return (decimal)Convert.ToDouble(cmd.ExecuteScalar() ?? 0.0);
    }

    public static int Ekle(Masraf m)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Masraflar (Tarih, Kategori, Tutar, Aciklama, FaturaNo, DairelereDagit, TahakkukYil, TahakkukAy, TedarikciId, FaturaDosyaYolu, SadeceMalikeYansir)
            VALUES (@t, @k, @tu, @a, @f, @d, @ty, @ta, @ted, @fd, @sm);
            SELECT last_insert_rowid();";
        DoldurParametre(cmd, m);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public static void Guncelle(Masraf m)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE Masraflar
            SET Tarih = @t, Kategori = @k, Tutar = @tu, Aciklama = @a, FaturaNo = @f,
                DairelereDagit = @d, TahakkukYil = @ty, TahakkukAy = @ta,
                TedarikciId = @ted, FaturaDosyaYolu = @fd, SadeceMalikeYansir = @sm
            WHERE Id = @id";
        DoldurParametre(cmd, m);
        cmd.Parameters.AddWithValue("@id", m.Id);
        cmd.ExecuteNonQuery();
    }

    public static void Sil(int id)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Masraflar WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static void DoldurParametre(SqliteCommand cmd, Masraf m)
    {
        cmd.Parameters.AddWithValue("@t", m.Tarih.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@k", m.Kategori);
        cmd.Parameters.AddWithValue("@tu", (double)m.Tutar);
        cmd.Parameters.AddWithValue("@a", m.Aciklama);
        cmd.Parameters.AddWithValue("@f", m.FaturaNo);
        cmd.Parameters.AddWithValue("@d", m.DairelereDagit ? 1 : 0);
        cmd.Parameters.AddWithValue("@ty", m.TahakkukYil);
        cmd.Parameters.AddWithValue("@ta", m.TahakkukAy);
        cmd.Parameters.AddWithValue("@ted", m.TedarikciId.HasValue ? (object)m.TedarikciId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@fd", m.FaturaDosyaYolu);
        cmd.Parameters.AddWithValue("@sm", m.SadeceMalikeYansir ? 1 : 0);
    }

    private static Masraf Map(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("Id")),
        Tarih = DateTime.Parse(r.GetString(r.GetOrdinal("Tarih"))),
        Kategori = r.GetString(r.GetOrdinal("Kategori")),
        Tutar = (decimal)r.GetDouble(r.GetOrdinal("Tutar")),
        Aciklama = r.GetString(r.GetOrdinal("Aciklama")),
        FaturaNo = r.GetString(r.GetOrdinal("FaturaNo")),
        DairelereDagit = r.GetInt32(r.GetOrdinal("DairelereDagit")) == 1,
        TahakkukYil = r.GetInt32(r.GetOrdinal("TahakkukYil")),
        TahakkukAy = r.GetInt32(r.GetOrdinal("TahakkukAy")),
        TedarikciId = SafeNullableInt(r, "TedarikciId"),
        FaturaDosyaYolu = SafeString(r, "FaturaDosyaYolu"),
        SadeceMalikeYansir = SafeBool(r, "SadeceMalikeYansir")
    };

    private static string SafeString(SqliteDataReader r, string col)
    {
        try { return r.GetString(r.GetOrdinal(col)); } catch { return ""; }
    }
    private static bool SafeBool(SqliteDataReader r, string col)
    {
        try { return r.GetInt32(r.GetOrdinal(col)) == 1; } catch { return false; }
    }
    private static int? SafeNullableInt(SqliteDataReader r, string col)
    {
        try
        {
            var idx = r.GetOrdinal(col);
            return r.IsDBNull(idx) ? null : r.GetInt32(idx);
        }
        catch { return null; }
    }
}
