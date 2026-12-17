using ApartmanAidat.Models;
using Microsoft.Data.Sqlite;

namespace ApartmanAidat.Data;

public static class OdemeRepo
{
    public static int Ekle(Odeme o)
    {
        using var conn = Database.GetConnection();
        using var tx = conn.BeginTransaction();

        using var cmdIns = conn.CreateCommand();
        cmdIns.Transaction = tx;
        cmdIns.CommandText = @"
            INSERT INTO Odemeler (AidatId, OdemeTarihi, Tutar, OdemeYontemi, Aciklama)
            VALUES (@aId, @tarih, @tutar, @yontem, @acik);
            SELECT last_insert_rowid();";
        cmdIns.Parameters.AddWithValue("@aId", o.AidatId);
        cmdIns.Parameters.AddWithValue("@tarih", o.OdemeTarihi.ToString("yyyy-MM-dd"));
        cmdIns.Parameters.AddWithValue("@tutar", (double)o.Tutar);
        cmdIns.Parameters.AddWithValue("@yontem", o.OdemeYontemi);
        cmdIns.Parameters.AddWithValue("@acik", o.Aciklama);
        var yeniId = Convert.ToInt32(cmdIns.ExecuteScalar());

        using var cmdUpd = conn.CreateCommand();
        cmdUpd.Transaction = tx;
        cmdUpd.CommandText = @"
            UPDATE Aidatlar
            SET OdenenTutar = (SELECT COALESCE(SUM(Tutar), 0) FROM Odemeler WHERE AidatId = @aId)
            WHERE Id = @aId";
        cmdUpd.Parameters.AddWithValue("@aId", o.AidatId);
        cmdUpd.ExecuteNonQuery();

        tx.Commit();
        return yeniId;
    }

    /// <summary>
    /// FIFO mantığıyla bir dairenin tüm açık borçlarına ödeme dağıtır.
    /// Her aidat için ayrı ödeme kaydı oluşturur, faiz varsa önce ona düşer.
    /// </summary>
    public static int FIFOOdemeAl(int daireId, decimal toplamTutar, DateTime odemeTarihi,
        string yontem, string aciklama)
    {
        int olusturulanOdeme = 0;
        var dagitim = Helpers.FinansMotor.FIFODagit(daireId, toplamTutar, odemeTarihi);

        foreach (var (aidatId, anaParaOdenen, faizOdenen) in dagitim)
        {
            // ANA PARA ödemesi varsa kaydet
            if (anaParaOdenen > 0)
            {
                Ekle(new Models.Odeme
                {
                    AidatId = aidatId,
                    OdemeTarihi = odemeTarihi,
                    Tutar = anaParaOdenen,
                    OdemeYontemi = yontem,
                    Aciklama = string.IsNullOrWhiteSpace(aciklama) ? "FIFO Ödeme (Ana Para)" : aciklama
                });
                olusturulanOdeme++;
            }

            // FAİZ ödemesi varsa kaydet (Aidatlar.OdenenFaiz güncellenir)
            if (faizOdenen > 0)
            {
                var aidat = AidatRepo.Getir(aidatId);
                if (aidat != null)
                {
                    AidatRepo.FaizOdemeGuncelle(aidatId, aidat.OdenenFaiz + faizOdenen);
                }
            }
        }
        return olusturulanOdeme;
    }

    public static void Sil(int odemeId)
    {
        using var conn = Database.GetConnection();
        using var tx = conn.BeginTransaction();

        using var cmdGet = conn.CreateCommand();
        cmdGet.Transaction = tx;
        cmdGet.CommandText = "SELECT AidatId FROM Odemeler WHERE Id = @id";
        cmdGet.Parameters.AddWithValue("@id", odemeId);
        var aidatId = Convert.ToInt32(cmdGet.ExecuteScalar());

        using var cmdDel = conn.CreateCommand();
        cmdDel.Transaction = tx;
        cmdDel.CommandText = "DELETE FROM Odemeler WHERE Id = @id";
        cmdDel.Parameters.AddWithValue("@id", odemeId);
        cmdDel.ExecuteNonQuery();

        using var cmdUpd = conn.CreateCommand();
        cmdUpd.Transaction = tx;
        cmdUpd.CommandText = @"
            UPDATE Aidatlar
            SET OdenenTutar = (SELECT COALESCE(SUM(Tutar), 0) FROM Odemeler WHERE AidatId = @aId)
            WHERE Id = @aId";
        cmdUpd.Parameters.AddWithValue("@aId", aidatId);
        cmdUpd.ExecuteNonQuery();

        tx.Commit();
    }

    public static List<Odeme> AidataGore(int aidatId)
    {
        var liste = new List<Odeme>();
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Odemeler WHERE AidatId = @id ORDER BY OdemeTarihi DESC";
        cmd.Parameters.AddWithValue("@id", aidatId);
        using var r = cmd.ExecuteReader();
        while (r.Read()) liste.Add(Map(r));
        return liste;
    }

    public static List<Odeme> Hepsi()
    {
        var liste = new List<Odeme>();
        using var conn = Database.GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Odemeler ORDER BY OdemeTarihi DESC";
        using var r = cmd.ExecuteReader();
        while (r.Read()) liste.Add(Map(r));
        return liste;
    }

    private static Odeme Map(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("Id")),
        AidatId = r.GetInt32(r.GetOrdinal("AidatId")),
        OdemeTarihi = DateTime.Parse(r.GetString(r.GetOrdinal("OdemeTarihi"))),
        Tutar = (decimal)r.GetDouble(r.GetOrdinal("Tutar")),
        OdemeYontemi = r.GetString(r.GetOrdinal("OdemeYontemi")),
        Aciklama = r.GetString(r.GetOrdinal("Aciklama"))
    };
}
