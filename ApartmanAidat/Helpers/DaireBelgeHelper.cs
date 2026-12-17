namespace ApartmanAidat.Helpers;

/// <summary>
/// Her daire için dosya arşivi: Fotograflar / Sozlesmeler / Belgeler.
/// Kullanıcının Belgeler/ApartmanAidat/DaireBelgeleri/Daire_X/ altında saklanır.
/// </summary>
public static class DaireBelgeHelper
{
    public const string KATEGORI_FOTOGRAF = "Fotograflar";
    public const string KATEGORI_SOZLESME = "Sozlesmeler";
    public const string KATEGORI_BELGE = "Belgeler";

    public static string AnaKlasor
    {
        get
        {
            var yol = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "ApartmanAidat");
            Directory.CreateDirectory(yol);
            return yol;
        }
    }

    public static string DaireKlasoru(int daireId)
    {
        var yol = Path.Combine(AnaKlasor, "DaireBelgeleri", $"Daire_{daireId}");
        Directory.CreateDirectory(yol);
        return yol;
    }

    public static string KategoriKlasoru(int daireId, string kategori)
    {
        var yol = Path.Combine(DaireKlasoru(daireId), kategori);
        Directory.CreateDirectory(yol);
        return yol;
    }

    public static List<FileInfo> DosyalariListele(int daireId, string kategori)
    {
        var klasor = KategoriKlasoru(daireId, kategori);
        var di = new DirectoryInfo(klasor);
        return di.GetFiles().OrderByDescending(f => f.LastWriteTime).ToList();
    }

    public static string DosyaEkle(int daireId, string kategori, string kaynakDosyaYolu)
    {
        if (!File.Exists(kaynakDosyaYolu))
            throw new FileNotFoundException("Kaynak dosya bulunamadı: " + kaynakDosyaYolu);

        var hedefKlasor = KategoriKlasoru(daireId, kategori);
        var dosyaAdi = Path.GetFileName(kaynakDosyaYolu);
        var uzanti = Path.GetExtension(dosyaAdi);
        var adSadece = Path.GetFileNameWithoutExtension(dosyaAdi);

        var hedefYol = Path.Combine(hedefKlasor, dosyaAdi);
        int i = 1;
        while (File.Exists(hedefYol))
        {
            hedefYol = Path.Combine(hedefKlasor, $"{adSadece} ({i}){uzanti}");
            i++;
        }
        File.Copy(kaynakDosyaYolu, hedefYol);
        return hedefYol;
    }

    public static void ExplorerdaGoster(string dosyaYolu)
    {
        if (!File.Exists(dosyaYolu)) return;
        try
        {
            System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{dosyaYolu}\"");
        }
        catch { }
    }

    public static void Ac(string dosyaYolu)
    {
        if (!File.Exists(dosyaYolu)) return;
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName = dosyaYolu,
            UseShellExecute = true
        });
    }

    public static string BoyutOku(long bayt)
    {
        if (bayt < 1024) return $"{bayt} B";
        if (bayt < 1024 * 1024) return $"{bayt / 1024.0:N1} KB";
        return $"{bayt / (1024.0 * 1024):N1} MB";
    }

    public static string IkonAl(string uzanti)
    {
        uzanti = uzanti.ToLower().TrimStart('.');
        return uzanti switch
        {
            "pdf" => "📕",
            "doc" or "docx" => "📘",
            "xls" or "xlsx" => "📗",
            "jpg" or "jpeg" or "png" or "gif" or "bmp" or "webp" => "🖼️",
            "txt" => "📄",
            "zip" or "rar" or "7z" => "📦",
            _ => "📎"
        };
    }
}
