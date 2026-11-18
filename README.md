# Afet Çadır Kent Yönetim Otomasyonu

Afet sonrası kurulan bir çadır kentte afetzedeleri, aileleri, çadırları, yardım malzemelerini, talepleri ve gönüllüleri tek bir masaüstü uygulamasından yönetmek için geliştirilen Windows Forms uygulaması.

**Ana akış:** Aile kaydı → Uygun çadır → İhtiyaç belirleme → Stoktan teslim → Takip

> Nesne Tabanlı Programlama (2. sınıf) dönem projesidir. Proje geliştirme aşamasındadır; güncel durum için [docs/PROJECT_STATUS.md](docs/PROJECT_STATUS.md).

## Özellikler ve durum

Geliştirme aşamalara bölünmüştür; güncel ayrıntı için [PROJECT_STATUS.md](docs/PROJECT_STATUS.md). Ekranlar aşama aşama eklenmektedir: ilk kurulum, giriş, Ribbon'lu ana ekran, aile/kişi kayıt, kişi listesi, çadır planı, bekleme listesi, ürün tanımları, stok girişi, stok durumu, dağıtım, talepler, yakın bulma, işlem geçmişi, gönüllüler, kiosk, raporlar, aile fişi ve ayarlar/kullanıcılar hazırdır (18 ekranın tamamı); diğer "hazır" özellikler iş katmanında çalışır ve otomatik testlerle doğrulanır, ekranları Aşama 7'de gelecektir.

| Özellik | Durum |
|---|---|
| Aile ve kişi kaydı, mükerrer kayıt kontrolü (Türkçe karakter farkları yok sayılır), aileden ayırma, hastane durumu | ✅ Hazır (iş katmanı) |
| Gerekçeli öncelik: ailenin **destek önceliği** ve **malzemeye özel ihtiyaçları** ayrı ayrı | ✅ Hazır (iş katmanı) |
| Çadır önerisi, kapasite kontrolü, bekleme listesi, çadır planı verisi | ✅ Hazır (iş katmanı) |
| Parti ve son kullanma tarihli depo (en yakın SKT önce), dağıtıma ayırma, kısmi teslimat, gün sonu | ✅ Hazır (iş katmanı) |
| Stok tahmini, kritik seviye ve SKT uyarıları | ✅ Hazır (iş katmanı) |
| Talep ve görev takibi, ilk yönetici kurulumu ve giriş, kiosk işlemleri | ✅ Hazır (iş katmanı) |
| Yerel yapay zeka (Ollama) ile talep sınıflandırma ve günlük özet | ✅ Hazır (iş katmanı; Ollama kurulumu gerekir) |
| İlk kurulum, giriş, Ribbon'lu ana ekran (rol bazlı göstergeler, doluluk göstergesi, talep grafiği, stok uyarıları, yapay zeka günlük özeti) | ✅ Hazır (ekran) |
| Aile ve kişi kayıt (mükerrer uyarısı, kamerayla fotoğraf, gerekçeler, aileden ayırma), kişi listesi ve arama (durum değiştirme, hareket geçmişi) | ✅ Hazır (ekran) |
| Renkli çadır planı (TileControl), sistem önerisi ve görevli onayı, bekleme listesi | ✅ Hazır (ekran) |
| Ürün tanımları, stok girişi (bağışçı kaydı dahil), stok durumu (partiler, hareketler, uyarılar, stok tahmini) | ✅ Hazır (ekran) |
| Dağıtım (malzeme ihtiyacı olanlar önde, istisna, onay, teslim ve kısmi teslimat, gün sonu); talepler (yapay zeka önerisi ve görevli onayı, atama, takip, zorunlu sonuç) | ✅ Hazır (ekran) |
| Yakın bulma (Türkçe karakter farkı yok sayılan arama, yaş/memleket daraltma, görüşmeye dayalı doğrulama); işlem geçmişi ekranı | ✅ Hazır (ekran) |
| Gönüllüler (vardiya takvimi, görev ataması); tam ekran kiosk (aile girişi, talep bırakma, talep durumu, duyurular) | ✅ Hazır (ekran) |
| Raporlar (dağıtım tutanağı, stok, nüfus, talep; PDF/Excel), aile fişi; ayarlar ve kullanıcılar (roller, gerekçe ayarları, duyurular) | ✅ Hazır (ekran) |
| Yedek alma/geri yükleme (Ayarlar → Yedekleme), eşzamanlılık mesajları ve ekranın yenilenmesi, bağlantı kesintisinde "kaydedildi mi?" bilgisi | ✅ Hazır |

## Kullanılan teknolojiler

