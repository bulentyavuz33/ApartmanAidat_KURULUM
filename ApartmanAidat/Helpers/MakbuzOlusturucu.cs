using ApartmanAidat.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ApartmanAidat.Helpers;

public static class MakbuzOlusturucu
{
    static MakbuzOlusturucu()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public static void MakbuzOlustur(string dosyaYolu, Daire daire, Aidat aidat, Odeme odeme, string apartmanAdi = "Apartman Yönetimi")
    {
        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A5);
                page.Margin(1.5f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                page.Header().Column(col =>
                {
                    col.Item().AlignCenter().Text(apartmanAdi).FontSize(18).Bold();
                    col.Item().AlignCenter().Text("TAHSİLAT MAKBUZU")
                        .FontSize(14).SemiBold().FontColor(Colors.Grey.Darken2);
                    col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                });

                page.Content().PaddingVertical(15).Column(col =>
                {
                    col.Spacing(8);
                    col.Item().Row(r =>
                    {
                        r.RelativeItem().Text(t =>
                        {
                            t.Span("Makbuz No: ").SemiBold();
                            t.Span($"#{odeme.Id:D5}");
                        });
                        r.RelativeItem().AlignRight().Text(t =>
                        {
                            t.Span("Tarih: ").SemiBold();
                            t.Span(odeme.OdemeTarihi.ToString("dd.MM.yyyy"));
                        });
                    });

                    col.Item().PaddingTop(10).Background(Colors.Grey.Lighten4).Padding(10).Column(ic =>
                    {
                        ic.Spacing(5);
                        ic.Item().Row(r => { r.RelativeItem().Text("Daire No:").SemiBold(); r.RelativeItem(2).Text(daire.DaireNo); });
                        ic.Item().Row(r => { r.RelativeItem().Text("Ad Soyad:").SemiBold(); r.RelativeItem(2).Text(daire.GoruntulenenAdSoyad); });
                        ic.Item().Row(r => { r.RelativeItem().Text("Dönem:").SemiBold(); r.RelativeItem(2).Text(aidat.Donem); });
                        ic.Item().Row(r => { r.RelativeItem().Text("Açıklama:").SemiBold(); r.RelativeItem(2).Text(aidat.Aciklama); });
                        ic.Item().Row(r => { r.RelativeItem().Text("Ödeme Yöntemi:").SemiBold(); r.RelativeItem(2).Text(odeme.OdemeYontemi); });
                    });

                    col.Item().PaddingTop(15).Table(table =>
                    {
                        table.ColumnsDefinition(c => { c.RelativeColumn(3); c.RelativeColumn(2); });
                        table.Header(h =>
                        {
                            h.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Açıklama").FontColor(Colors.White).SemiBold();
                            h.Cell().Background(Colors.Grey.Darken1).Padding(5).AlignRight().Text("Tutar").FontColor(Colors.White).SemiBold();
                        });
                        table.Cell().BorderBottom(0.5f).Padding(5).Text($"{aidat.Donem} {aidat.Tip}");
                        table.Cell().BorderBottom(0.5f).Padding(5).AlignRight().Text($"{odeme.Tutar:N2} ₺");

                        table.Cell().Padding(5).Text("Toplam Tutar:").FontSize(9).FontColor(Colors.Grey.Darken1);
                        table.Cell().Padding(5).AlignRight().Text($"{aidat.Tutar:N2} ₺").FontSize(9).FontColor(Colors.Grey.Darken1);

                        table.Cell().Padding(5).Text("Bu Ödeme Sonrası Kalan:").FontSize(9).FontColor(Colors.Grey.Darken1);
                        table.Cell().Padding(5).AlignRight().Text($"{Math.Max(0, aidat.Kalan):N2} ₺").FontSize(9).FontColor(Colors.Grey.Darken1);
                    });

                    col.Item().PaddingTop(10).Background(Colors.Green.Lighten4).Padding(8).Row(r =>
                    {
                        r.RelativeItem().Text("ALINAN TUTAR:").SemiBold().FontSize(13);
                        r.RelativeItem().AlignRight().Text($"{odeme.Tutar:N2} ₺").Bold().FontSize(14);
                    });

                    if (!string.IsNullOrWhiteSpace(odeme.Aciklama))
                    {
                        col.Item().PaddingTop(10).Text(t => { t.Span("Not: ").SemiBold(); t.Span(odeme.Aciklama); });
                    }
                });

                page.Footer().Column(col =>
                {
                    col.Item().PaddingTop(20).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten1);
                    col.Item().PaddingTop(5).Row(r =>
                    {
                        r.RelativeItem().AlignCenter().Column(ic => { ic.Item().PaddingTop(25).Text("_______________").FontSize(9); ic.Item().Text("Yönetici İmza").FontSize(9); });
                        r.RelativeItem().AlignCenter().Column(ic => { ic.Item().PaddingTop(25).Text("_______________").FontSize(9); ic.Item().Text("Daire Sahibi/Kiracı İmza").FontSize(9); });
                    });
                    col.Item().PaddingTop(8).AlignCenter().Text($"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm}").FontSize(8).FontColor(Colors.Grey.Medium);
                    col.Item().PaddingTop(3).AlignCenter().Text(t =>
                    {
                        t.Span("Program: ").FontSize(7).FontColor(Colors.Grey.Medium);
                        t.Span("Apartman Aidat Takip Sistemi").FontSize(7).FontColor(Colors.Grey.Darken1).SemiBold();
                        t.Span("  •  Geliştirici: ").FontSize(7).FontColor(Colors.Grey.Medium);
                        t.Span("Bülent YAVUZ").FontSize(7).FontColor(Colors.Grey.Darken1).SemiBold();
                    });
                });
            });
        }).GeneratePdf(dosyaYolu);
    }
}
