using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ApartmanAidat.Helpers;

/// <summary>
/// Standart konut kira sözleşmesi şablonu. Daire bilgileri otomatik doldurulur.
/// </summary>
public static class KiraSozlesmesiUretici
{
    static KiraSozlesmesiUretici()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public class SozlesmeBilgi
    {
        public string ApartmanAdi { get; set; } = "";
        public string ApartmanAdresi { get; set; } = "";
        public string DaireNo { get; set; } = "";
        public int Kat { get; set; }
        public string DaireTipi { get; set; } = "";
        public int M2 { get; set; }
        public string KiralayanAdSoyad { get; set; } = "";
        public string KiralayanTC { get; set; } = "";
        public string KiralayanTelefon { get; set; } = "";
        public string KiralayanAdres { get; set; } = "";
        public string KiraciAdSoyad { get; set; } = "";
        public string KiraciTC { get; set; } = "";
        public string KiraciTelefon { get; set; } = "";
        public DateTime BaslangicTarihi { get; set; } = DateTime.Today;
        public int SureAy { get; set; } = 12;
        public decimal AylikKira { get; set; }
        public string OdemeGunu { get; set; } = "5";
        public decimal Depozito { get; set; }
    }

    public static void SozlesmeOlustur(string dosyaYolu, SozlesmeBilgi b)
    {
        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                page.Header().Column(c =>
                {
                    c.Item().AlignCenter().Text("KİRA SÖZLEŞMESİ")
                        .FontSize(16).Bold().FontColor(Colors.Black);
                    c.Item().PaddingTop(3).AlignCenter().Text("(Konut - Adi Kira)")
                        .FontSize(10).Italic().FontColor(Colors.Grey.Darken2);
                    c.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Black);
                });

