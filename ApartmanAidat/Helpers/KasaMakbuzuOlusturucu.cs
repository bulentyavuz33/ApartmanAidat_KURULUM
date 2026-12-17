using ApartmanAidat.Data;
using ApartmanAidat.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ApartmanAidat.Helpers;

/// <summary>
/// Kasa hareketi için A5 makbuz üreticisi (gelir/gider makbuzu).
/// </summary>
public static class KasaMakbuzuOlusturucu
{
    static KasaMakbuzuOlusturucu()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public static void MakbuzOlustur(string dosyaYolu, KasaHareket hareket)
    {
        var apartmanAdi = AyarRepo.ApartmanAdi;
        if (string.IsNullOrWhiteSpace(apartmanAdi)) apartmanAdi = "Apartman Yönetimi";

        var isGelir = hareket.Tip == "Gelir";
        var baslikRenk = isGelir ? Colors.Green.Darken2 : Colors.Red.Darken2;
        var baslikMetin = isGelir ? "TAHSİLAT MAKBUZU" : "TEDİYE MAKBUZU";

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A5);
                page.Margin(1.5f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                page.Header().Column(c =>
                {
                    c.Item().AlignCenter().Text(apartmanAdi).FontSize(14).Bold().FontColor(Colors.Blue.Darken3);
                    c.Item().PaddingTop(3).AlignCenter().Text(baslikMetin)
                        .FontSize(13).Bold().FontColor(baslikRenk);
                    c.Item().PaddingTop(5).LineHorizontal(1.5f).LineColor(baslikRenk);
                });

                page.Content().PaddingVertical(15).Column(col =>
                {
                    col.Item().Row(r =>
                    {
                        r.RelativeItem().Text(t =>
                        {
                            t.Span("Makbuz No: ").Bold();
                            t.Span($"{hareket.Id:D6}").FontSize(11);
                        });
                        r.RelativeItem().AlignRight().Text(t =>
                        {
                            t.Span("Tarih: ").Bold();
                            t.Span(hareket.Tarih.ToString("dd.MM.yyyy")).FontSize(11);
                        });
                    });

                    col.Item().PaddingTop(15).Table(table =>
                    {
                        table.ColumnsDefinition(c => { c.RelativeColumn(2); c.RelativeColumn(3); });

                        void Satir(string k, string v, bool kalin = false)
                        {
                            table.Cell().Border(0.5f).BorderColor(Colors.Grey.Medium).Padding(6)
                                .Text(k).FontSize(10).SemiBold();
                            var cell = table.Cell().Border(0.5f).BorderColor(Colors.Grey.Medium).Padding(6);
                            if (kalin) cell.Text(v).FontSize(11).Bold();
                            else cell.Text(v).FontSize(10);
                        }

                        Satir("İşlem Tipi", hareket.Tip);
                        Satir("Kategori", hareket.Kategori);
                        if (!string.IsNullOrWhiteSpace(hareket.Aciklama))
                            Satir("Açıklama", hareket.Aciklama);
                        Satir("TUTAR", $"{hareket.Tutar:N2} ₺", kalin: true);
                    });

                    col.Item().PaddingTop(25).AlignCenter().Text(
                        isGelir
                            ? $"Yukarıda belirtilen tutarı {hareket.Tutar:N2} ₺ olarak teslim aldım."
                            : $"Yukarıda belirtilen tutarı {hareket.Tutar:N2} ₺ olarak ödedim.")
                        .FontSize(10).Italic();

                    col.Item().PaddingTop(40).Row(r =>
                    {
                        r.RelativeItem().Column(c1 =>
                        {
                            c1.Item().AlignCenter().Text("Teslim Eden").FontSize(9).SemiBold();
                            c1.Item().PaddingTop(25).LineHorizontal(0.5f).LineColor(Colors.Black);
                            c1.Item().AlignCenter().Text("Ad-Soyad / İmza").FontSize(8).Italic();
                        });
                        r.ConstantItem(20);
                        r.RelativeItem().Column(c2 =>
                        {
                            c2.Item().AlignCenter().Text("Teslim Alan").FontSize(9).SemiBold();
                            c2.Item().PaddingTop(25).LineHorizontal(0.5f).LineColor(Colors.Black);
                            c2.Item().AlignCenter().Text("Ad-Soyad / İmza").FontSize(8).Italic();
                        });
                    });
                });

                page.Footer().Column(c =>
                {
                    c.Item().LineHorizontal(0.3f).LineColor(Colors.Grey.Lighten2);
                    c.Item().PaddingTop(3).AlignCenter().Text(t =>
                    {
                        t.Span("Apartman Aidat Takip Sistemi").FontSize(7).FontColor(Colors.Grey.Darken1).SemiBold();
                        t.Span("  •  Bülent YAVUZ").FontSize(7).FontColor(Colors.Grey.Medium);
                    });
                });
            });
        }).GeneratePdf(dosyaYolu);
    }

    /// <summary>
    /// Makbuz üret ve varsayılan PDF viewer'da aç.
    /// </summary>
    public static void UretVeAc(KasaHareket hareket)
    {
        var klasor = Path.Combine(Path.GetTempPath(), "ApartmanAidat_Makbuzlar");
        Directory.CreateDirectory(klasor);
        var dosyaAdi = $"Kasa_Makbuz_{hareket.Id:D6}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
        var yol = Path.Combine(klasor, dosyaAdi);

        MakbuzOlustur(yol, hareket);

        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = yol,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Makbuz oluşturuldu ama açılamadı:\n{yol}\n\nHata: " + ex.Message,
                "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
