# Proje Durumu

_Son güncelleme: 2026-12-04_

## Aşama özeti

| Aşama | İçerik | Durum |
|---|---|---|
| 0 | Şartname analizi, gereksinim envanteri, kararlar, mimari | ✅ Tamamlandı |
| 1 | Solution iskeleti, projeler, `appsettings.example.json`, README taslağı | ✅ Tamamlandı |
| 2 | Entity'ler, DbContext, migration, seed | ✅ Tamamlandı (P1) |
| 3 | Business servisleri ve kurallar + birim testleri | ✅ Tamamlandı (P2–P5) |
| 4 | Ollama yapay zeka servisi + testleri | ✅ Tamamlandı (P6, 2026-10-20) |
| ⏸ | DevExpress kurulumu ve Ollama modeli (kullanıcı) | ✅ DevExpress 26.1.6 kuruldu (2026-10-25) |
| 5 | UI temeli: ilk kurulum, giriş, Ribbon ana ekran, rol bazlı menü | ✅ Tamamlandı (P7, 2026-10-25; commit ve push 2026-10-27) |
| 6 | Ana akış formları | ✅ P8–P11 tamamlandı (2026-10-26 – 2026-10-31). P8+P9 commit `514ff67` (push 2026-10-31); P10 ve P11'in commit'i kullanıcı onayını bekliyor |
| 7 | Diğer formlar | ✅ P12 (yakın bulma, işlem geçmişi), P13 (gönüllüler, kiosk) ve P14 (raporlar, aile fişi, ayarlar ve kullanıcılar) 2026-10-31'de tamamlandı; commit kullanıcı onayını bekliyor |
| 8 | Altyapı: eşzamanlılık, yedek/geri yükleme, bağlantı kesintisi | ✅ P15 tamamlandı (2026-11-02); commit kullanıcı onayını bekliyor |
| 9 | Kabul testi ve hata düzeltme | ✅ P16 tamamlandı (2026-11-10); commit kullanıcı onayını bekliyor |
| 10 | Final denetim, dokümanlar | ✅ P17 tamamlandı (2026-12-04): proje raporu, setup.exe, SUNUM_NOTLARI, FINAL_AUDIT (READY FOR DELIVERY) |

## Sıradaki adım
Geliştirme tamamlandı (`FINAL_AUDIT.md`: READY FOR DELIVERY). Kalan işler kullanıcıda: sunum ve canlı demo (`SUNUM_NOTLARI.md` hazırlık listesi), DevExpress lisans/filigran kontrolü, raporun teslimi.

## Takvim (teslim: Aralık başı)

Kural: oturum başına bir iş paketi (CLAUDE.md 1.2.1). Tarihler hedeftir; gerekirse kayar.