                page.Content().PaddingVertical(10).Column(col =>
                {
                    col.Item().Text("1. KİRAYA VEREN (Ev Sahibi)").FontSize(11).Bold();
                    col.Item().PaddingTop(4).Text(t => { t.Span("Ad Soyad: ").Bold(); t.Span(b.KiralayanAdSoyad).FontSize(10); });
                    if (!string.IsNullOrWhiteSpace(b.KiralayanTC))
                        col.Item().Text(t => { t.Span("T.C. Kimlik No: ").Bold(); t.Span(b.KiralayanTC).FontSize(10); });
                    if (!string.IsNullOrWhiteSpace(b.KiralayanTelefon))
                        col.Item().Text(t => { t.Span("Telefon: ").Bold(); t.Span(b.KiralayanTelefon).FontSize(10); });
                    if (!string.IsNullOrWhiteSpace(b.KiralayanAdres))
                        col.Item().Text(t => { t.Span("Adres: ").Bold(); t.Span(b.KiralayanAdres).FontSize(10); });

                    col.Item().PaddingTop(12).Text("2. KİRACI").FontSize(11).Bold();
                    col.Item().PaddingTop(4).Text(t => { t.Span("Ad Soyad: ").Bold(); t.Span(b.KiraciAdSoyad).FontSize(10); });
                    if (!string.IsNullOrWhiteSpace(b.KiraciTC))
                        col.Item().Text(t => { t.Span("T.C. Kimlik No: ").Bold(); t.Span(b.KiraciTC).FontSize(10); });
                    if (!string.IsNullOrWhiteSpace(b.KiraciTelefon))
                        col.Item().Text(t => { t.Span("Telefon: ").Bold(); t.Span(b.KiraciTelefon).FontSize(10); });

                    col.Item().PaddingTop(12).Text("3. KİRALANAN TAŞINMAZ").FontSize(11).Bold();
                    col.Item().PaddingTop(4).Text(t =>
                    {
                        t.Span("Adres: ").Bold();
                        t.Span($"{b.ApartmanAdi}, Daire No: {b.DaireNo}, {(b.Kat == 0 ? "Zemin Kat" : b.Kat + ". Kat")}").FontSize(10);
                    });
                    if (!string.IsNullOrWhiteSpace(b.ApartmanAdresi))
                        col.Item().Text(t => { t.Span("Bina Adresi: ").Bold(); t.Span(b.ApartmanAdresi).FontSize(10); });
                    if (!string.IsNullOrWhiteSpace(b.DaireTipi))
                        col.Item().Text(t =>
                        {
                            t.Span("Daire Tipi: ").Bold();
                            t.Span(b.DaireTipi).FontSize(10);
                            if (b.M2 > 0) t.Span($"  •  Alan: {b.M2} m²").FontSize(10);
                        });

                    col.Item().PaddingTop(12).Text("4. KİRA ŞARTLARI").FontSize(11).Bold();
                    col.Item().PaddingTop(6).Table(table =>
                    {
                        table.ColumnsDefinition(c => { c.RelativeColumn(2); c.RelativeColumn(3); });

                        void Satir(string k, string v)
                        {
                            table.Cell().Border(0.5f).BorderColor(Colors.Grey.Medium).Padding(5)
                                .Text(k).FontSize(9.5f).SemiBold();
                            table.Cell().Border(0.5f).BorderColor(Colors.Grey.Medium).Padding(5)
                                .Text(v).FontSize(9.5f);
                        }

                        var bitis = b.BaslangicTarihi.AddMonths(b.SureAy);
                        Satir("Başlangıç Tarihi", b.BaslangicTarihi.ToString("dd.MM.yyyy"));
                        Satir("Bitiş Tarihi", bitis.ToString("dd.MM.yyyy"));
                        Satir("Süre", $"{b.SureAy} ay");
                        Satir("Aylık Kira Bedeli", $"{b.AylikKira:N2} ₺");
                        Satir("Ödeme Günü", $"Her ayın {b.OdemeGunu}. günü");
                        Satir("Depozito", b.Depozito > 0 ? $"{b.Depozito:N2} ₺" : "-");
                    });

                    col.Item().PaddingTop(15).Text("5. GENEL HÜKÜMLER").FontSize(11).Bold();
                    col.Item().PaddingTop(6).Column(md =>
                    {
                        void Madde(string metin)
                        {
                            md.Item().PaddingBottom(4).Row(row =>
                            {
                                row.ConstantItem(15).Text("•").FontSize(11).SemiBold();
                                row.RelativeItem().Text(metin).FontSize(9.5f);
                            });
                        }

                        Madde("Kiracı, kiralanan taşınmazı özenle kullanmakla yükümlüdür ve teslim aldığı gibi geri vermek zorundadır.");
                        Madde("Elektrik, su, doğalgaz ve internet gibi kullanım giderleri kiracıya aittir.");
                        Madde("Kira bedeli, sözleşmede belirtilen tarihte peşin olarak ödenir. Gecikmelerde 6098 sayılı Türk Borçlar Kanunu hükümleri uygulanır.");
                        Madde("Kira artışı, TÜFE (Tüketici Fiyat Endeksi) 12 aylık ortalamalarını geçemez (TBK md. 344).");
                        Madde("Kiracı, kiralanan taşınmazı kısmen veya tamamen üçüncü kişilere devredemez, alt-kiraya veremez.");
                        Madde("Sözleşme süresi bittiğinde, kiracı taşınmazı boşaltmadığı takdirde sözleşme bir yıl uzatılmış sayılır (TBK md. 347).");
                        Madde("Taraflar arasında çıkacak uyuşmazlıklarda taşınmazın bulunduğu yer mahkemeleri yetkilidir.");
                        Madde("İşbu sözleşme 2 (iki) nüsha olarak düzenlenmiş, taraflarca imzalanmış ve birer nüsha alınmıştır.");
                    });

                    col.Item().PaddingTop(25);

                    col.Item().Row(r =>
                    {
                        r.RelativeItem().Column(c1 =>
                        {
                            c1.Item().AlignCenter().Text("KİRAYA VEREN").FontSize(10).Bold();
                            c1.Item().PaddingTop(2).AlignCenter().Text(b.KiralayanAdSoyad).FontSize(9);
                            c1.Item().PaddingTop(30).LineHorizontal(0.5f).LineColor(Colors.Black);
                            c1.Item().AlignCenter().Text("İmza").FontSize(8).Italic();
                        });
                        r.ConstantItem(30);
                        r.RelativeItem().Column(c2 =>
                        {
                            c2.Item().AlignCenter().Text("KİRACI").FontSize(10).Bold();
                            c2.Item().PaddingTop(2).AlignCenter().Text(b.KiraciAdSoyad).FontSize(9);
                            c2.Item().PaddingTop(30).LineHorizontal(0.5f).LineColor(Colors.Black);
                            c2.Item().AlignCenter().Text("İmza").FontSize(8).Italic();
                        });
                    });

                    col.Item().PaddingTop(20).AlignCenter()
                        .Text($"Tarih: {DateTime.Today:dd.MM.yyyy}").FontSize(10).SemiBold();
                });

                page.Footer().Column(c =>
                {
                    c.Item().LineHorizontal(0.3f).LineColor(Colors.Grey.Lighten2);
                    c.Item().PaddingTop(3).Row(r =>
                    {
                        r.RelativeItem().Text(t =>
                        {
                            t.Span("Bu sözleşme örnektir - hukuki geçerlilik için avukat kontrolü öneririz.")
                                .FontSize(7).FontColor(Colors.Grey.Medium).Italic();
                        });
                        r.ConstantItem(60).AlignRight().Text(t =>
                        {
                            t.CurrentPageNumber().FontSize(7);
                            t.Span(" / ").FontSize(7);
                            t.TotalPages().FontSize(7);
                        });
                    });
                });
            });
        }).GeneratePdf(dosyaYolu);
    }
}
