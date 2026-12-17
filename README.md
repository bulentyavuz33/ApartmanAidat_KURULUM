<p align="center">
  <img src="docs/banner.png" alt="BY5 Apartman Aidat Takip Sistemi" width="100%">
</p>

<h1 align="center">BY5 Apartman Aidat Takip Sistemi</h1>

<p align="center">
  Apartman ve siteler için aidat, kira, kasa ve masraf takibini tek ekranda toplayan Windows masaüstü programı.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet" alt=".NET 8">
  <img src="https://img.shields.io/badge/Windows-WinForms-0078D6?logo=windows" alt="Windows">
  <img src="https://img.shields.io/badge/Veritaban%C4%B1-SQLite-003B57?logo=sqlite" alt="SQLite">
  <img src="https://img.shields.io/badge/PDF-QuestPDF-E34F26" alt="QuestPDF">
  <img src="https://img.shields.io/badge/Lisans-MIT-green" alt="MIT">
</p>

---

## Neler yapar?

| Modül | Açıklama |
|---|---|
| 🏠 **Gösterge Paneli** | Kart görünümü ve bina şeması arasında geçiş, borçlu daireler bir bakışta |
| 🏢 **Daireler ve Bloklar** | Çok bloklu siteler, blok eklenince daireler otomatik oluşur |
| 👥 **Kişiler** | Malik ve kiracı kayıtları, iletişim bilgileri |
| 💰 **Aidatlar** | Toplu tahakkuk, ödemeler en eski borçtan düşülür (FIFO) |
| 🔥 **Özel Tahakkuk** | Doğalgaz ve su sayaçları gibi daireye özel tutar girişi |
| 📄 **Kiralar** | Kira sözleşmeleri, FIFO tahsilat, depozito takibi |
| 🧾 **Masraflar ve Tedarikçiler** | Gider kayıtları ve firma listesi |
| 🏦 **Kasa** | Giriş ve çıkışlar, her tahsilatta otomatik makbuz |
| 📊 **Raporlar** | Dört sekmeli raporlar, her raporda PDF önizleme ve yazdırma |
| 📁 **Daire Belge Arşivi** | Her daire için fotoğraf, sözleşme ve belge klasörleri |
| ✍️ **Kira Sözleşmesi Şablonu** | Daire kaydından otomatik doldurulan PDF sözleşme |

## Ekran görüntüleri

<!-- docs/ekran klasörüne PNG koyduğunda burada kendiliğinden görünür -->
_Ekran goruntuleri yakinda eklenecek._

## Kurulum

1. Sağ taraftaki **Releases** bölümünden son sürümü indir (ya da kaynak koddan derle).
2. Klasörü bir yere aç ve **KUR.bat** dosyasını çalıştır.
3. Masaüstündeki kısayoldan programı aç. Veritabanı ilk açılışta kendiliğinden oluşur.

**Gereksinim:** Windows 10 veya 11, .NET 8 Desktop Runtime.

### Kaynak koddan derleme

```bash
dotnet build -c Release
```

## Teknik bilgiler

- C# WinForms, `net8.0-windows`, yüksek DPI desteği (PerMonitorV2)
- SQLite veritabanı, eski veritabanları açılışta kendiliğinden güncellenir
- QuestPDF ile rapor, makbuz ve sözleşme üretimi

## Lisans

MIT Lisansı ile yayınlanmıştır. Ayrıntılar için [LICENSE](LICENSE) dosyasına bakın.

---

<p align="center">
  <b>Bülent Yavuz · BY5</b><br>
  <a href="https://bulentyavuz.com">bulentyavuz.com</a> · bulent@bulentyavuz.com
</p>
