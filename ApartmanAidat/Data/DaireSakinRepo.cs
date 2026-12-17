using ApartmanAidat.Models;
using Microsoft.Data.Sqlite;

namespace ApartmanAidat.Data;

public static class DaireSakinRepo
{
    public static List<DaireSakin> DaireyeAit(int daireId, bool sadeceAktif = false)
    {
        var liste = new List<DaireSakin>();
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $@"
            SELECT ds.*, k.AdSoyad, d.DaireNo
            FROM DaireSakinleri ds
            INNER JOIN Kisiler k ON ds.KisiId = k.Id
            INNER JOIN Daireler d ON ds.DaireId = d.Id
            WHERE ds.DaireId = @id {(sadeceAktif ? "AND ds.Aktif = 1" : "")}
            ORDER BY ds.Aktif DESC, ds.BaslangicTarihi DESC";
        cmd.Parameters.AddWithValue("@id", daireId);
        using var r = cmd.ExecuteReader();
        while (r.Read()) liste.Add(Map(r));
        return liste;
    }

    public static List<DaireSakin> KisiyeAit(int kisiId)
    {
        var liste = new List<DaireSakin>();
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT ds.*, k.AdSoyad, d.DaireNo
            FROM DaireSakinleri ds
            INNER JOIN Kisiler k ON ds.KisiId = k.Id
            INNER JOIN Daireler d ON ds.DaireId = d.Id
            WHERE ds.KisiId = @id
            ORDER BY ds.Aktif DESC, ds.BaslangicTarihi DESC";
        cmd.Parameters.AddWithValue("@id", kisiId);
        using var r = cmd.ExecuteReader();
        while (r.Read()) liste.Add(Map(r));
        return liste;
    }

    public static DaireSakin? AktifSahip(int daireId)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT ds.*, k.AdSoyad, d.DaireNo
            FROM DaireSakinleri ds
            INNER JOIN Kisiler k ON ds.KisiId = k.Id
            INNER JOIN Daireler d ON ds.DaireId = d.Id
            WHERE ds.DaireId = @id AND ds.Rol = 'Sahip' AND ds.Aktif = 1
            LIMIT 1";
        cmd.Parameters.AddWithValue("@id", daireId);
        using var r = cmd.ExecuteReader();
        return r.Read() ? Map(r) : null;
    }

    public static DaireSakin? AktifKiraci(int daireId)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT ds.*, k.AdSoyad, d.DaireNo
            FROM DaireSakinleri ds
            INNER JOIN Kisiler k ON ds.KisiId = k.Id
            INNER JOIN Daireler d ON ds.DaireId = d.Id
            WHERE ds.DaireId = @id AND ds.Rol = 'Kiracı' AND ds.Aktif = 1
            LIMIT 1";
        cmd.Parameters.AddWithValue("@id", daireId);
        using var r = cmd.ExecuteReader();
        return r.Read() ? Map(r) : null;
    }

    public static int Ekle(DaireSakin ds)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO DaireSakinleri (DaireId, KisiId, Rol, BaslangicTarihi, BitisTarihi, Aktif, Notlar)
            VALUES (@d, @k, @r, @bas, @bit, @ak, @n);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("@d", ds.DaireId);
        cmd.Parameters.AddWithValue("@k", ds.KisiId);
        cmd.Parameters.AddWithValue("@r", ds.Rol);
        cmd.Parameters.AddWithValue("@bas", ds.BaslangicTarihi.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@bit", ds.BitisTarihi.HasValue ? (object)ds.BitisTarihi.Value.ToString("yyyy-MM-dd") : DBNull.Value);
        cmd.Parameters.AddWithValue("@ak", ds.Aktif ? 1 : 0);
        cmd.Parameters.AddWithValue("@n", ds.Notlar);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public static void Pasiflestir(int id, DateTime bitisTarihi)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE DaireSakinleri SET
                Aktif = 0, BitisTarihi = @bit,
                Rol = CASE
                    WHEN Rol = 'Sahip' THEN 'Eski Sahip'
                    WHEN Rol = 'Kiracı' THEN 'Eski Kiracı'
                    ELSE Rol
                END
            WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@bit", bitisTarihi.ToString("yyyy-MM-dd"));
        cmd.ExecuteNonQuery();
    }

    public static void Sil(int id)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM DaireSakinleri WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static DaireSakin Map(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("Id")),
        DaireId = r.GetInt32(r.GetOrdinal("DaireId")),
        KisiId = r.GetInt32(r.GetOrdinal("KisiId")),
        Rol = r.GetString(r.GetOrdinal("Rol")),
        BaslangicTarihi = DateTime.Parse(r.GetString(r.GetOrdinal("BaslangicTarihi"))),
        BitisTarihi = r.IsDBNull(r.GetOrdinal("BitisTarihi")) ? null : DateTime.Parse(r.GetString(r.GetOrdinal("BitisTarihi"))),
        Aktif = r.GetInt32(r.GetOrdinal("Aktif")) == 1,
        Notlar = r.GetString(r.GetOrdinal("Notlar")),
        KisiAdSoyad = r.GetString(r.GetOrdinal("AdSoyad")),
        DaireNo = r.GetString(r.GetOrdinal("DaireNo"))
    };
}
