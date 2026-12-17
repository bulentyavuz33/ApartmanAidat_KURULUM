using ApartmanAidat.Models;
using Microsoft.Data.Sqlite;

namespace ApartmanAidat.Data;

public static class AidatRepo
{
    public static List<Aidat> DonemeGore(int yil, int ay)
    {
        var liste = new List<Aidat>();
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT a.*, d.DaireNo, d.SahipAdSoyad, d.KiraciAdSoyad, d.Kirada
            FROM Aidatlar a
            INNER JOIN Daireler d ON a.DaireId = d.Id
            WHERE a.Yil = @yil AND a.Ay = @ay
            ORDER BY d.Kat, CAST(d.DaireNo AS INTEGER), d.DaireNo";
        cmd.Parameters.AddWithValue("@yil", yil);
        cmd.Parameters.AddWithValue("@ay", ay);
        using var r = cmd.ExecuteReader();
        while (r.Read()) liste.Add(Map(r));
        return liste;
    }

    public static List<Aidat> DaireyeGore(int daireId)
    {
        var liste = new List<Aidat>();
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT a.*, d.DaireNo, d.SahipAdSoyad, d.KiraciAdSoyad, d.Kirada
            FROM Aidatlar a
            INNER JOIN Daireler d ON a.DaireId = d.Id
            WHERE a.DaireId = @id
            ORDER BY a.Yil DESC, a.Ay DESC";
        cmd.Parameters.AddWithValue("@id", daireId);
        using var r = cmd.ExecuteReader();
        while (r.Read()) liste.Add(Map(r));
        return liste;
    }

    public static List<Aidat> Borclular()
    {
        var liste = new List<Aidat>();
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT a.*, d.DaireNo, d.SahipAdSoyad, d.KiraciAdSoyad, d.Kirada
            FROM Aidatlar a
            INNER JOIN Daireler d ON a.DaireId = d.Id
            WHERE a.OdenenTutar < a.Tutar
            ORDER BY a.Yil, a.Ay, d.DaireNo";
        using var r = cmd.ExecuteReader();
        while (r.Read()) liste.Add(Map(r));
        return liste;
    }

