# Afet Çadır Kent Yönetim Otomasyonu

Afet sonrası kurulan bir çadır kentte afetzedeleri, aileleri, çadırları, yardım malzemelerini, talepleri ve gönüllüleri tek bir masaüstü uygulamasından yönetmek için geliştirilen Windows Forms uygulaması.

**Ana akış:** Aile kaydı → Uygun çadır → İhtiyaç belirleme → Stoktan teslim → Takip

> Nesne Tabanlı Programlama (2. sınıf) dönem projesidir. Proje tamamlanmıştır; proje raporu ana klasördedir: [AfetCadirKent_Proje_Raporu.pdf](AfetCadirKent_Proje_Raporu.pdf) · [Word](AfetCadirKent_Proje_Raporu.docx). Programın ürettiği rapor çıktıları: [docs/rapor/ciktilar](docs/rapor/ciktilar).

## Özellikler

| Modül | Özellikler |
|---|---|
| İlk kurulum ve giriş | İlk açılışta yönetici hesabı oluşturma, BCrypt ile saklanan parolalar, 6 rol ve görme / değiştirme / rapor alma izinleri |
| Kayıt | Aile ve kişi kaydı, mükerrer kayıt kontrolü (Türkçe karakter farkları yok sayılır), kamerayla fotoğraf, aileden ayırma, hastane durumu, aile fişi |
| Gerekçeli öncelik | Ailenin **destek önceliği** ve **malzemeye özel ihtiyaçları** ayrı ayrı; görevli açıklamayla gerekçe ekleyip çıkarabilir |
| Çadır | Renkli, tıklanabilir çadır planı (TileControl), sistem önerisi ve görevli onayı, kapasite kontrolü, bekleme listesi |
| Depo | Parti ve son kullanma tarihli stok (en yakın SKT önce), bağışçılar, iade / hasar / sayım, stok tahmini, kritik seviye ve SKT uyarıları |
| Dağıtım | Malzeme ihtiyacı olan aileler önde, gerekçeli istisna, onayda stok ayırma, teslim ve kısmi teslimat, gün sonu |
| Talepler | Yapay zeka önerisi ve görevli onayı, otomatik yönlendirme, atama, takip, sonuç yazılmadan kapatılamaz |
| Yapay zeka (Ollama) | Talep sınıflandırma (JSON), Koordinatör için günlük özet; sağlık taleplerine öncelik verilmez; Ollama kapalıyken program çalışmaya devam eder |
| Diğer | Yakın bulma, gönüllüler ve vardiya takvimi, tam ekran kiosk ve duyurular, raporlar (PDF/Excel), işlem geçmişi, yedek alma / geri yükleme, eşzamanlılık ve bağlantı kesintisi mesajları |

Uygulamada 18 ekran vardır; ana ekranda sol menü, gösterge kutucukları, yatak doluluğu göstergesi, stok grafiği, "Şimdi yapılacaklar" listesi ve yapay zeka özeti bulunur. Ekran görüntüleri: [docs/rapor-gorselleri/ekranlar](docs/rapor-gorselleri/ekranlar).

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
| Test | xUnit (373 test) |
| Kurulum | ClickOnce (Visual Studio "Yayımla") |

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

## Kurulum dosyası (setup.exe)

Kurulum dosyası Visual Studio'da `AfetCadirKent.UI` projesine sağ tıklanıp **Yayımla** seçilerek ve `ClickOnceProfile` profiliyle üretilir; komut satırından:
```
msbuild src/AfetCadirKent.UI /t:Publish /p:PublishProfile=ClickOnceProfile /p:Configuration=Release
```
Çıktı `src/AfetCadirKent.UI/bin/Release/net10.0-windows/app.publish/` klasöründedir (`setup.exe`). Profil, yerel `appsettings.json` dosyasını kuruluma ekler. Kurulan bilgisayarda .NET 10 masaüstü çalışma zamanı ve SQL Server LocalDB, yapay zeka için Ollama gerekir. Kurulum imzasız olduğu için Windows "yayımcı doğrulanamıyor" uyarısı gösterir.

## İlk açılış

Demo verisi kullanıcı içermez ve kodda hiçbir parola bulunmaz. Uygulama ilk açıldığında veritabanını hazırlar ve **"İlk yönetici hesabını oluştur"** ekranını açar; burada oluşturulan hesap Koordinatör yetkisindedir. Ardından bu hesapla giriş yapılır ve ana ekran açılır. Diğer rolleri (kayıt görevlisi, depo sorumlusu, sağlık personeli, saha görevlisi, kiosk) Koordinatör, sol menüdeki **Yönetim → Ayarlar ve kullanıcılar** ekranından ekler.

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

[Gereksinimler](docs/REQUIREMENTS.md) · [Mimari](docs/ARCHITECTURE.md) · [Kararlar](docs/PROJECT_DECISIONS.md) · [Durum](docs/PROJECT_STATUS.md) · [Kurulum](docs/SETUP.md) · [Test](docs/TESTING.md) · [Sunum notları](docs/SUNUM_NOTLARI.md) · [Final denetim](docs/FINAL_AUDIT.md) · [Proje raporu](AfetCadirKent_Proje_Raporu.pdf)
