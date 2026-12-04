# Sunum Notları

Föy 6.3: canlı demo (temel senaryolar), kısa teknik anlatım (mimari, veritabanı, öne çıkan OOP kararları) ve yapay zeka gösterimi. Önerilen süre: 10–12 dakika.

## 1. Sunumdan önce (hazırlık listesi)

- [ ] Ollama açık mı? Tarayıcıda `http://localhost:11434` → "Ollama is running".
- [ ] **Modeli önceden ısıt:** `llama3.1:8b` bu bilgisayarda ilk yüklemede 3 dakikayı aşabiliyor. Sunumdan 5 dakika önce programda bir talep için "Yapay zekadan öneri al"a bas ya da komut satırında `ollama run llama3.1:8b "merhaba"` yaz. Model bellekte kalınca cevap birkaç saniyede gelir.
- [ ] DevExpress deneme süresi: programı aç, ekranda ve bir PDF raporunda "trial" filigranı var mı bak.
- [ ] Demo için temiz bir veritabanı istersen: Ayarlar → Yedekleme'den önce yedek al; sunum sonrası geri yükleyebilirsin.
- [ ] Kullanıcılar hazır olsun: Koordinatör + en az kayıt görevlisi, depo sorumlusu, sağlık personeli, saha görevlisi, kiosk hesabı.
- [ ] Ekran ölçeği %100–125 ve çözünürlük en az 1366×768 (ekranlar bu boyutlarda denendi).
- [ ] GitHub reposu açık ya da hocaya erişim verilmiş: https://github.com/yusufdursn0/AfetCadirKent

## 2. Açılış (1 dakika)

"Afet sonrası kurulan bir çadır kentte aile kaydı, çadır yerleşimi, depo, yardım dağıtımı, talepler ve gönüllüleri tek bir masaüstü programında yönetiyoruz. Ana akış: **aile kaydı → uygun çadır → ihtiyaç belirleme → stoktan teslim → takip.** C#, Windows Forms, DevExpress, SQL Server LocalDB, Entity Framework Core ve yerel yapay zeka (Ollama) kullandım."

## 3. Canlı demo (7 adım, ~6 dakika)

| # | Ne yapılır | Ne gösterilir |
|---|---|---|
| 1 | **Aile ve kişi kayıt** ekranında bebekli ve hamile bir aile kaydet (anne hamile işaretli, 1 yaşında bebek). | Kayıt sonrası iki ayrı alan: **Destek önceliği: Yüksek** (gerekçeler) ve **Malzeme ihtiyaçları: Mama ✔ Bez ✔ …**. Aynı TC ile ikinci kişi girmeyi dene → "Mükerrer kayıt" uyarısı. |
| 2 | **Çadıra yerleştir** → sistem önerisi → onayla. | Öneri sırası: kullanılabilir → yeterli yer → yerleşim etkisi (sıcak çadır) → en az boş yatak. Çadır planında renk değişir. Aile fişi yazdırılabilir. |
| 3 | **Dağıtım** ekranında Bebek maması için liste hazırla → onayla → bu aileye eksik miktarla teslim et. | Malzeme ihtiyacı olan aile listenin başında. Kısmi teslimatta kalan miktar "bekleyen hak" olarak kalır. Onayda stok FEFO ile ayrılır. |
| 4 | **Talepler** ekranında "Çadır su alıyor" talebi gir → "Yapay zekadan öneri al" → öneriyi onayla → ata → sonuç yazarak tamamla. | Yapay zeka tür (Çadır/arıza), yardım önceliği ve gerekçe önerir; görevli onaylar. Sonuç yazmadan "Tamamla"ya bas → "Sonuç yazılmadan talep tamamlanamaz". |
| 5 | "Çocuk ateşleniyor" talebi gir. | Doğrudan **sağlık personeline** yönlenir, öncelik verilmez, "Sağlık personeli değerlendirecek". Yapay zeka tıbbi aciliyet belirlemez. |
| 6 | Kayıt ekranında bir kişiyi seç → **Aileden ayır**. | Yeni aile numarası; gerekçeler ve haklar iki aile için yeniden hesaplanır; eski bağlantı geçmişte kalır. |
| 7 | Ana ekrana dön → kritik stok / SKT uyarıları ve **Günlük özet**. | Gösterge kutucukları, doluluk göstergesi, stok grafiği, "Şimdi yapılacaklar", yapay zekanın yazdığı durum özeti. |

**Zaman kalırsa:** Raporlar (dağıtım tutanağı → PDF), kiosk girişi (aile no + doğum yılı), Ollama kapalıyken talep girme ("Sınıflandırılmamış" kalır, program çalışmaya devam eder), kullanılmış bir çadırı silmeye çalışma ("silinemez, pasif yapabilirsiniz").

## 4. Teknik anlatım (3 dakika)

### Mimari — 4 katman
```
UI (DevExpress formları) → Business (iş kuralları, servisler, yapay zeka) → DataAccess (EF Core, repository) → Entities (sınıflar, enum'lar)
```
- Formlarda iş kuralı ve veritabanı kodu yok; formlar Business servislerini çağırır.
- Yetki iki katmanda: arayüz yetkisiz menüyü gizler, iş katmanı her işlemde `IzinGerekli` ile tekrar kontrol eder.

