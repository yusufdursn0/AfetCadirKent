# Kurulum

## 1. Gereksinimler
- Windows 10/11
- Visual Studio 2026 – ".NET masaüstü geliştirme" ve "Veri depolama ve işleme" iş yükleri (SQL Server LocalDB bununla gelir)
- .NET 10 SDK (`dotnet --list-sdks` ile kontrol edin)
- DevExpress WinForms **26.1.6** (deneme veya lisanslı sürüm). Kurulum, NuGet kaynağı olarak `C:\Program Files\DevExpress 26.1\Components\System\Components\Packages` klasörünü ("DevExpress 26.1 Local") ekler; proje `DevExpress.Win.Design` paketini bu kaynaktan alır. Deneme sürümünde uygulama açılırken DevExpress'in "About" bilgilendirme penceresi görünür; kapatıp devam edin.
- Ollama (yapay zeka özellikleri için; yoksa uygulama çalışır, talepler "Sınıflandırılmamış" kalır)

## 2. LocalDB kontrolü
```
sqllocaldb info
```
Çıktıda `MSSQLLocalDB` görünmelidir. Görünmüyorsa: `sqllocaldb create MSSQLLocalDB`.

## 3. Ayar dosyası
`src/AfetCadirKent.UI/appsettings.example.json` dosyasını aynı klasöre `appsettings.json` adıyla kopyalayın.

| Ayar | Açıklama |
|---|---|
| `ConnectionStrings:AfetDb` | Veritabanı bağlantısı. Varsayılan LocalDB, Windows kimlik doğrulaması (parola yok). |
| `Ollama:Adres` | Ollama adresi, varsayılan `http://localhost:11434` |
| `Ollama:Model` | Kullanılacak model adı (ör. `llama3.1:8b`, K-079) |
| `Ollama:ZamanAsimiSaniye` | Yapay zeka cevabı için bekleme süresi (varsayılan 180; modelin ilk yüklenmesi 30–120 sn sürebilir) |
| `Uygulama:SktUyariGunu` | Son kullanma tarihi kaç gün kala uyarı verilsin |
| `Uygulama:YedekKlasoru` | Ayarlar → Yedekleme'de önerilen klasör (tam yol, ör. `C:\\AfetCadirKentYedek`). Boş bırakılırsa kullanıcı klasöründe "AfetCadirKent Yedekleri" kullanılır. Yedek kişisel ve sağlık bilgisi içerir: OneDrive gibi bulutla eşitlenen bir klasör seçmeyin. Klasöre SQL Server (LocalDB'de oturum açan kullanıcı) yazabilmelidir. |

`appsettings.json` repoya yüklenmez (`.gitignore`).

## 4. Ollama
1. ollama.com adresinden Ollama'yı kurun.
2. Modeli indirin: `ollama pull llama3.1:8b`
3. Çalıştığını kontrol edin: tarayıcıda `http://localhost:11434` → "Ollama is running".

## 5. Veritabanı
Migration aracı proje içindeki yerel araç manifestiyle (`dotnet-tools.json`) gelir; bilgisayara ayrıca kurulum gerekmez.
```
dotnet tool restore
dotnet ef database update --project src/AfetCadirKent.DataAccess
```
- Bağlantı dizesi sırasıyla `AFETCADIRKENT_DB` ortam değişkeninden, yoksa `src/AfetCadirKent.UI/appsettings.json` içindeki `ConnectionStrings:AfetDb` değerinden okunur. Kodda bağlantı dizesi yoktur.
- Komut, eksik migration'ları uygular; mevcut veriyi silmez.
- Aşama 5'ten itibaren uygulama açılışta aynı işlemi kendisi yapacak ve veritabanı boşsa demo verisini (3 bölge, 30 çadır, 20 aile, 10 ürün) yükleyecektir. Şu an demo verisi yalnızca test veritabanına yüklenir.

## 6. Testler
```
dotnet test
```
- Testler LocalDB üzerinde ayrı bir `AfetCadirKent_Test` veritabanı kullanır; her çalıştırmada bu veritabanı silinip migration ve demo verisiyle yeniden kurulur. Geliştirme veritabanına (`AfetCadirKent`) dokunulmaz.
- Farklı bir SQL Server örneği için `AFETCADIRKENT_TEST_SUNUCU` ortam değişkenine sunucu adını yazın (Windows kimlik doğrulaması kullanılır).
- Ayrıntı: `docs/TESTING.md`.

## 7. Derleme ve çalıştırma
```
dotnet build AfetCadirKent.slnx
```
Visual Studio'da `AfetCadirKent.UI` başlangıç projesi olarak seçilip çalıştırılır (veya `dotnet run --project src/AfetCadirKent.UI`).

İlk açılışta:
1. Uygulama veritabanını kendisi hazırlar ("Veritabanı hazırlanıyor…"): migration'lar uygulanır, veritabanı boşsa demo verisi yüklenir.
2. Hiç kullanıcı yoksa **"İlk yönetici hesabını oluştur"** ekranı açılır. Ad, soyad, kullanıcı adı ve parola girilir; bu hesap Koordinatör yetkisiyle oluşur. Kodda ve demo verisinde parola yoktur.
3. Giriş ekranında bu kullanıcı adı ve parolayla giriş yapılır; Ribbon'lu ana ekran açılır. Göstergeler rolün yetkisine göre görünür.
4. "Oturumu kapat" giriş ekranına döner; pencereyi kapatmak uygulamayı kapatır.

Hata ve uyarıların teknik ayrıntısı `logs/` klasörüne (uygulamanın çalıştığı klasörde) yazılır.