    public static Aidat? Getir(int id)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT a.*, d.DaireNo, d.SahipAdSoyad, d.KiraciAdSoyad, d.Kirada
            FROM Aidatlar a
            INNER JOIN Daireler d ON a.DaireId = d.Id
            WHERE a.Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        using var r = cmd.ExecuteReader();
        return r.Read() ? Map(r) : null;
    }

    /// <summary>
    /// Tüm dairelere belirli bir dönem için aidat tahakkuk eder.
    /// Aynı dönem için aynı tipte tekrar varsa atlanır.
    /// </summary>
    public static int TopluTahakkuk(int yil, int ay, decimal tutar, DateTime sonOdeme, string aciklama, string tip = "Aidat")
    {
        using var conn = Database.GetConnection();
        using var tx = conn.BeginTransaction();
        int eklenen = 0;

        var daireler = DaireRepo.Hepsi();
        foreach (var d in daireler)
        {
            // Aynı daire+yıl+ay+tip+açıklama kombinasyonu varsa atla
            using var cmdCheck = conn.CreateCommand();
            cmdCheck.Transaction = tx;
            cmdCheck.CommandText = @"SELECT COUNT(*) FROM Aidatlar
                                     WHERE DaireId=@d AND Yil=@y AND Ay=@a AND Tip=@t AND Aciklama=@ac";
            cmdCheck.Parameters.AddWithValue("@d", d.Id);
            cmdCheck.Parameters.AddWithValue("@y", yil);
            cmdCheck.Parameters.AddWithValue("@a", ay);
            cmdCheck.Parameters.AddWithValue("@t", tip);
            cmdCheck.Parameters.AddWithValue("@ac", aciklama);
            var varMi = Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0;
            if (varMi) continue;

            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = @"
                INSERT INTO Aidatlar (DaireId, Yil, Ay, Tutar, OdenenTutar, SonOdemeTarihi, Aciklama, Tip)
                VALUES (@dId, @yil, @ay, @tutar, 0, @son, @acik, @tip)";
            cmd.Parameters.AddWithValue("@dId", d.Id);
            cmd.Parameters.AddWithValue("@yil", yil);
            cmd.Parameters.AddWithValue("@ay", ay);
            cmd.Parameters.AddWithValue("@tutar", (double)tutar);
            cmd.Parameters.AddWithValue("@son", sonOdeme.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@acik", aciklama);
            cmd.Parameters.AddWithValue("@tip", tip);
            eklenen += cmd.ExecuteNonQuery();
        }
        tx.Commit();
        return eklenen;
    }

    /// <summary>
    /// Özel tahakkuk - her daireye ayrı tutar (doğalgaz, su gibi pay ölçer için).
    /// Aynı DaireId+Yıl+Ay+Tip+Açıklama varsa atlanır.
    /// </summary>
    public static int TopluOzelTahakkuk(int yil, int ay, DateTime sonOdeme, string aciklama, string tip, Dictionary<int, decimal> daireTutarlari)
    {
        using var conn = Database.GetConnection();
        using var tx = conn.BeginTransaction();
        int eklenen = 0;

        foreach (var kv in daireTutarlari)
        {
            if (kv.Value <= 0) continue;

            using var cmdCheck = conn.CreateCommand();
            cmdCheck.Transaction = tx;
            cmdCheck.CommandText = @"SELECT COUNT(*) FROM Aidatlar
                                     WHERE DaireId=@d AND Yil=@y AND Ay=@a AND Tip=@t AND Aciklama=@ac";
            cmdCheck.Parameters.AddWithValue("@d", kv.Key);
            cmdCheck.Parameters.AddWithValue("@y", yil);
            cmdCheck.Parameters.AddWithValue("@a", ay);
            cmdCheck.Parameters.AddWithValue("@t", tip);
            cmdCheck.Parameters.AddWithValue("@ac", aciklama);
            if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0) continue;

            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = @"
                INSERT INTO Aidatlar (DaireId, Yil, Ay, Tutar, OdenenTutar, SonOdemeTarihi, Aciklama, Tip)
                VALUES (@dId, @yil, @ay, @tutar, 0, @son, @acik, @tip)";
            cmd.Parameters.AddWithValue("@dId", kv.Key);
            cmd.Parameters.AddWithValue("@yil", yil);
            cmd.Parameters.AddWithValue("@ay", ay);
            cmd.Parameters.AddWithValue("@tutar", (double)kv.Value);
            cmd.Parameters.AddWithValue("@son", sonOdeme.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@acik", aciklama);
            cmd.Parameters.AddWithValue("@tip", tip);
            eklenen += cmd.ExecuteNonQuery();
        }
        tx.Commit();
        return eklenen;
    }

    public static void Sil(int id)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "PRAGMA foreign_keys = ON; DELETE FROM Aidatlar WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Bir aidatın biriken faiz tutarını günceller (faiz tahakkuku için).
    /// </summary>
    public static void FaizGuncelle(int aidatId, decimal yeniFaizTutari)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Aidatlar SET BirikenFaiz = @f WHERE Id = @id";
        cmd.Parameters.AddWithValue("@f", (double)yeniFaizTutari);
        cmd.Parameters.AddWithValue("@id", aidatId);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Bir aidata yapılan faiz ödemesini günceller.
    /// </summary>
    public static void FaizOdemeGuncelle(int aidatId, decimal yeniOdenenFaiz)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Aidatlar SET OdenenFaiz = @o WHERE Id = @id";
        cmd.Parameters.AddWithValue("@o", (double)yeniOdenenFaiz);
        cmd.Parameters.AddWithValue("@id", aidatId);
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Belirli bir daire için toplam borç (Tutar - OdenenTutar) toplamını döner.
    /// </summary>
    public static decimal DaireToplamBorcu(int daireId)
    {
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT COALESCE(SUM(Tutar - OdenenTutar), 0)
                            FROM Aidatlar WHERE DaireId = @id";
        cmd.Parameters.AddWithValue("@id", daireId);
        return (decimal)Convert.ToDouble(cmd.ExecuteScalar() ?? 0.0);
    }

    /// <summary>
    /// Daire fazla ödediyse (alacaklı), eksi değer döner.
    /// </summary>
    public static decimal DaireBakiye(int daireId)
    {
        // Pozitif: borçlu, negatif: alacaklı
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT COALESCE(SUM(Tutar - OdenenTutar), 0)
                            FROM Aidatlar WHERE DaireId = @id";
        cmd.Parameters.AddWithValue("@id", daireId);
        return (decimal)Convert.ToDouble(cmd.ExecuteScalar() ?? 0.0);
    }

    private static Aidat Map(SqliteDataReader r)
    {
        var kirada = r.GetInt32(r.GetOrdinal("Kirada")) == 1;
        var sahip = r.GetString(r.GetOrdinal("SahipAdSoyad"));
        var kiraci = r.GetString(r.GetOrdinal("KiraciAdSoyad"));
        return new Aidat
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            DaireId = r.GetInt32(r.GetOrdinal("DaireId")),
            Yil = r.GetInt32(r.GetOrdinal("Yil")),
            Ay = r.GetInt32(r.GetOrdinal("Ay")),
            Tutar = (decimal)r.GetDouble(r.GetOrdinal("Tutar")),
            OdenenTutar = (decimal)r.GetDouble(r.GetOrdinal("OdenenTutar")),
            SonOdemeTarihi = DateTime.Parse(r.GetString(r.GetOrdinal("SonOdemeTarihi"))),
            Aciklama = r.GetString(r.GetOrdinal("Aciklama")),
            Tip = r.GetString(r.GetOrdinal("Tip")),
            SadeceMalikeYansir = SafeBool(r, "SadeceMalikeYansir"),
            BirikenFaiz = SafeDecimal(r, "BirikenFaiz"),
            OdenenFaiz = SafeDecimal(r, "OdenenFaiz"),
            DaireNo = r.GetString(r.GetOrdinal("DaireNo")),
            AdSoyad = kirada && !string.IsNullOrWhiteSpace(kiraci) ? kiraci : sahip
        };
    }

    private static bool SafeBool(SqliteDataReader r, string col)
    {
        try { return r.GetInt32(r.GetOrdinal(col)) == 1; } catch { return false; }
    }
    private static decimal SafeDecimal(SqliteDataReader r, string col)
    {
        try { return (decimal)r.GetDouble(r.GetOrdinal(col)); } catch { return 0m; }
    }
}