| # | Hedef tarih | İş paketi |
|---|---|---|
| P1 | 16 Eki | Aşama 2: entity'ler, DbContext, migration, demo verisi, veritabanı testleri |
| P2 | ~17–18 Eki | Aşama 3a: Türkçe normalizasyon, mükerrer kontrol, kayıt servisi, aileden ayırma, gerekçe kuralları |
| P3 | ~19–20 Eki | Aşama 3b: çadır önerisi, yerleşim, bekleme listesi |
| P4 | ~21–22 Eki | Aşama 3c: depo, FEFO, ayırma/teslim/iptal, hak hesabı, kısmi teslimat, stok tahmini |
| P5 | ~23–24 Eki | Aşama 3d: talep iş akışı, yetki kontrolü, işlem geçmişi, kurulum/giriş servisi |
| P6 | ~27–28 Eki | Aşama 4: Ollama servisi (interface, JSON, hata → "Sınıflandırılmamış") |
| — | ~29 Eki–4 Kas | Kullanıcı: Ollama kurulumu ve model denemesi; rapor malzemesi (ER, UML), sunum notları taslağı |
| ⏸ | ~~~5 Kas~~ **25 Eki** | **Kullanıcı: DevExpress kurulumu** ✅ (plandan önce kuruldu: 30 günlük deneme ~22 Kas'ta biter (kurulum 23 Eki); sunum ve teslim bu tarihten sonraysa lisans/uzatma gerekir) |
| P7 | ~~~5–7 Kas~~ **25 Eki** ✅ | Aşama 5: ilk kurulum, giriş, ana ekran, rol bazlı menü |
| P8–P11 | ~8–18 Kas (P8 ✅ 26 Eki, P9 ✅ 27 Eki, P10 ✅ 27 Eki, P11 ✅ 31 Eki) | Aşama 6: ana akış formları (kayıt, kişi listesi, çadır planı, bekleme, ürün, stok, dağıtım, talepler ✅) |
| P12–P14 | ~19–24 Kas (P12, P13, P14 ✅ 31 Eki) | Aşama 7: yakın bulma, gönüllüler, kiosk, raporlar, ayarlar, işlem geçmişi, aile fişi |
| P15 | ~25–26 Kas (✅ 2 Kas) | Aşama 8: eşzamanlılık, yedek/geri yükleme, bağlantı kesintisi |
| P16 | ~27–28 Kas (✅ 10 Kas) | Aşama 9: kabul testi, hata düzeltme; ekran görüntüleri |
| P17 | ~29–30 Kas | Aşama 10: final denetim, dokümanlar, sunum notları |

## Tamamlananlar
- **Aşama 0:** Föy ve Şartname PDF'leri okundu, CLAUDE.md ile karşılaştırıldı (çelişki yok; Föy içindeki "opsiyonel/zorunlu" tutarsızlığı K-001'de çözüldü). `REQUIREMENTS.md` (142 gereksinim), `PROJECT_DECISIONS.md`, `ARCHITECTURE.md`.
- **Aşama 1:**
  - `AfetCadirKent.slnx` + 5 proje (Entities, DataAccess, Business, UI, Tests); referans yönü UI → Business → DataAccess → Entities.
  - Paketler: EF Core 10.0.13 (SqlServer, Design), BCrypt.Net-Next 4.2.0, Microsoft.Extensions (Configuration.Json, DI), Serilog.Sinks.File, xUnit.
  - `.gitignore`: `appsettings.json` ve `*.bak` eklendi; `appsettings.example.json` repoda.
  - UI `Program.cs`: Serilog dosya logu, `appsettings.json` yoksa kurulum mesajı.
  - `README.md` taslağı ve `docs/SETUP.md`.
  - `dotnet build`: 0 uyarı, 0 hata.
- **Aşama 2 (P1, 2026-10-16):**
  - 27 tablo: entity'ler (soyut `Kisi` → `Afetzede`/`Gorevli`/`Gonullu`; soyut `StokHareketi` → 5 tür, TPH), Fluent konfigürasyonlar, CHECK kısıtları, filtreli tekil indeksler, RowVersion.
  - Migration `IlkOlusturma`; roller (6), yetki matrisi (68), gerekçeler (10) migration ile gelir.
  - `DemoVeriYukleyici` + `VeritabaniHazirlayici`: uygulama açılışında migration + boşsa demo verisi (K-060).
  - Generic `IRepository<T>` / `Repository<T>`, `VeriOturumu` (unit of work), tasarım zamanı fabrikası (bağlantı dizesi ortam değişkeni veya yerel `appsettings.json`).
  - Geliştirme veritabanı `AfetCadirKent` LocalDB'de oluşturuldu (şema + referans verisi; demo verisi ilk uygulama açılışında yüklenecek).
  - 52 test (birim + `AfetCadirKent_Test` üzerinde veritabanı testleri), tamamı başarılı.
- **Aşama 3a (P2, 2026-10-16):**
  - Business altyapısı: `Oturum` (rol izinleri, `IzinGerekli`), Business istisnaları, işlem geçmişi yazıcısı, eşzamanlılık/tekillik hatalarını anlaşılır mesaja çeviren `GuvenliKaydetAsync`, `TimeProvider` ile test edilebilir zaman.
  - Gerekçe kuralları: `IGerekceKurali` + 10 kural sınıfı (polimorfizm), `GerekceDegerlendirici` (en yüksek gerekçe → destek önceliği, elle ekleme/kaldırma), `GerekceServisi` (toplu değerlendirme, ürün bazlı malzeme ihtiyacı, açıklamalı elle değişiklik + geri alma + geçmiş).
  - Kayıt: `MukerrerKontrol` (TC engeli, ad-soyad + yaş farkı < 2, Türkçe karakter farkı yok sayılır), `KayitServisi` (aile/kişi kaydı, sonradan yakın ekleme, güncelleme, sağlık bilgisi, durum geçişleri ve hareketler, aileden ayırma, pasif yapma, refakatsiz çocuk ve sağlık notu görünürlüğü, listeleme/arama).
  - 103 test, tamamı başarılı; derleme 0 uyarı.