| Alan | Teknoloji |
|---|---|
| Geliştirme ortamı | Visual Studio 2026, C# |
| Platform | .NET 10 (LTS), Windows Forms |
| Arayüz | DevExpress WinForms (XtraForm, Ribbon, GridControl, LayoutControl, TileControl, XtraReports …) |
| Veritabanı | SQL Server LocalDB |
| Veri erişimi | Entity Framework Core 10 (migration + seed) |
| Yapay zeka | Ollama (yerel model, `HttpClient` ile `http://localhost:11434`) |
| Parola güvenliği | BCrypt.Net-Next |
| Loglama | Serilog (dosya) |
| Test | xUnit |

## Proje yapısı

```
src/AfetCadirKent.Entities     Entity sınıfları ve enum'lar
src/AfetCadirKent.DataAccess   EF Core DbContext, migration'lar, seed, generic repository
src/AfetCadirKent.Business     İş kuralları, servisler, yapay zeka servisi
src/AfetCadirKent.UI           DevExpress WinForms arayüzü
tests/AfetCadirKent.Tests      xUnit testleri
docs/                          Gereksinimler, mimari, kararlar, kurulum
```

## Kurulum (özet)

Ayrıntılı adımlar: [docs/SETUP.md](docs/SETUP.md)

1. Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü) ve .NET 10 SDK kurulu olmalı. SQL Server LocalDB Visual Studio ile gelir.
2. DevExpress WinForms **26.1** bileşenlerini kurun (devexpress.com/products/try – 30 günlük deneme). Proje paketleri kurulumun eklediği yerel NuGet kaynağından alır.
3. Ayar dosyasını oluşturun:
   `src/AfetCadirKent.UI/appsettings.example.json` → aynı klasöre `appsettings.json` olarak kopyalayın ve gerekirse düzenleyin. Bu dosya `.gitignore` ile repoya yüklenmez.
4. Ollama'yı kurun (ollama.com) ve modeli indirin:
   ```
   ollama pull llama3.1:8b
   ```
5. Veritabanını oluşturun (SQL Server LocalDB):
   ```
   dotnet tool restore
   dotnet ef database update --project src/AfetCadirKent.DataAccess
   ```
   Bağlantı dizesi `appsettings.json` dosyasından (veya `AFETCADIRKENT_DB` ortam değişkeninden) okunur. Bu adım isteğe bağlıdır: uygulama açılışta migration'ları kendisi uygular ve veritabanı boşsa demo verisini yükler.
6. Çözümü (`AfetCadirKent.slnx`) Visual Studio'da açıp `AfetCadirKent.UI` projesini başlatın.

## İlk açılış

Demo verisi kullanıcı içermez ve kodda hiçbir parola bulunmaz. Uygulama ilk açıldığında veritabanını hazırlar ve **"İlk yönetici hesabını oluştur"** ekranını açar; burada oluşturulan hesap Koordinatör yetkisindedir. Ardından bu hesapla giriş yapılır ve Ribbon'lu ana ekran açılır. Diğer rolleri (kayıt görevlisi, depo sorumlusu, sağlık personeli, saha görevlisi, kiosk) Koordinatör, **Ana sayfa → Ayarlar ve kullanıcılar** ekranından ekler.

**Kiosk:** Kiosk rolündeki hesapla giriş yapılınca ana ekran yerine tam ekran kiosk açılır; afetzede aile numarası ve doğum yılıyla girer. Kiosk Alt+F4 ile kapanmaz; görevli **Ctrl+Shift+Q** tuşlarına basıp kiosk hesabının parolasını girerek çıkar ve giriş ekranına döner.

## Testleri çalıştırma

```
dotnet test
```
Testler ayrı bir LocalDB test veritabanı (`AfetCadirKent_Test`) kullanır ve her çalıştırmada onu yeniden kurar; geliştirme veritabanına dokunmaz. Ayrıntı: [docs/TESTING.md](docs/TESTING.md).

## Yapay zeka kullanım beyanı

- **Uygulama özelliği:** Talep sınıflandırma ve günlük özet, bilgisayarda yerel çalışan bir Ollama modeliyle yapılır; veriler bilgisayar dışına çıkmaz. Yapay zeka tıbbi aciliyet belirlemez; son karar her zaman görevlidedir.
- **Geliştirme:** Bu projenin geliştirilmesinde kod yardımcısı olarak **Claude Code (Anthropic)** kullanılmıştır.

## Dokümanlar

[Gereksinimler](docs/REQUIREMENTS.md) · [Mimari](docs/ARCHITECTURE.md) · [Kararlar](docs/PROJECT_DECISIONS.md) · [Durum](docs/PROJECT_STATUS.md) · [Kurulum](docs/SETUP.md) · [Test](docs/TESTING.md)
