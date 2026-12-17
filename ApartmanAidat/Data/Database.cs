using Microsoft.Data.Sqlite;

namespace ApartmanAidat.Data;

public static class Database
{
    /// <summary>
    /// Tüm verilerin saklandığı ana klasör.
    /// Belgeler\ApartmanAidat (Windows'ta MyDocuments özel klasörü).
    /// Bu sayede EXE silinse bile veriler kalır.
    /// </summary>
    public static string VeriKlasoru { get; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ApartmanAidat");

    public static string DbPath { get; } =
        Path.Combine(VeriKlasoru, "apartman.db");

    public static string FotograflarKlasoru { get; } =
        Path.Combine(VeriKlasoru, "fotograflar");

    public static string FaturalarKlasoru { get; } =
        Path.Combine(VeriKlasoru, "faturalar");

    public static string ConnectionString => $"Data Source={DbPath}";

    public static SqliteConnection GetConnection()
    {
        var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        return conn;
    }

    public static void Initialize()
    {
        // Ana veri klasörünü oluştur
        Directory.CreateDirectory(VeriKlasoru);
        Directory.CreateDirectory(FotograflarKlasoru);
        Directory.CreateDirectory(FaturalarKlasoru);

        // Eski sürümden veri varsa (EXE'nin yanında) yeni klasöre taşı
        TasinmaKontrol();

        using var conn = GetConnection();
        using var cmd = conn.CreateCommand();

        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Daireler (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                DaireNo         TEXT NOT NULL UNIQUE,
                Kat             INTEGER NOT NULL DEFAULT 0,
                SahipAdSoyad    TEXT NOT NULL DEFAULT '',
                Telefon         TEXT NOT NULL DEFAULT '',
                Kirada          INTEGER NOT NULL DEFAULT 0,
                KiraciAdSoyad   TEXT NOT NULL DEFAULT '',
                KiraciTelefon   TEXT NOT NULL DEFAULT '',
                Notlar          TEXT NOT NULL DEFAULT '',
                FotografYolu    TEXT NOT NULL DEFAULT '',
                DaireTipi       TEXT NOT NULL DEFAULT '',
                M2              INTEGER NOT NULL DEFAULT 0
            );

            CREATE TABLE IF NOT EXISTS Aidatlar (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                DaireId         INTEGER NOT NULL,
                Yil             INTEGER NOT NULL,
                Ay              INTEGER NOT NULL,
                Tutar           REAL NOT NULL,
                OdenenTutar     REAL NOT NULL DEFAULT 0,
                SonOdemeTarihi  TEXT NOT NULL,
                Aciklama        TEXT NOT NULL DEFAULT '',
                Tip             TEXT NOT NULL DEFAULT 'Aidat',
                FOREIGN KEY (DaireId) REFERENCES Daireler(Id) ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS Odemeler (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                AidatId         INTEGER NOT NULL,
                OdemeTarihi     TEXT NOT NULL,
                Tutar           REAL NOT NULL,
                OdemeYontemi    TEXT NOT NULL DEFAULT 'Nakit',
                Aciklama        TEXT NOT NULL DEFAULT '',
                FOREIGN KEY (AidatId) REFERENCES Aidatlar(Id) ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS Masraflar (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                Tarih           TEXT NOT NULL,
                Kategori        TEXT NOT NULL,
                Tutar           REAL NOT NULL,
                Aciklama        TEXT NOT NULL DEFAULT '',
                FaturaNo        TEXT NOT NULL DEFAULT '',
                DairelereDagit  INTEGER NOT NULL DEFAULT 0,
                TahakkukYil     INTEGER NOT NULL DEFAULT 0,
                TahakkukAy      INTEGER NOT NULL DEFAULT 0
            );

            CREATE TABLE IF NOT EXISTS Kisiler (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                AdSoyad         TEXT NOT NULL,
                Telefon         TEXT NOT NULL DEFAULT '',
                Telefon2        TEXT NOT NULL DEFAULT '',
                Email           TEXT NOT NULL DEFAULT '',
                TC              TEXT NOT NULL DEFAULT '',
                Adres           TEXT NOT NULL DEFAULT '',
                Notlar          TEXT NOT NULL DEFAULT '',
                KayitTarihi     TEXT NOT NULL DEFAULT (datetime('now'))
            );

            CREATE TABLE IF NOT EXISTS DaireSakinleri (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                DaireId         INTEGER NOT NULL,
                KisiId          INTEGER NOT NULL,
                Rol             TEXT NOT NULL DEFAULT 'Sahip',
                BaslangicTarihi TEXT NOT NULL,
                BitisTarihi     TEXT,
                Aktif           INTEGER NOT NULL DEFAULT 1,
                Notlar          TEXT NOT NULL DEFAULT '',
                FOREIGN KEY (DaireId) REFERENCES Daireler(Id) ON DELETE CASCADE,
                FOREIGN KEY (KisiId) REFERENCES Kisiler(Id) ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS Tedarikciler (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                Ad              TEXT NOT NULL,
                Kategori        TEXT NOT NULL DEFAULT '',
                Yetkili         TEXT NOT NULL DEFAULT '',
                Telefon         TEXT NOT NULL DEFAULT '',
                Email           TEXT NOT NULL DEFAULT '',
                VergiNo         TEXT NOT NULL DEFAULT '',
                Adres           TEXT NOT NULL DEFAULT '',
                Notlar          TEXT NOT NULL DEFAULT '',
                KayitTarihi     TEXT NOT NULL DEFAULT (datetime('now'))
            );

            CREATE TABLE IF NOT EXISTS GecikmeFaizleri (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                AidatId         INTEGER NOT NULL,
                TahakkukTarihi  TEXT NOT NULL,
                AnaPara         REAL NOT NULL,
                GecikenGun      INTEGER NOT NULL,
                AylikOran       REAL NOT NULL,
                FaizTutari      REAL NOT NULL,
                OdenenTutar     REAL NOT NULL DEFAULT 0,
                Aciklama        TEXT NOT NULL DEFAULT '',
                FOREIGN KEY (AidatId) REFERENCES Aidatlar(Id) ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS Ayarlar (
                Anahtar         TEXT PRIMARY KEY,
                Deger           TEXT NOT NULL DEFAULT ''
            );

            CREATE TABLE IF NOT EXISTS KasaHareketleri (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                Tarih           TEXT NOT NULL,
                Tip             TEXT NOT NULL DEFAULT 'Gelir',
                Kategori        TEXT NOT NULL DEFAULT 'Diğer',
                Tutar           REAL NOT NULL,
                Aciklama        TEXT NOT NULL DEFAULT ''
            );

            CREATE INDEX IF NOT EXISTS idx_aidat_donem ON Aidatlar(Yil, Ay);
            CREATE INDEX IF NOT EXISTS idx_aidat_daire ON Aidatlar(DaireId);
            CREATE INDEX IF NOT EXISTS idx_odeme_aidat ON Odemeler(AidatId);
            CREATE INDEX IF NOT EXISTS idx_masraf_tarih ON Masraflar(Tarih);
            CREATE INDEX IF NOT EXISTS idx_kasa_tarih ON KasaHareketleri(Tarih);
        ";
        cmd.ExecuteNonQuery();

        // Migration: Eski veritabanlarına yeni kolonları ekle (varsa hata vermez)
        MigrasyonEkle(conn, "Daireler", "DaireTipi", "TEXT NOT NULL DEFAULT ''");
        MigrasyonEkle(conn, "Daireler", "M2", "INTEGER NOT NULL DEFAULT 0");
        MigrasyonEkle(conn, "Daireler", "NetM2", "INTEGER NOT NULL DEFAULT 0");
        MigrasyonEkle(conn, "Daireler", "ArsaPayi", "REAL NOT NULL DEFAULT 0");
        MigrasyonEkle(conn, "Daireler", "SadeceMalik", "INTEGER NOT NULL DEFAULT 0");
        MigrasyonEkle(conn, "Aidatlar", "SadeceMalikeYansir", "INTEGER NOT NULL DEFAULT 0");
        MigrasyonEkle(conn, "Aidatlar", "BirikenFaiz", "REAL NOT NULL DEFAULT 0");
        MigrasyonEkle(conn, "Aidatlar", "OdenenFaiz", "REAL NOT NULL DEFAULT 0");
        MigrasyonEkle(conn, "Masraflar", "TedarikciId", "INTEGER");
        MigrasyonEkle(conn, "Masraflar", "FaturaDosyaYolu", "TEXT NOT NULL DEFAULT ''");
        MigrasyonEkle(conn, "Masraflar", "SadeceMalikeYansir", "INTEGER NOT NULL DEFAULT 0");

        // İlk çalıştırmada varsayılan ayarları ekle
        cmd.CommandText = "SELECT COUNT(*) FROM Ayarlar";
        if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
        {
            cmd.CommandText = @"
                INSERT INTO Ayarlar (Anahtar, Deger) VALUES
                    ('ApartmanAdi', 'Apartman Yönetimi'),
                    ('VarsayilanAidat', '500');";
            cmd.ExecuteNonQuery();
        }
    }

    /// <summary>
    /// Mevcut bir tabloya kolon yoksa ekler (eski DB'ler için).
    /// </summary>
    private static void MigrasyonEkle(SqliteConnection conn, string tablo, string kolonAdi, string tip)
    {
        try
        {
            using var cmdCheck = conn.CreateCommand();
            cmdCheck.CommandText = $"SELECT COUNT(*) FROM pragma_table_info('{tablo}') WHERE name=@kol";
            cmdCheck.Parameters.AddWithValue("@kol", kolonAdi);
            var varMi = Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0;
            if (varMi) return;

            using var cmdAdd = conn.CreateCommand();
            cmdAdd.CommandText = $"ALTER TABLE {tablo} ADD COLUMN {kolonAdi} {tip}";
            cmdAdd.ExecuteNonQuery();
        }
        catch
        {
            // Sessizce geç - kolon zaten var demektir
        }
    }

    /// <summary>
    /// Eski sürümde veriler EXE klasöründe tutuluyordu.
    /// Yeni sürüm: Belgeler\ApartmanAidat. Eski varsa yenisine taşı.
    /// </summary>
    private static void TasinmaKontrol()
    {
        try
        {
            var eskiKlasor = AppDomain.CurrentDomain.BaseDirectory;
            var eskiDb = Path.Combine(eskiKlasor, "apartman.db");

            // Eski DB var ve yeni yerde yoksa, taşı
            if (File.Exists(eskiDb) && !File.Exists(DbPath))
            {
                File.Copy(eskiDb, DbPath, false);

                // Fotoğraflar
                var eskiFotograflar = Path.Combine(eskiKlasor, "fotograflar");
                if (Directory.Exists(eskiFotograflar))
                {
                    foreach (var dosya in Directory.GetFiles(eskiFotograflar))
                    {
                        var hedef = Path.Combine(FotograflarKlasoru, Path.GetFileName(dosya));
                        if (!File.Exists(hedef)) File.Copy(dosya, hedef);
                    }
                }

                // Faturalar
                var eskiFaturalar = Path.Combine(eskiKlasor, "faturalar");
                if (Directory.Exists(eskiFaturalar))
                {
                    foreach (var dosya in Directory.GetFiles(eskiFaturalar))
                    {
                        var hedef = Path.Combine(FaturalarKlasoru, Path.GetFileName(dosya));
                        if (!File.Exists(hedef)) File.Copy(dosya, hedef);
                    }
                }
            }
        }
        catch
        {
            // Taşıma başarısız olsa bile programı durdurma
        }
    }
}