- **Aşama 3b (P3, 2026-10-16; commit 2026-10-17):**
  - `CadirOneriMotoru`: kullanılabilir → yeterli yer → yerleşim etkisi → en az israf; tek çadır yetmezse aynı bölgede iki çadır; öneri özeti metni.
  - `CadirServisi`: bölge ve çadır ekle/listele/güncelle/sil/pasif (kullanılmışsa silinemez, dolu çadır kapatılamaz), çadır planı (renk durumu, çadırdaki aileler), öneri, görevli onayıyla yerleştirme (aile iki çadıra yerleşebilir), çadır değişikliği.
  - `BeklemeListesiServisi`: ekleme, öncelik + bekleme süresine göre sıralı liste, yer açılan çadır için öneri, onayla yerleştirme, listeden çıkarma; doğrudan yerleşen aile listeden otomatik çıkar.
  - 124 test (eşzamanlı yerleştirme dahil), tamamı başarılı; derleme 0 uyarı.
- **Aşama 3c (P4, 2026-10-17):**
  - Saf kurallar: `FefoSecici` (SKT'si en yakın uygun parti önce, SKT geçmiş/pasif dışlanır, partilere bölme, yetersiz stok mesajı), `HakHesaplayici` (kişi/aile/bebek başı, hastanedeki üye dahil, tekrar alma süresi), `StokTahminMotoru` (tüketime ve hakka göre iki tahmin, dönem, "hesaplanamıyor").
  - Entity: `StokAyirma.TeslimEt/SerbestBirak`; `StokHareketi.PartidenGeriAl` (her tür kendi etkisini geri alır; dağıtım geri alınamaz).
  - `UrunServisi`: ürün ve ürün ayarları ekle/listele/güncelle/sil/pasif (kullanılmışsa silinemez), bağışçı kaydı.
  - `StokServisi`: stok girişi (parti, SKT, bağışçı), iade, hasar, sayım farkı, hatalı hareketi pasif yapma, SKT geçenleri fireye düşme, stok durumu (fiziksel / ayrılan / kullanılabilir ayrı), hareket listesi, kritik seviye ve SKT uyarıları, stok tahmini.
  - `DagitimServisi`: liste hazırlama (hakkı doğanlar + devreden bekleyen hak, malzeme ihtiyacı olanlar önde), taslakta aile ekleme (süre dolmamışsa gerekçeli istisna) ve satır çıkarma, onayda FEFO ayırma, teslim (teslim eden/alan/miktar/zaman, kısmi teslimat), teslim iptali, liste iptali, gün sonu ve önceki günleri kapatma; refakatsiz çocuk ailesi Koordinatör dışında gizli (K-068).
  - 156 test, tamamı başarılı; derleme 0 uyarı.
- **Denetim düzeltmeleri (2026-10-17, kritik maddeler):**
  - Devreden hak modeli: `DagitimDetaylari.DevredenMiktar` (migration `DevredenHakVeTekAcikListe`); ödenmemiş devreden artık kaybolmuyor, devredenin teslimi tekrar alma süresini kaydırmıyor (K-046).
  - Ürün başına tek açık dağıtım listesi için filtreli tekil indeks; eşzamanlı ikinci listeye anlaşılır mesaj (K-049a, K-062).
  - Dokümanlar kodla eşitlendi: ARCHITECTURE'daki olmayan tip adları, K-028, TESTING'deki transaction açıklaması.
  - 165 test, tamamı başarılı. Geliştirme veritabanına migration uygulandı (veri kaybı yok).
- **Denetim düzeltmeleri (2026-10-17, önemli maddeler 4, 5, 8, 9):**
  - Yeni üründe ve kategori değişiminde gerekçe ↔ ürün eşleşmeleri kendiliğinden kuruluyor; öncelikli kategorilerin tek kaynağı `ReferansVerisi` (K-041).
  - Uzun metin hataları: sistemin birleştirdiği açıklamalar sütuna sığdırılıyor, aile/gönüllü notları doğrulanıyor, veritabanı uzunluk hatası anlaşılır mesaja çevriliyor.
  - Refakatsiz çocuk görünürlüğü `RefakatsizGizlilik` yardımcısında toplandı; gerekçe, bekleme listesi, aile güncelleme/kişi ekleme ve aileden ayırmadaki açıklar kapatıldı (K-068).
  - README (hazır/planlanan ayrımı, veritabanı adımı) ve SETUP (dotnet-ef, ortam değişkenleri, test veritabanı) güncellendi.
  - 170 test, tamamı başarılı.
- **Denetim düzeltmeleri (2026-10-17, iyi olur maddeleri 12, 14):**
  - Tekrarlanan kod toplandı: tek transaction'da "kaydet + işlem geçmişine yaz" yardımcısı (`KaydetVeGecmiseYazAsync`, 11 kopya kaldırıldı), `IOturum.KullaniciId`, tek yaş hesabı (`Afetzede.YasHesapla`). Davranış değişmedi, 170 test geçiyor.
  - Test kapsamı ölçüldü (`tests/kapsam.runsettings`): satır %91,2, dal %76,7 (ayrıntı `docs/TESTING.md` → Kapsam).
- **Aşama 3d (P5, 2026-10-18):**
  - `Talep` durum makinesi entity'de (K-050): sınıflandırma ve yönlendirme, atama, işleme alma, tamamlama/iptal (sonuç zorunlu); sağlık talebine öncelik verilmez, "Sağlık personeli değerlendirecek" işaretlenir.
  - `TalepServisi`: kayıt masası/görevli talebi (çadır tek çadırdaysa kendiliğinden), sınıflandırma, atama (yalnız hedef rol veya Koordinatör), iş akışı, rol bazlı görünürlük ve filtreli liste, atanabilir görevliler (K-072).
  - `KioskServisi`: aile no + doğum yılıyla aile girişi (art arda hatalı girişte bekleme), kiosk talebi, ailenin talepleri, yayındaki duyurular (K-073).
  - `KurulumServisi` (ilk Koordinatör, yalnız hiç kullanıcı yokken), `OturumServisi` (BCrypt giriş, pasif hesap, giriş/çıkış kaydı, parola değiştirme), `KullaniciServisi` (ekle, güncelle/rol, parola yenile, pasif, kullanılmamışsa sil), `ParolaGuvenligi` (K-074).
  - `IslemGecmisiServisi`: tarih, kullanıcı, varlık, işlem türü ve metinle filtreli işlem geçmişi.
  - 207 test, tamamı başarılı; derleme 0 uyarı.
- **Aşama 4 (P6, 2026-10-20):**
  - `IYapayZekaServisi` (interface) + `OllamaServisi` (`HttpClient`, `/api/chat`, JSON çıktı modu, adres/model/zaman aşımı `appsettings.json`'dan); generic `YzSonucu<T>` ile hata türü ve anlaşılır mesaj (ulaşılamadı, zaman aşımı, model yok, sunucu hatası, okunamadı).
  - `YzCevapAyristirici` (saf): JSON doğrulama, Türkçe yazım farkları, sağlıkta önceliğin yok sayılması (K-051), "acil" kelimesinin temizlenmesi; `YzIstemleri`: tıbbi değerlendirme yapmayan sistem yönergeleri.
  - `Talep.YapayZekaOnerisiKaydet/YapayZekaOnerisiniOnayla`; `TalepServisi.YapayZekaOnerisiAlAsync/YapayZekaOnerisiniOnaylaAsync`: öneri ayrı alanlarda, son karar görevlide; sağlık önerisi doğrudan sağlık personeline; Ollama kapalıysa talep "Sınıflandırılmamış" kalır (K-077).
  - `GunlukOzetServisi`: Koordinatör için toplu durum (nüfus, doluluk, bekleme, stok uyarıları, talepler) + yapay zeka özeti; yapay zeka kapalıyken durum yine döner (K-078).
  - 276 test (63 yeni; sahte `HttpMessageHandler` ve sahte yapay zeka), tamamı başarılı; derleme 0 uyarı. Migration gerekmedi.
  - Gerçek Ollama denemesi: 3 model karşılaştırıldı, `llama3.1:8b` seçildi, zaman aşımı 180 sn, yönergeler iyileştirildi (K-079).
  - İnceleme düzeltmeleri (kullanıcı onayıyla): türsüz talepler (kiosk dahil) arka planda kendiliğinden yapay zekaya gider, sağlık talebi görevli beklemeden sağlık personeline düşer (K-080); `HttpClient`'ın 100 sn sınırı servis içinde kaldırıldı; yapay zeka hatalarının teknik ayrıntısı `ILogger` ile loglanıyor (K-078). 287 test, tamamı başarılı.
  - İncelemede bulunup kullanıcı kararıyla bekletilenler: yakın bulma, gönüllü/vardiya, duyuru yönetimi, yedek/geri yükleme, rapor verisi servisleri (DevExpress'ten önce yapılabilir); `SUNUM_NOTLARI.md`, ER/UML rapor malzemesi; REQ-022 ve REQ-240 durumlarının güncellenmesi.
- **Aşama 5 (P7, 2026-10-25):**
  - DevExpress 26.1.6 (`DevExpress.Win.Design`), WXI teması, Türkçe ortak metinler; bağımlılık kayıtları (`VeriErisiminiEkle`, `IsKatmaniniEkle`), Serilog → `ILogger` (K-078), genel hata yakalayıcıları.
  - Açılış: ayar kontrolü → bekleme formuyla veritabanı hazırlığı → arka plan talep sınıflandırıcısı (K-080) → ilk kurulum → giriş → ana ekran; "Oturumu kapat" girişe döner (K-081).
  - Ekranlar: 1 İlk kurulum, 2 Giriş, 3 Ana ekran (Ribbon, rol bazlı göstergeler: kişi, boş yatak, bekleme listesi, açık talepler, doluluk GaugeControl, talep ChartControl, stok uyarıları GridControl + AlertControl, Koordinatör için yapay zeka günlük özeti), Parola değiştir.
  - Business: `AnaEkranServisi` (rol iznine göre bölümler), `UygulamaBaslatici`, `DurumSayaclari` (günlük özetle ortak sayımlar), `ParolaGuvenligi.KuralAciklamasi`.
  - Girişte dağıtım yetkisi olan kullanıcı için önceki günlerin dağıtımları kapanır (K-047).
  - Kullanıcı geri bildirimi (2026-10-26): ana ekran 125% ölçekte sağa sola kayıyordu. Yerleşim öğelerine en küçük/en büyük boyut sınırları verildi; ekran tam ekranda ve küçültülmüş pencerede (1400×850) kaydırma çubuğu olmadan sığıyor.
  - 313 test (26 yeni), tamamı başarılı; derleme 0 uyarı. Uygulama gerçek olarak açılıp denendi (TESTING.md "Arayüz denemesi").
- **Aşama 6 / P8 (2026-10-26):**
  - Ekran 4 Aile ve kişi kayıt: yeni aile + üye listesi, sonradan gelen yakın, kişi düzenleme, mükerrer kontrol uyarıları, kamerayla fotoğraf (300×300), sağlık notu yetkiye göre, destek önceliği ve malzeme ihtiyaçları iki ayrı alanda, açıklamalı gerekçe ekle/kaldır/geri al, aileden ayırma, aileyi pasif yapma (K-082). Aile fişi Aşama 7'de.
  - Ekran 5 Kişi listesi ve arama: metin/durum/pasif filtresi, filtre satırı, seçili kişi özeti ve fotoğrafı, hareket geçmişi, durum değiştirme (yalnızca geçilebilir durumlar), pasif yapma, aileyi açma.
  - Ortak `IslemDiyalogu`, `FotografIslemleri`, `FormAcici.EkranAc`; Ribbon "Kayıt" sayfası; kamera metinleri Türkçe.
  - Business: `KayitServisi.GecilebilirDurumlar`, `Gosterim` (cinsiyet, hareket türü). 317 test, tamamı başarılı; derleme 0 uyarı. Uygulama açılıp senaryo 1, durum değiştirme ve aileden ayırma denendi (TESTING.md).
- **Aşama 6 / P9 (2026-10-27):**
  - Ekran 6 Çadır planı: renkli, tıklanabilir TileControl planı (bölge filtresi, lejant, toplam boş yatak), seçili çadırın özeti ve içindeki kişiler, seçilen kişileri açıklamayla başka çadıra taşıma, bekleme listesinden o çadıra önerilen aileyi yerleştirme; "Aile yerleştir" sekmesinde çadır bekleyen aileler, sistem önerisi ve görevli onayı, bekleme listesine alma; "Çadır ve bölge tanımları" sekmesinde ekle/güncelle/sil/pasif-aktif (K-083).
  - Ekran 7 Bekleme listesi: öncelik sırasıyla bekleyen aileler (gerekçe, bekleme süresi), yer açılan çadırlar ve önerilen aile, onayla yerleştirme, seçili aileye bir/iki çadırlık öneri, listeden çıkarma, listeye aile alma.
  - Ortak `YerlesimOneriPaneli` (iki ekranda aynı öneri/onay); Ekran 4'e "Çadıra yerleştir" (ana akış: kayıt → çadır); Ribbon "Çadır" sayfası.
  - Business: `CadirAtamasi.KisiIdler` ile kişi seçimi, bekleme listesinden çok çadırlı onay, `YerlesmemisAilelerAsync`, `CadirdakiKisilerAsync`, pasif bölgedeki çadıra yerleşim engeli, çadır durumlarının Türkçe metinleri. Ertelenen denetim maddesi 10 kapandı.
  - Arayüz denemesinde bulunan ve düzeltilen hata: `ImageComboBoxItem(metin, int)` sayıyı resim sırası sayıyordu (çadır/bölge seçimleri boş görünüyordu); değerler `object` olarak verildi.
  - 321 test (4 yeni), tamamı başarılı; derleme 0 uyarı. Uygulama açılıp plan, taşıma, öneri/onay, iki çadırda kişi seçimi, bekleme listesi ve tanımlar denendi (TESTING.md).
- **Aşama 6 / P10 (2026-10-27):**
  - Ekran 8 Ürün tanımları: ürün listesi (pasifleri gösterme), ad, kategori, birim, hesaplama türü, hak miktarı, tekrar alma süresi, kritik seviye; ayarın düz cümle özeti; ekle/güncelle/sil/pasif-aktif (kullanılmış ürün silinmez) (K-085).
  - Ekran 9 Stok girişi: parti no, miktar, SKT (isteğe bağlı, geçmiş tarih seçilemez), bağışçı, açıklama; aynı ekranda bağışçı kaydı (yeni bağışçı hemen seçili gelir) ve pasif yapma; son 30 günün girişleri.
  - Ekran 10 Stok durumu: ürün bazında depodaki / dağıtıma ayrılan / kullanılabilir / SKT geçmiş miktar ve kritik seviye (altındakiler kırmızı); partiler dağıtım (FEFO) sırasıyla, SKT renkleri; seçili partiye iade, hasar/fire, sayım; stok hareketleri filtresi ve hatalı hareketi açıklamayla geri alma; uyarılar (çift tıkla ürüne git), SKT'si geçenleri fireye düşme; iki stok tahmini, günlük miktarlar ve hesabın dönemi, "hesaplanamıyor".
  - Ribbon "Depo" sayfası (ürün tanımları ve stok durumu: Depo görme; stok girişi: Depo değiştirme).
  - Business: `StokHareketSatiri`'na parti SKT'si ve bağışçı adı; `Gosterim` (ürün kategorisi, hareket türü). 323 test (bir test genişletildi), tamamı başarılı; derleme 0 uyarı. Uygulama açılıp üç ekran denendi (TESTING.md).
- **Aşama 6 / P11 (2026-10-31):**
  - Ekran 11 Dağıtım: güne göre dağıtım listeleri; ürün için bugünün listesi (malzeme ihtiyacı olan aileler önde ve kalın), taslakta gerekçeli istisnayla aile ekleme ve satırı açıklamayla çıkarma; onay (FEFO ile ayırma), teslim alan üye seçimiyle teslim ve kısmi teslimat, seçili ailenin teslim geçmişi, kalan teslimi iptal, liste iptali, gün sonu (K-086).
  - Ekran 12 Talepler: durum/tür/"bana atananlar" filtreleri; talep girişi (aile, çadır, geldiği yer, açıklama, isteğe bağlı tür ve yardım önceliği; sağlıkta öncelik kapalı); yapay zeka önerisi ve onayı, elle sınıflandırma; atama/üstlenme, işleme alma, zorunlu sonuçla tamamlama ve iptal.
  - Ribbon: "Depo" sayfasına "Dağıtım" grubu, yeni "Talepler" sayfası (Dağıtım görme / Talep görme).
  - Business değişikliği yok; 323 test, tamamı başarılı; derleme 0 uyarı. Uygulama deneme veritabanıyla açılıp iki ekran uçtan uca denendi (TESTING.md). Ana akış (kayıt → çadır → ihtiyaç → stoktan teslim → takip) artık ekranlarıyla tamam.
- **Aşama 10 / P17 (2026-11-19 – 2026-12-04):**
  - Arayüz "Konsept 7" görünümüne geçirildi (K-095 – K-097): ortak `Gorunum` sınıfı, ana ekran (sol menü, gösterge kutucukları, doluluk göstergesi, stok grafiği, "Şimdi yapılacaklar", yapay zeka özeti), özet kutuları, durum noktaları, adım adım düğmeler, sade vardiya takvimi.
  - Proje raporu (`docs/rapor`, 73 sayfa): hocanın şablonu + Föy başlıkları; GANT, 18 UML diyagramı (sınıf, etkinlik, use-case, sıralama, etkileşim), 2 ER diyagramı, 18 ekran, 20 mesaj kutusu çıktısı, 5 PDF çıktısı, kod örnekleri, kurulum; 2026-12-22: 14 önemli tablonun yapısı, ayrıntılı yapay zeka bölümü (gerçek istek/cevap, model karşılaştırması) ve EF Core SQL örnekleri.
  - Kurulum: ClickOnce yayımlama profili (`ClickOnceProfile.pubxml`); `setup.exe` üretildi, bu bilgisayarda kurulup denendi.
  - Final denetim: REQUIREMENTS 142/142, 373 test başarılı, `FINAL_AUDIT.md`, `SUNUM_NOTLARI.md`, README güncellendi.
- **Aşama 9 / P16 (2026-11-09/10):** Kabul testi deneme veritabanıyla uçtan uca yapıldı (TESTING.md "Kabul testi"): ilk yönetici, 5 rol, 7 adımlı senaryonun tamamı, hatalı girişler, her rolle giriş, kiosk, Ollama'ya ulaşılamıyorken talep, 4 rapor (PDF/Excel), iki pencereyle eşzamanlı işlem. Bulunan 6 hata düzeltildi (K-093 hak sahibi sayısı + migration, K-094 arama, ana ekran yenileme, Türkçeleştirme, grafik ekseni, çakışmada ekran yenileme). 19 ekran görüntüsü `docs/ekran-goruntuleri/`. 373 test başarılı.
- **Aşama 8 / P15 (2026-11-02):**
  - Bağlantı kesintisi (K-090): her kayıt bir veritabanı işleminde; bağlantı onaydan önce koparsa "kaydedilmedi", onay sırasında koparsa "sonuç belirsiz, listeyi kontrol edin", okumada koparsa "okunamadı" mesajı (`BaglantiHatasi`, `BaglantiKesildiException`, `HataYonetimi`).
  - Yedekleme (K-091): `IYedeklemeServisi`; Ayarlar → Yedekleme sekmesi (yedek al, yedekten geri yükle, yedekleme geçmişi). Geri yüklemeden önce otomatik güvenlik yedeği, ardından şema güncelleme ve programın yeniden başlaması. Yedek klasörü `Uygulama:YedekKlasoru` ayarından (boşsa bulutla eşitlenmeyen kullanıcı klasörü).
  - Eşzamanlılık (K-092): çakışmada kayıt değiştiren 12 ekran güncel veriyle kendiliğinden yenilenir (`IYenilenebilirEkran`).
  - Test sırasında bulunan hata: art arda iki geri yüklemede güvenlik yedeğinin adı geri yüklenecek dosyayla aynı olabiliyordu (saniye çözünürlüğü); ad artık hiçbir mevcut dosyayla çakışmaz.
  - 373 test (12 yeni: gerçek bağlantı kopmasıyla 3 test, çadır çakışması, yedekleme), tamamı başarılı; derleme 0 uyarı. Yedek alma ve geri yükleme deneme veritabanıyla ekrandan denendi (TESTING.md).
- **Aşama 7 / P14 (2026-10-31):**
  - Business: `IRaporServisi` (dağıtım tutanağı, stok, nüfus, talep raporu; aile fişi), `IDuyuruServisi`, `IGerekceAyarServisi`; roller yetkileriyle okunur; modüllerin Türkçe adları (K-089). Şema değişmedi.
  - UI: `TabloRaporuBelgesi` ve `AileFisiBelgesi` (XtraReports, kodla); Ekran 16 Raporlar (önizleme, PDF/Excel, yazdır); Ekran 4'e aile fişi; Ekran 17 Ayarlar ve kullanıcılar (kullanıcılar, roller ve yetkiler, gerekçe ayarları, duyurular). Ribbon: "Ana sayfa → Yönetim".
  - 361 test (11 yeni), tamamı başarılı; derleme 0 uyarı. Deneme veritabanıyla Koordinatör ve ekrandan eklenen Depo sorumlusu hesabıyla denendi (TESTING.md).
- **Aşama 7 / P13 (2026-10-31):**
  - Business: `IGonulluServisi` (gönüllü CRUD ve pasif yapma, vardiya kuralları: süre, çakışma, bitmiş vardiya; görev olarak açık talep bağlama), `IOturumServisi.ParolaDogrulaAsync` (kiosktan görevli çıkışı) (K-088). Şema değişmedi.
  - Ekran 14 Gönüllüler (SchedulerControl haftalık vardiya planı) ve Ekran 15 Kiosk (tam ekran, TileControl menü ve duyurular, hareketsizlikte aile çıkışı, Ctrl+Shift+Q ile görevli parolasıyla çıkış). Kiosk hesabıyla girişte ana ekran yerine kiosk açılır. Ribbon: "Talepler → Gönüllü → Gönüllüler".
  - 350 test (12 yeni; P12'de yanlış test sınıfına giren işlem geçmişi testi doğru sınıfa taşındı), tamamı başarılı; derleme 0 uyarı. İki ekran deneme veritabanıyla denendi (TESTING.md).
- **Aşama 7 / P12 (2026-10-31):**
  - Business: `IYakinBulmaServisi` (başvuru, Türkçe karakter farkı yok sayılan tam kelime ad/soyad araması, yaş ±5 ve memleketle daraltma, olası eşleşme/kaldırma, görüşmeye dayalı doğrulama, sonuçla kapatma, adayın fotoğrafı); durum kuralları `YakinBulmaBasvurusu` varlığında; `KayitTurleri` (işlem geçmişinde Türkçe kayıt türü adları) (K-087). Şema değişmedi (migration yok).
  - Ekran 13 Yakın bulma ve Ekran 18 İşlem geçmişi; Ribbon: "Kayıt → Arama → Yakın bulma", "Ana sayfa → Denetim → İşlem geçmişi".
  - 338 test (15 yeni), tamamı başarılı; derleme 0 uyarı. Uygulama deneme veritabanıyla açılıp iki ekran denendi (TESTING.md).
- **Gereksinim denetimi (2026-10-27):** 74 madde; 72 tamam, 2 kısmen (P8–P9 commit'i bekliyor, README durum tablosu güncel değil). Kullanıcı kararı: kayıt görevlisinin rapor izni kaldırıldı (K-059, migration `KayitGorevlisiRaporIzniKaldirildi`); 321 test başarılı. Kullanıcı kararları (K-084): aileden ayrılan aile kaynak ailenin ayırma öncesi teslim geçmişini devralır; fotoğrafta mevcut DevExpress kamera penceresi korunur. 323 test başarılı. Denetimden açık soru kalmadı.
- **Ertelenen denetim maddeleri:** 10 → P9'da kapandı; 11 (büyük veri için sayfalama/son satır sorgusu) → gerekirse; 13 (demo verisi ayarı) → P15'te kapandı: demo verisi yalnızca boş veritabanına yüklenir, geri yüklenen veritabanına eklenmez (K-091).
- **Kullanıcı kararı (2026-10-19):** sağlık bilgisini sağlık personeli ve tüm görevliler görür; depo sorumlusu dışındakiler değiştirebilir; Kiosk göremez (K-075). Denetim maddesi 6 kapandı.
- **Kullanıcı kararı (2026-10-19):** pasif kişi/aile yeniden aktif yapılmaz (K-076). Denetim maddesi 7 kapandı. Aşama 6'da arayüz, pasif yapmadan önce onay soracak. Açık kullanıcı kararı kalmadı.

## Ortam
- .NET SDK 10.0.402 (ve 9.0.317) → hedef .NET 10.
- SQL Server LocalDB (`MSSQLLocalDB`) mevcut.
- DevExpress 26.1.6 (deneme sürümü; kurulum klasörü 2026-10-23 tarihli, 30 günlük deneme ~2026-11-22'de biter → sunum/teslim Aralık başında olduğundan lisans veya uzatma gerekir). 2026-10-27 kontrolü: derleme lisans uyarısı vermiyor.
- Ollama 0.40.6 kurulu; modeller: llama3.1:8b (seçilen), qwen2.5:7b, gemma2:9b, mistral:7b, phi3:medium, deepseek-r1:7b.

## Bilinen problemler
- Bu bilgisayarda `llama3.1:8b` ilk yüklemede günlük özet için 180 sn'yi aşabiliyor; uygulama bunu uyarıyla bildirir. Gerekirse `Ollama:ZamanAsimiSaniye` artırılabilir veya özet ikinci kez istenir (model bellekte kalır).
- Bu bilgisayarda talep sınıflandırma önerisi de modelin ilk yüklenişinde 180 sn'yi aşabildi (P11 denemesi); uygulama "Sınıflandırılmamış" bırakıp uyardı, arka plan sınıflandırıcısı model yüklendikten sonra öneriyi getirdi.
- Dağıtımda "teslim alan" listesinde bebekler de yer alır; ayrılan kişinin yakınlık alanı yeni ailede eski değerinde kalır (görevli düzeltir). Küçük, şartnameyi etkilemiyor.

## Test durumu
- 373 / 373 başarılı (bkz. `docs/TESTING.md`).

## Kalan gereksinimler
- Toplam 142 · IMPLEMENTED 142 · PARTIALLY 0 · NOT IMPLEMENTED 0 (bkz. REQUIREMENTS.md, FINAL_AUDIT.md).
