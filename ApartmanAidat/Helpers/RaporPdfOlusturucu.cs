using ApartmanAidat.Data;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ApartmanAidat.Helpers;

/// <summary>
/// DataGridView'daki herhangi bir raporu PDF'e çeviren yardımcı sınıf.
/// </summary>
public static class RaporPdfOlusturucu
{
    static RaporPdfOlusturucu()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public static void GridPdf(string dosyaYolu, string raporBasligi, string altBaslik, DataGridView grid, string ozet, bool yatay = false)
    {
        var apartmanAdi = AyarRepo.ApartmanAdi;
        if (string.IsNullOrWhiteSpace(apartmanAdi)) apartmanAdi = "Apartman Yönetimi";

        var sutunlar = new List<string>();
        var sutunGenislikleri = new List<float>();
        var sutunSagaHizali = new List<bool>();

        foreach (DataGridViewColumn c in grid.Columns)
        {
            if (!c.Visible) continue;
            sutunlar.Add(c.HeaderText);
            sutunGenislikleri.Add(c.FillWeight > 0 ? c.FillWeight : 1);
            sutunSagaHizali.Add(c.ValueType == typeof(decimal) || c.ValueType == typeof(int) || c.ValueType == typeof(double));
        }

        var satirlar = new List<string[]>();
        foreach (DataGridViewRow row in grid.Rows)
        {
            if (row.IsNewRow) continue;
            var hucreler = new List<string>();
            foreach (DataGridViewColumn c in grid.Columns)
            {
                if (!c.Visible) continue;
                var v = row.Cells[c.Index].Value;
                if (v is decimal dv) hucreler.Add(dv.ToString("N2"));
                else if (v is DateTime dtv) hucreler.Add(dtv.ToString("dd.MM.yyyy"));
                else hucreler.Add(v?.ToString() ?? "");
            }
            satirlar.Add(hucreler.ToArray());
        }

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(yatay ? PageSizes.A4.Landscape() : PageSizes.A4);
                page.Margin(1.2f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Arial"));

                page.Header().Column(col =>
                {
                    col.Item().Row(r =>
                    {
                        r.RelativeItem().Column(ic =>
                        {
                            ic.Item().Text(apartmanAdi).FontSize(14).Bold().FontColor(Colors.Blue.Darken3);
                            ic.Item().Text(raporBasligi).FontSize(11).SemiBold().FontColor(Colors.Grey.Darken2);
                            if (!string.IsNullOrWhiteSpace(altBaslik))
                                ic.Item().Text(altBaslik).FontSize(9).FontColor(Colors.Grey.Medium);
                        });
                        r.ConstantItem(150).AlignRight().Text($"Rapor Tarihi:\n{DateTime.Now:dd.MM.yyyy HH:mm}")
                            .FontSize(8).FontColor(Colors.Grey.Darken1);
                    });
                    col.Item().PaddingTop(5).LineHorizontal(1.2f).LineColor(Colors.Blue.Darken2);
                });

                page.Content().PaddingVertical(8).Column(col =>
                {
                    if (satirlar.Count == 0)
                    {
                        col.Item().PaddingTop(30).AlignCenter().Text("Kayıt bulunamadı.")
                            .FontSize(11).Italic().FontColor(Colors.Grey.Medium);
                        return;
                    }

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            foreach (var w in sutunGenislikleri) c.RelativeColumn(w);
                        });

                        table.Header(h =>
                        {
                            foreach (var sh in sutunlar)
                            {
                                h.Cell().Background(Colors.Blue.Darken2).Padding(5)
                                    .Text(sh).FontColor(Colors.White).SemiBold().FontSize(9);
                            }
                        });

                        for (int rIdx = 0; rIdx < satirlar.Count; rIdx++)
                        {
                            var satir = satirlar[rIdx];
                            var arkaRenk = rIdx % 2 == 0 ? Colors.White : Colors.Grey.Lighten4;
                            for (int cIdx = 0; cIdx < satir.Length; cIdx++)
                            {
                                var cell = table.Cell().Background(arkaRenk).Padding(4).BorderBottom(0.3f).BorderColor(Colors.Grey.Lighten2);
                                var sagaHizali = cIdx < sutunSagaHizali.Count && sutunSagaHizali[cIdx];
                                if (sagaHizali)
                                    cell.AlignRight().Text(satir[cIdx]).FontSize(9);
                                else
                                    cell.Text(satir[cIdx]).FontSize(9);
                            }
                        }
                    });

                    if (!string.IsNullOrWhiteSpace(ozet))
                    {
                        col.Item().PaddingTop(12).Background(Colors.Blue.Lighten5).Padding(8)
                            .Text(ozet).FontSize(10.5f).SemiBold().FontColor(Colors.Blue.Darken3);
                    }
                });

                page.Footer().Column(c =>
                {
                    c.Item().PaddingTop(5).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);
                    c.Item().PaddingTop(3).Row(r =>
                    {
                        r.RelativeItem().Text(t =>
                        {
                            t.Span("Program: ").FontSize(7).FontColor(Colors.Grey.Medium);
                            t.Span("Apartman Aidat Takip Sistemi").FontSize(7).FontColor(Colors.Grey.Darken1).SemiBold();
                            t.Span("  •  Geliştirici: ").FontSize(7).FontColor(Colors.Grey.Medium);
                            t.Span("Bülent YAVUZ").FontSize(7).FontColor(Colors.Grey.Darken1).SemiBold();
                        });
                        r.ConstantItem(60).AlignRight().Text(t =>
                        {
                            t.CurrentPageNumber().FontSize(8);
                            t.Span(" / ").FontSize(8);
                            t.TotalPages().FontSize(8);
                        });
                    });
                });
            });
        }).GeneratePdf(dosyaYolu);
    }
}
