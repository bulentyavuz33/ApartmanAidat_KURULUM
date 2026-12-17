using Microsoft.Data.Sqlite;

namespace ApartmanAidat.Data;

public static class RaporRepo
{
    public record AylikOzet(int Yil, int Ay, decimal ToplamTahakkuk, decimal ToplamTahsilat, decimal ToplamMasraf)
    {
        public decimal Kalan => ToplamTahakkuk - ToplamTahsilat;
        public decimal NetGelir => ToplamTahsilat - ToplamMasraf;
        public string AyAdi => Ay switch
        {
            1 => "Ocak", 2 => "Şubat", 3 => "Mart", 4 => "Nisan",
            5 => "Mayıs", 6 => "Haziran", 7 => "Temmuz", 8 => "Ağustos",
            9 => "Eylül", 10 => "Ekim", 11 => "Kasım", 12 => "Aralık",
            _ => "?"
        };
        public string Donem => $"{AyAdi} {Yil}";
    }

    public static AylikOzet DonemOzeti(int yil, int ay)
    {
        using var conn = Database.GetConnection();
        decimal tahakkuk = 0, tahsilat = 0, masraf = 0;

        using (var c1 = conn.CreateCommand())
        {
            c1.CommandText = "SELECT COALESCE(SUM(Tutar),0), COALESCE(SUM(OdenenTutar),0) FROM Aidatlar WHERE Yil=@y AND Ay=@a";
            c1.Parameters.AddWithValue("@y", yil);
            c1.Parameters.AddWithValue("@a", ay);
            using var r = c1.ExecuteReader();
            if (r.Read())
            {
                tahakkuk = (decimal)r.GetDouble(0);
                tahsilat = (decimal)r.GetDouble(1);
            }
        }

        using (var c2 = conn.CreateCommand())
        {
            c2.CommandText = @"SELECT COALESCE(SUM(Tutar),0) FROM Masraflar
                               WHERE strftime('%Y', Tarih)=@y AND strftime('%m', Tarih)=@a";
            c2.Parameters.AddWithValue("@y", yil.ToString());
            c2.Parameters.AddWithValue("@a", ay.ToString("D2"));
            masraf = (decimal)Convert.ToDouble(c2.ExecuteScalar() ?? 0.0);
        }

        return new AylikOzet(yil, ay, tahakkuk, tahsilat, masraf);
    }
}
