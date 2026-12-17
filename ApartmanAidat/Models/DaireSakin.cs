namespace ApartmanAidat.Models;

public class DaireSakin
{
    public int Id { get; set; }
    public int DaireId { get; set; }
    public int KisiId { get; set; }
    public string Rol { get; set; } = "Sahip";  // "Sahip", "Kiracı", "Eski Sahip", "Eski Kiracı"
    public DateTime BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }  // null = hala devam ediyor
    public bool Aktif { get; set; } = true;
    public string Notlar { get; set; } = "";

    // Görüntüleme amaçlı
    public string KisiAdSoyad { get; set; } = "";
    public string DaireNo { get; set; } = "";

    public static readonly string[] Roller = new[] { "Sahip", "Kiracı", "Eski Sahip", "Eski Kiracı" };
}
