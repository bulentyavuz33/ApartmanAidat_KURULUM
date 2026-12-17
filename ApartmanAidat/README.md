# Apartman Aidat Takip Sistemi

C# Windows Forms + SQLite ile geliştirilmiş, modern dashboard arayüzlü apartman aidat takip uygulaması.

## Özellikler

### 🏠 Dashboard (Ana Sayfa)
- Apartman sakinleri **kart görünümünde**
- Her daire için **fotoğraf veya baş harfli avatar**
- **Borçlular kırmızı**, **alacaklılar yeşil**, **borcu olmayanlar yeşil** renkle vurgulanır
- Üstte 4 istatistik kartı: toplam daire, borçlu sayısı, toplam borç, toplam alacak
- Hızlı arama ve filtreleme (sadece borçlular / sadece ödeyenler / alacaklılar)
- Kartın üstündeki "💵 Ödeme Al" butonu ile tek tıkla ödeme al
- Kartın detayına tıklayarak dairenin tüm aidat geçmişini gör

### 🏠 Daire Yönetimi
- Daire ekleme/düzenleme/silme
- **Fotoğraf yükleme** (JPG, PNG, BMP)
- Sahip ve kiracı bilgileri ayrı, telefon, notlar
- Kirada olan dairelerde kiracı bilgileri görünür

### 💰 Aidat Takibi
- Aylık dönem seçimi
- **Toplu tahakkuk**: Tüm dairelere tek seferde aidat oluştur
- Tam/kısmi ödeme alma, makbuz PDF
- Renkli durum (Ödendi/Kısmi/Gecikti)

### 🧾 Masraf Takibi + Otomatik Tahakkuk ⭐
- Elektrik, su, doğalgaz, temizlik, asansör vb. kategorize masraflar
- **Otomatik dağıtım**: Masraf girilirken "Dairelere paylaştır" seçeneği işaretlenirse,
  masraf tutarı daire sayısına bölünüp her daireye otomatik aidat olarak tahakkuk edilir
- Örnek: 4.000 ₺ asansör bakımı, 10 daire = her daireye 400 ₺ otomatik eklenir

### 📊 Raporlar
- **Borçlu Listesi**: Kim, ne kadar, hangi dönem borçlu
- **Aylık Özet**: Tahakkuk, tahsilat, masraf, net gelir
- **Daire Bakiyeleri**: En çok borçludan en az borçluya sıralama

### 📄 PDF Makbuz
- Her ödeme için profesyonel tahsilat makbuzu
- Apartman adı, makbuz no, imza alanları

## Gereksinimler

- **.NET 8 SDK** ([indir](https://dotnet.microsoft.com/download))
- Windows 10/11

## Çalıştırma

```bash
dotnet run
```

İlk çalıştırmada `apartman.db` (veritabanı) ve `fotograflar/` (foto depolama) klasörü oluşturulur.

## Visual Studio'da açmak

`ApartmanAidat.csproj` dosyasına çift tıkla → F5

## Tek exe olarak yayınla

```bash
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

Çıktı: `bin/Release/net8.0-windows/win-x64/publish/ApartmanAidat.exe`

## Kullanım Akışı

1. Ana sayfada **⚙ Ayarlar**'a tıkla → Apartman adını yaz
2. **Daireler** menüsünden tüm daireleri ekle (fotoğraf da yükleyebilirsin)
3. **Aidatlar** → Mayıs 2026 seç → "💰 Toplu Aidat Tahakkuk" → tutarı gir → tüm dairelere tahakkuk
4. Para getirildiğinde → Ana sayfadan o dairenin kartındaki **💵 Ödeme Al** → tamamdır
5. Elektrik faturası geldi → **Masraflar** → "Yeni Masraf" → tutarı gir → **"Dairelere paylaştır"** işaretle → otomatik tahakkuk
6. **Raporlar** → kim borçlu, aylık özet, daire bakiyeleri

## Veri Yedekleme

Yedek için iki dosya yeterli:
- `apartman.db` (tüm veriler)
- `fotograflar/` klasörü (yüklenen fotoğraflar)

## Kütüphaneler

- **Microsoft.Data.Sqlite** — SQLite veritabanı
- **QuestPDF** — Makbuz PDF üretimi (Community lisansı, ücretsiz)