### Veritabanı
- SQL Server LocalDB, 27 tablo, EF Core migration'larıyla kurulur; boş veritabanına demo verisi (3 bölge, 30 çadır, 20 aile, 10 ürün) otomatik yüklenir.
- Ana tablolar: `Aileler`, `Kisiler`, `Cadirlar`, `Yerlesimler`, `Urunler`, `Partiler`, `StokHareketleri`, `Dagitimlar`, `DagitimDetaylari`, `Talepler`.
- Bütünlük: CHECK kısıtları, filtreli tekil indeksler (ör. TC), `RowVersion` ile aynı çadır/stok iki kişiye verilemez.
- Kişi, aile, dağıtım, stok hareketi silinmez, pasif yapılır; geçmiş korunur.

### Öne çıkan OOP kararları
| Kavram | Nerede |
|---|---|
| Soyut sınıf + kalıtım | `Kisi` → `Afetzede`, `Gorevli`, `Gonullu`; `StokHareketi` → giriş, dağıtım, iade, hasar, sayım farkı |
| Interface + çok biçimlilik | `IGerekceKurali`: 10 kural sınıfı, her biri kendi destek önceliğini, yerleşim etkisini ve öncelikli malzemelerini döndürür. Yeni gerekçe = yeni sınıf. |
| Interface ile değiştirilebilir servis | `IYapayZekaServisi` → `OllamaServisi`; başka bir yapay zekaya geçmek tek sınıf eklemek |
| Generic | `IRepository<T>`, `YzSonucu<T>` |
| Kapsülleme | Durum geçişleri entity içinde (ör. `Talep.Tamamla(sonuc, zaman)` sonuç boşsa hata verir) |
| İstisna yönetimi | `HataYonetimi`: iş kuralı, doğrulama, yetki ve bağlantı hataları ayrı mesajlarla; teknik ayrıntı log dosyasında |

### Yapay zeka
- Ollama, bilgisayarda yerel çalışır; program `HttpClient` ile `http://localhost:11434`'e bağlanır, JSON çıktı modu kullanılır. İnternet gerekmez, veri dışarı çıkmaz.
- 3 model denendi, Türkçe taleplerde en tutarlı olan `llama3.1:8b` seçildi.
- Cevap okunamazsa veya Ollama kapalıysa talep "Sınıflandırılmamış" kalır; son karar her zaman görevlide.

### Test
- 373 xUnit testi (iş kuralları, veritabanı kısıtları, eşzamanlılık, gerçek bağlantı kopması, yapay zeka cevap ayrıştırma); ayrı test veritabanında çalışır.

## 5. Hocanın sorabileceği sorular ve kısa cevaplar

**Neden Entity Framework Core, neden SQL yazmadın?**
Föy EF Core'u öneriyor. Sorgular C# ile yazılıyor (LINQ), EF Core bunları SQL'e çeviriyor; tablo yapısı migration'larla sürümleniyor. Elle SQL yazmadığım için SQL enjeksiyonu riski de yok.

**Kalıtımı nerede kullandın, neden?**
`Kisi` soyut sınıf; afetzede, görevli ve gönüllünün ortak alanları (ad, soyad, telefon) orada. Her alt sınıf kendine özgü alanları ekliyor. `StokHareketi` de soyut; her hareket türü stoğa etkisini kendisi uyguluyor (çok biçimlilik).

**Interface'i nerede kullandın?**
Gerekçe kurallarında: 10 kuralın hepsi `IGerekceKurali`'nı uyguluyor, değerlendirici hepsini aynı şekilde çağırıyor. Yapay zeka servisinde: `IYapayZekaServisi` sayesinde Ollama yerine başka bir servise tek sınıfla geçilebiliyor ve testlerde sahte servis kullanılabiliyor.

**Yapay zeka yanlış sınıflandırırsa ne olur?**
Öneri ayrı alanlara yazılıyor, görevli onaylamadan uygulanmıyor. Görevli türü elle de seçebiliyor.

**Neden sağlık talebine öncelik vermiyorsun?**
Şartname gereği: yapay zeka ve sistem tıbbi aciliyet belirlemez. Sağlık talebi doğrudan sağlık personeline gider; değerlendirmeyi sağlık personeli yapar.

**Aynı çadırı iki görevli aynı anda verirse?**
`RowVersion` ile iyimser eşzamanlılık: ikinci kaydeden "kayıt başka biri tarafından değiştirildi" mesajı alır ve ekran güncel veriyle yenilenir. Kapasite asla aşılmaz.

**Parolalar nasıl saklanıyor? Kodda parola var mı?**
BCrypt özeti olarak. Kodda ve repoda parola yok; ilk açılışta yönetici hesabı ekrandan oluşturuluyor. Bağlantı dizesi `appsettings.json`'da ve bu dosya `.gitignore` ile repoya girmiyor.

**Bağlantı koparsa ne olur?**
Her kayıt tek bir veritabanı işleminde. Kopma onaydan önceyse "kaydedilmedi", onay sırasındaysa "sonuç belirsiz, listeyi kontrol edin" mesajı çıkıyor. Testlerde bağlantı gerçekten koparılarak denendi.

**Neden masaüstü ve yerel yapay zeka?**
Afet bölgesinde internet kesintili olabilir; program ve yapay zeka internetsiz çalışıyor, kişisel veriler bilgisayar dışına çıkmıyor.

**Yapay zeka araçlarından yararlandın mı?**
Evet. Geliştirmede kod yardımcısı olarak Claude Code kullandım; README'de ve raporun 7.2 bölümünde belirttim. Uygulama özelliği olarak da yerel Ollama modeli var.

**Projenin eksikleri neler?**
Tek bilgisayarda (LocalDB) çalışıyor; çok kullanıcılı ağ kurulumu için SQL Server'a geçilmesi gerekir. Yerel model ilk yüklemede yavaş olabilir. DevExpress lisans gerektiriyor. (Rapor 4. bölüm.)
