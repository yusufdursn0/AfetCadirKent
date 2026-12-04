# Test

## Strateji
| Tür | Kapsam | Veritabanı |
|---|---|---|
| Birim testi | Entity kuralları (doğrulama, kapasite, parti/ayırma, stok hareketi polimorfizmi, TC, Türkçe normalizasyon) ve saf iş kuralları (mükerrer kontrol, gerekçe, çadır önerisi, bekleme sırası, FEFO, hak, devretme, stok tahmini); yapay zeka cevap ayrıştırma ve `OllamaServisi` (sahte `HttpMessageHandler`) | Yok |
| Veritabanı (entegrasyon) testi | Demo verisi, numaralar, kısıtlar (TC tekilliği, kapasite, sağlık önceliği, tek açık dağıtım listesi), RowVersion çakışması, repository silme kuralları, Business servisleri (kayıt, gerekçe, çadır, bekleme, ürün, stok, dağıtım) | `AfetCadirKent_Test` (LocalDB) |
| Kabul testi | CLAUDE.md 9.2 senaryosu, elle | Geliştirme veritabanı |

- Veritabanı testleri `[Collection("Veritabani")]` ile sırayla çalışır. Test oturumu başında `AfetCadirKent_Test` silinir, migration ve demo verisiyle yeniden kurulur. Geliştirme veritabanına (`AfetCadirKent`) dokunulmaz.
- İlk kurulum testleri `AfetCadirKent_Test_Kurulum`, yedekleme testleri `AfetCadirKent_Test_Yedek` veritabanında çalışır. Geri yükleme veritabanını tek kullanıcıya alıp diğer bağlantıları kestiği için paylaşılan test veritabanında çalıştırılamaz. Yedek dosyaları geçici klasöre yazılır ve test sonunda silinir.
- Bağlantı kopması testleri kopmayı gerçekten oluşturur: EF komut/işlem yakalayıcısı, kayıt ya da onay anında oturumu ayrı bir bağlantıdan `KILL` ile sonlandırır (bağlantı havuzu kapalı).
- Kısıt testleri (`VeritabaniKisitTestleri`) transaction içinde çalışır ve geri alınır; çadır eşzamanlılık testi kendi kayıtlarını `finally` içinde temizler.
- **Servis testleri verilerini test veritabanında kalıcı bırakır** (servisler kendi transaction'larını yönetir). Bu yüzden her test kendi verisini benzersiz adlarla oluşturur ve yalnızca kendi kayıtları üzerinde doğrulama yapar; demo verisi testleri demo kayıtlarını ayrıca süzer (bkz. aşağıdaki notlar). Test sırasına bağımlı doğrulama yazılmaz.

## Çalıştırma
```
dotnet test
```
Gereksinim: SQL Server LocalDB (`sqllocaldb info` → `MSSQLLocalDB`). Farklı sunucu için `AFETCADIRKENT_TEST_SUNUCU` ortam değişkeni.

## Kapsam
```
dotnet test --settings tests/kapsam.runsettings --collect:"XPlat Code Coverage"
```
Sonuç `tests/AfetCadirKent.Tests/TestResults/<guid>/coverage.cobertura.xml` dosyasına yazılır (git'e girmez). Ölçüme Entities, DataAccess ve Business katmanları girer; EF Core'un ürettiği migration kodu ve test projesi hariçtir. UI katmanı henüz ekran içermediği için ölçülmez. Async metotların gövdesi derleyicinin ürettiği sınıflarda bulunduğundan `CompilerGenerated` dışlanmaz; aynı kaynak satırı bir kez sayılır.

**2026-10-17 (170 test):**

| Katman | Satır | Dal (branch) |
|---|---|---|
| **Toplam** | **%91,2** (3120/3421) | **%76,7** (719/937) |
| Entities | %82,1 | %79,2 |
| DataAccess | %95,5 | %87,5 |
| Business | %92,5 | %74,8 |
| ↳ Gerekçeler | %98,7 | %88,5 |
| ↳ Depo yönetimi | %95,2 | %77,2 |
| ↳ Dağıtım yönetimi | %93,1 | %71,8 |
| ↳ Çadır yönetimi | %91,9 | %66,9 |
| ↳ Kayıt | %87,6 | %79,6 |
| ↳ Ortak | %85,0 | %71,0 |

En düşük kapsamlı dosyalar ve nedeni:
- `Talep.cs` (%16), `Gonullu.cs` (%44), `Sistem.cs` (%55: duyuru, vardiya): servisleri sonraki aşamalarda (P5, Aşama 7) yazılacak; şimdilik yalnızca demo verisi ve kısıt testleri dokunuyor.
- `TasarimZamaniContextFabrikasi.cs` (%0): yalnızca `dotnet ef` komutlarında çalışır, uygulama ve testler kullanmaz.
- `ServisYardimcilari.cs` (%77): ekrandaki Türkçe metin karşılıklarının (`Gosterim`) bir kısmı henüz hiçbir akışta gösterilmiyor.

## Durum
| Tarih | Toplam | Başarılı | Başarısız |
|---|---|---|---|
| 2026-10-16 (Aşama 2) | 52 | 52 | 0 |
| 2026-10-16 (Aşama 3a / P2) | 103 | 103 | 0 |
| 2026-10-16 (Aşama 3b / P3) | 124 | 124 | 0 |
| 2026-10-17 (Aşama 3c / P4) | 156 | 156 | 0 |
| 2026-10-17 (denetim düzeltmeleri, kritik) | 165 | 165 | 0 |
| 2026-10-17 (denetim düzeltmeleri, önemli) | 170 | 170 | 0 |
| 2026-10-18 (Aşama 3d / P5) | 207 | 207 | 0 |
| 2026-10-19 (sağlık bilgisi izni, K-075) | 213 | 213 | 0 |
| 2026-10-20 (Aşama 4 / P6, yapay zeka) | 276 | 276 | 0 |
| 2026-10-20 (inceleme düzeltmeleri: otomatik sınıflandırma, zaman aşımı, loglama) | 287 | 287 | 0 |
| 2026-10-25 (Aşama 5 / P7: ana ekran servisi, bağımlılık kayıtları) | 313 | 313 | 0 |
| 2026-10-26 (Aşama 6 / P8: ekranda sunulan durum geçişleri) | 317 | 317 | 0 |
| 2026-10-27 (Aşama 6 / P9: yerleşimde kişi seçimi, bekleme listesinden iki çadıra, pasif bölge) | 321 | 321 | 0 |
| 2026-10-27 (denetim kararları: rapor izni, aileden ayırmada dağıtım geçmişi K-084) | 323 | 323 | 0 |
| 2026-10-27 (Aşama 6 / P10: stok hareketinde parti SKT'si ve bağışçı; mevcut test genişletildi) | 323 | 323 | 0 |
| 2026-10-31 (Aşama 6 / P11: dağıtım ve talepler ekranları; Business değişmedi) | 323 | 323 | 0 |
| 2026-10-31 (Aşama 7 / P12: yakın bulma servisi ve kuralları, işlem geçmişi kayıt türü adları) | 338 | 338 | 0 |
| 2026-10-31 (Aşama 7 / P13: gönüllü ve vardiya kuralları, parola doğrulama, servis kayıtları) | 350 | 350 | 0 |
| 2026-10-31 (Aşama 7 / P14: duyurular, gerekçe ayarları, raporlar ve rapor izinleri, aile fişi) | 361 | 361 | 0 |
| 2026-11-02 (Aşama 8 / P15: bağlantı kesintisi, çadır çakışması, yedek alma ve geri yükleme) | 373 | 373 | 0 |
| 2026-12-04 (Aşama 10 / P17: yeni arayüz sonrası final denetim) | 373 | 373 | 0 |
| 2026-11-10 (Aşama 9 / P16: kabul testi düzeltmeleri; tutanakta hak sahibi sayısı) | 373 | 373 | 0 |

## Kapsanan kurallar (C 9.1 listesine göre)
| Kural | Test sınıfı |
|---|---|
| Mükerrer kayıt ve Türkçe normalizasyon | `MukerrerKontrolTestleri`, `TurkceMetinTestleri`, `KayitServisiTestleri` |
| Gerekçe → destek önceliği ve malzeme ihtiyacı | `GerekceKuralTestleri`, `KayitServisiTestleri.DemoAilesiIcinIkiAyriBilgiGosterilir` |
| Yetki kontrolleri | `OturumTestleri`, `KayitServisiTestleri.YetkisizRolKayitYapamaz`, refakatsiz çocuk ve sağlık notu testleri |
| Silme / pasife alma | `RepositoryTestleri`, `KayitServisiTestleri.KisiPasifYapilir…` |
| Çadır kapasitesi (entity + DB + eşzamanlı yerleştirme) | `CadirTestleri`, `VeritabaniKisitTestleri`, `CadirServisiTestleri.AyniCadiraEsZamanliYerlestirmedeYalnizcaBiriBasarili` |
| Çadır öneri sırası | `CadirOneriMotoruTestleri`, `CadirServisiTestleri` |
| Bekleme listesi sıralaması ve önerisi | `BeklemeSiralamasiTestleri`, `BeklemeListesiServisiTestleri` |
| İki çadırlı yerleşimde görevlinin kişi seçimi; bekleme listesinden iki çadıra | `CadirServisiTestleri.IkiCadiraYerlesimdeGorevliKisileriSecebilir`, `BeklemeListesiServisiTestleri.TekCadiraSigmayanBekleyenAileIkiCadiraYerlestirilir` |
| Pasif bölgedeki çadıra yerleşilemez; çadır bekleyen aileler | `CadirServisiTestleri.PasifBolgedekiCadiraYerlesilemez_PlandaKullanilamazGorunur`, `CadirServisiTestleri.YerlesmemisAilelerListelenir_YerlesinceListedenCikar` |
| Parti, ayırma, SKT | `PartiVeStokHareketiTestleri`, `DepoKuralTestleri` |
| FEFO parti seçimi ve SKT'si geçmiş partinin dışlanması | `DepoKuralTestleri.Fefo_*`, `DepoServisTestleri.SktGecenParti_…`, `DagitimServisiTestleri.Onay_FefoIle…` |
| Ayırma / teslim / iptal stok hesapları | `DepoKuralTestleri.Ayirma_*`, `DagitimServisiTestleri.MalzemeIhtiyaciOlanAileOnde_…` (onay → ayrılan, teslim → fiziksel düşer, teslim iptali ve gün sonu → stoğa döner), `YetersizStoktaOnayYapilmaz_…` |
| Hak hesabı (kişi / aile / bebek başı; hastanedeki üye) | `DepoKuralTestleri.Hak_*`, `DagitimServisiTestleri.HastanedekiUyeninHakkiAiledeKalir_…` |
| Aileden ayrılan ailenin dağıtım geçmişini devralması (K-084) | `DagitimServisiTestleri.AiledenAyrilanAile_KaynakAileninTeslimGecmisiniDevralir_SureDolmadanYeniHakAlmaz`, `DagitimServisiTestleri.AyirmadanOnceHazirlananAcikSatirAyrilanlarinPayiniIcerir_YeniAileAyniUrundeListeyeEklenemez` |
| Tekrar alma süresi ve istisna | `DepoKuralTestleri.TekrarAlmaSuresi_…`, `DagitimServisiTestleri.TekrarAlmaSuresi_KismiTeslimDevreder_IstisnaGerekceyleYapilir` |
| Kısmi teslimat (bekleyen hak, devretme) | `DepoKuralTestleri.KismiTeslim_…`, `DepoKuralTestleri.Devretme_TeslimOnceDevredeneSayilir` (6 durum), `DepoKuralTestleri.HakAta_…`, `DagitimServisiTestleri.DevredenHak_AileGelmeseDeKaybolmaz_TeslimiTekrarAlmaSuresiniKaydirmaz` |
| Yeni üründe gerekçe ↔ ürün eşleşmesi (kategori) | `DepoServisTestleri.YeniUrundeGerekceEslesmeleriKategoridenKurulur_…`, `DagitimServisiTestleri.MalzemeIhtiyaciOlanAileOnde_…` (elle eşleşme olmadan) |
| Refakatsiz çocuk gizliliği (tüm servisler) | `RefakatsizGizlilikTestleri`, `KayitServisiTestleri.RefakatsizCocuguYalnizcaKoordinatorGorur`, `DagitimServisiTestleri.RefakatsizCocukAilesi_…` |
| Metin uzunlukları ve veritabanı uzunluk hatası | `KayitServisiTestleri.UzunMetinler_…`, `KayitServisiTestleri.VeritabaniUzunlukHatasiAnlasilirMesajaCevrilir` |
| Ürün başına tek açık liste (yarış durumu) | `DagitimServisiTestleri.BirUrundeIkinciAcikListeVeritabanindaEngellenir` |
| Dağıtım listesi sıralaması (malzeme ihtiyacı önde) | `DagitimServisiTestleri.MalzemeIhtiyaciOlanAileOnde_…` |
| Stok tahmini ve "hesaplanamıyor" | `DepoKuralTestleri.Tahmin_*`, `DepoServisTestleri.Tahmin_…` |
| Stok hareketleri (iade, hasar, sayım farkı, pasif yapma / geri alma) | `DepoKuralTestleri.HareketGeriAlma_…`, `DepoServisTestleri` |
| Stokta eşzamanlılık (RowVersion) | `DepoServisTestleri.AyniStokEsZamanliIkiKisiyeAyrilamaz_…` |
| Çadırda eşzamanlılık (RowVersion, anlaşılır mesaj) | `BaglantiVeEszamanlilikTestleri.AyniCadirEsZamanliIkiAileyeVerilemez_IkinciyeAnlasilirMesaj` |
| Bağlantı kesintisi: kaydedilmedi / sonuç belirsiz | `BaglantiVeEszamanlilikTestleri` (ulaşılamayan sunucu, kayıt sırasında kopma → veri yazılmaz, onay sırasında kopma → belirsiz) |
| Yedek alma, doğrulama, geri yükleme, güvenlik yedeği, geçersiz dosya, yetki | `YedeklemeServisiTestleri` |
| Sağlık talebinin öncelik almaması (DB kısıtı) | `VeritabaniKisitTestleri.SaglikTalebineYardimOnceligiVerilemez` |
| Talep durum geçişleri ve zorunlu sonuç | `TalepVeParolaKuralTestleri.Akis_…`, `GecersizGecisler_Reddedilir`, `Iptal_…`, `TalepServisiTestleri.Senaryo4_…`, `Iptal_AcanGorevliYeniTalebiniIptalEder_…` |
| Talep yönlendirme ve atama | `TalepVeParolaKuralTestleri.Yonlendirme_TureGoreHedefRol`, `YenidenSiniflandirma_…`, `TalepServisiTestleri.Atama_…` |
| Sağlık talebinin öncelik almaması (servis) | `TalepVeParolaKuralTestleri.SaglikTalebi_…`, `TalepServisiTestleri.Senaryo5_CocukAtesleniyor_…` |
| Talep görünürlüğü (saha görevlisi yalnız kendine atanan, refakatsiz) | `TalepServisiTestleri.Senaryo4_…`, `RefakatsizCocukAilesininTalebi_YalnizKoordinatoreGorunur` |
| Kiosk girişi, talebi, duyurular | `KioskServisiTestleri` |
| İlk kurulum, giriş, parola (BCrypt) | `KurulumTestleri`, `KullaniciVeOturumTestleri`, `TalepVeParolaKuralTestleri.ParolaKurali_…`, `Bcrypt_…` |
| Kullanıcı silme / pasif, son Koordinatör | `KullaniciVeOturumTestleri.Silme_…`, `AcikTalebiOlanGorevliPasifYapilamaz_…`, `KurulumTestleri` |
| İşlem geçmişi listeleme | `KullaniciVeOturumTestleri.IslemGecmisi_YalnizKoordinatorGorur_Filtrelenir` |

Çadır servis testleri her test için benzersiz kodlu ayrı bir test bölgesi ve çadırlar oluşturur.

Servis testleri kendi oluşturdukları ailelerle (benzersiz soyad) çalışır; demo verisi testleri yalnızca demo ailelerini sayar.

Depo ve dağıtım testleri kendi ürünlerini (`TestUrun…` önekli, benzersiz ad) ve partilerini oluşturur; demo verisi testleri bu ürünleri ve testlerin eklediği kullanıcıları saymaz. Tekrar alma süresi testleri `SabitZaman` ile ileri tarihli liste hazırlar ve test sonunda o tarihte gün sonu yaparak listeleri kapatır. Stok tutarlılığı testi yalnızca aktif hareketleri toplar (pasif yapılan hareketin etkisi geri alınmıştır).
| Talep durum geçişleri, zorunlu sonuç, sağlık talebinin öncelik almaması | `TalepVeParolaKuralTestleri`, `TalepServisiTestleri`, `YapayZekaKuralTestleri.SaglikOnerisi_*` |
| Yapay zeka cevabı okunamazsa / Ollama kapalıysa "Sınıflandırılmamış" | `YapayZekaKuralTestleri.OkunamayanCevap_NullDoner`, `OllamaServisiTestleri` (bağlantı hatası, zaman aşımı, 404, 500, bozuk gövde), `YapayZekaServisTestleri.OllamaKapali_TalepSiniflandirilmamisKalir_GorevliElleDevamEder` |
| Yapay zeka önerisi → görevli onayı (son karar görevlide) | `YapayZekaKuralTestleri.YapayZekaOnerisi_*`, `YapayZekaServisTestleri.Senaryo4_*`, `GorevliFarkliKararVerirse_KendiKarariGecerli` |
| Ollama isteği (`/api/chat`, JSON modu, model adı) ve "acil" kelimesinin temizlenmesi | `OllamaServisiTestleri.Siniflandirma_*`, `YapayZekaKuralTestleri.AcilKelimesi_EkranaCikmaz` |
| Günlük özet (toplu sayılar, yalnızca Koordinatör, Ollama kapalıyken durum) | `YapayZekaServisTestleri.GunlukDurum_*`, `GunlukOzet_*` |
| Türsüz talebin kendiliğinden yapay zekaya gitmesi (kiosk dahil), sistem adına kayıt, eşzamanlı görevli kararı | `OtomatikSiniflandiriciTestleri`, `KioskServisiTestleri.TalepBirak_*` |
| `HttpClient` zaman aşımı ve hataların loglanması | `OllamaServisiTestleri.HttpClientinVarsayilanSuresi*`, `HataninTeknikAyrintisiLogaYazilir_*`, `OkunamayanCevap_ModelinYazdigiMetinLogaYazilir` |
| Ana ekran göstergelerinin rol iznine göre gösterilmesi (Koordinatör, kayıt, depo, saha, sağlık, kiosk) | `AnaEkranServisiTestleri` |
| Bağımlılık kayıtları (tüm servisler çözülür, oturum tek, giriş → servisler aynı oturumu görür) | `ServisKayitlariTestleri` |

## Arayüz denemesi (P7, elle)
Arayüz otomatik testlerle değil, gerçek uygulama açılarak denenir. 2026-10-25'te ayrı bir deneme veritabanıyla (`AfetCadirKent_UiDeneme`, deneme sonunda silindi) doğrulananlar:
- Boş veritabanında açılış: migration + demo verisi, "İlk yönetici hesabını oluştur" ekranı.
- Eşleşmeyen parola → "Parola ve parola tekrarı aynı değil." uyarısı; doğru bilgilerle Koordinatör hesabı oluştu.
- Hatalı parola → "Kullanıcı adı veya parola hatalı."; doğru parolayla ana ekran açıldı.
- Ana ekran: 56 kişi / 20 aile, 124 boş yatak (kapasite 176), %29,5 doluluk, 1 bekleyen aile, stok uyarıları (kritik mama ve giyim, SKT'si yaklaşan/geçen partiler), stok uyarısı bildirimi (AlertControl).
- Yapay zeka günlük özeti: Ollama modeli ilk yüklenirken 180 sn içinde cevap gelmedi; uygulama sade uyarı verdi, göstergeler etkilenmedi (REQ-134 davranışı).
- "Oturumu kapat" → onay → giriş ekranı → yeniden giriş → pencereyi kapatma; giriş, başarısız giriş, çıkış ve ilk kurulum işlem geçmişine yazıldı.

## Arayüz denemesi (P8, elle)
2026-10-26'da ayrı deneme veritabanıyla (`AfetCadirKent_UiDeneme`, deneme sonunda silindi) doğrulananlar:
- Ribbon "Kayıt" sayfası: "Aile ve kişi kayıt" ve "Kişi listesi ve arama" ekranları açıldı.
- Senaryo 1: hamile anne (sağlık notuyla) ve 1 yaşında bebek listeye eklendi, aile adı kendiliğinden "Kaya Ailesi" önerildi; kayıtta A-000021 ve kişi numaraları verildi. Ekranda iki ayrı alan: "Destek önceliği: Yüksek (0–2 yaş bebek var, hamile birey var)" ve "Malzeme ihtiyaçları: Battaniye ✔ · Bebek bezi ✔ · Bebek maması ✔ …".
- Kişi listesi: "kaya" araması 4 kişi buldu; seçili kişinin bilgisi, sağlık notu ve hareket geçmişi göründü. Durum değiştirme yalnızca geçilebilir durumları sundu; "Hastanede" seçilince hareket geçmişine "Hastaneye sevk" yazıldı. "Aileyi aç" doğru aileyi açtı.
- Aileden ayırma: gerekçe boşken "Ayırma gerekçesi yazılmadan işlem yapılamaz." uyarısı; gerekçeyle A-000022 oluştu, eski ailenin gerekçeleri yeniden hesaplandı (bebek gerekçesi ve mama/bez ihtiyacı kalktı).
- Ekranlar 125% ölçekte kaydırma çubuğu olmadan sığdı.
- Denenmeyenler: kamera (bu bilgisayarda kamera ile otomatik deneme yapılmadı; kamera yoksa DevExpress "Kamera bulunamadı" der), gerekçe ekle/kaldır ve mükerrer uyarısı ekranları (iş kuralları otomatik testlerle doğrulanır).

## Arayüz denemesi (P9, elle)
2026-10-27'de ayrı deneme veritabanıyla (`AfetCadirKent_UiDeneme`, deneme sonunda silindi) doğrulananlar:
- Ribbon "Çadır" sayfası: "Çadır planı" ve "Bekleme listesi" ekranları açıldı.
- Çadır planı: 30 demo çadırı bölge gruplarında renkli göründü (boş yeşil, kısmen dolu sarı, dolu kırmızı); çadıra tıklanınca özet ve içindeki kişiler, üzerine gelince aileler göründü.
- Öneri ve onay: bekleme listesindeki 4 kişilik aileye "A1-01 (4 kişi)" ilk öneri oldu; onay penceresi kişileri ve çadırı gösterdi, onayla A1-01 dolu (kırmızı) oldu, boş yatak 124 → 120, aile bekleme listesinden çıktı.
- Taşıma: açıklama boşken "Açıklama yazılmadan işlem yapılamaz." uyarısı; açıklamayla seçilen kişi A1-01'den A1-02'ye taşındı (3/4 ve 1/4).
- Tanımlar: "D" bölgesi ve D1-01 çadırı eklendi; kullanılmış çadırı silme "Bu kayıt kullanıldığı için silinemez, pasif yapabilirsiniz."; dolu çadırı pasif yapma "A1-01 çadırında 3 kişi var. Önce kişileri başka çadıra taşıyın." uyarısı verdi.
- Ana akış: Ekran 4'te kaydedilen 2 kişilik aile için "Çadıra yerleştir" Ekran 6'yı aileyle açtı ve öneriyi getirdi; "Bekleme listesine al" ile aile listeye alındı.
- Bekleme listesi: aile listede ve "yer açılan çadırlar"da önerilen aile olarak göründü; "Önerilen aileyi bu çadıra yerleştir" onayıyla aile A1-02'ye yerleşti ve listeden çıktı; boş liste metinleri göründü.
- İki çadır ve kişi seçimi: 10 kişilik aileye "C1-05 (6 kişi) + C1-04 (4 kişi)" önerildi. Bir kişinin çadırı değiştirilince "C1-05 çadırına 6 kişi yerleşmeli; şu an 5 kişi seçili" uyarısı; iki kişi yer değiştirince onay penceresi kişileri çadır çadır listeledi ve yerleşim seçime göre yapıldı (C1-04'te seçilen 4 kişi).
- Denemede bulunan hata düzeltildi: çadır ve bölge seçim kutularında değerler boş görünüyordu (`ImageComboBoxItem(metin, int)` sayıyı resim sırası sayıyor); değerler `object` olarak verildi.
- Denenmeyenler: rol bazlı salt okunur görünüm (yetki kuralları otomatik testlerde; Ribbon kuralları P7/P8'deki gibi), "Listeden çıkar" ve "Aileyi listeye al" diyalogları (servis kuralları `BeklemeListesiServisiTestleri`'nde).

## Arayüz denemesi (P10, elle)
2026-10-27'de ayrı deneme veritabanıyla (`AfetCadirKent_UiDeneme`, deneme sonunda silindi) doğrulananlar:
- Ribbon "Depo" sayfası: "Ürün tanımları", "Stok girişi" ve "Stok durumu" ekranları açıldı.
- Ürün tanımları: 10 demo ürün ve ayarları (ör. Su: kişi başı 3 lt, 1 gün, kritik 500) doğru listelendi; ayar özeti "Her aileye: kişi başı 2 adet, 7 günde bir" anlık güncellendi. Yeni ürün eklendi ve seçili geldi; kullanılmış ürünü (Su) silme "Bu kayıt kullanıldığı için silinemez, pasif yapabilirsiniz." uyarısı verdi.
- Stok girişi: "Bağışçılar" bölümünden yeni bağışçı eklendi ve stok girişinde kendiliğinden seçildi; bebek maması için parti P-DENEME-1, 40 adet, SKT 15.03.2027 kaydedildi ve son girişler listesinin en üstünde bağışçı ve SKT ile göründü. Parti numarası boşken "Parti numarası boş bırakılamaz." uyarısı.
- Stok durumu: bebek maması 25 → 65 (kritik seviye 30'un üstüne çıktı, kırmızıdan "Yeterli"ye döndü); partiler dağıtım sırasıyla (SKT 01.11.2026 olan 1., yeni parti 2.), SKT'si yaklaşan turuncu. Yeni partiye 5 adet hasar/fire onayla düşüldü (65 → 60, parti 40 → 35), seçim korundu.
- Stok hareketleri: hasar ve giriş en üstte; hasar açıklamayla geri alındı, silinmedi ("Geri alındı"), stok 65'e döndü; geri alınan satırda düğme kapandı.
- Uyarılar ve tahmin: 5 uyarı (kritik seviye, SKT yaklaşıyor, SKT geçti); "SKT'si geçen partileri hasar/fire olarak düş" 1 partiyi düştü, uyarı kalktı ve düğme kapandı. Uyarıya çift tıklayınca ürün ve partisi stok sekmesinde açıldı. Tahminde dağıtımı olmayan ürünlerde "hesaplanamıyor", ekmekte iki tahmin (tüketime göre 7,7 gün, hakka göre 5,1 gün) ve dönem "25.10.2026 – 27.10.2026 (3 gün)" göründü.
- Denemede bulunan ve düzeltilen: ürün tanımları ekranının üst bilgi metni sığmıyordu, kısaltıldı.
- Denenmeyenler: iade ve sayım (aynı düğmeyle yapılır; servis kuralları `DepoServisTestleri.IadeHasarVeSayimFarki_…`), salt okunur görünüm (Depo görme olup değiştirme izni olmayan rol yetki matrisinde yok).

## Arayüz denemesi (P11, elle)
2026-10-31'de ayrı deneme veritabanıyla (`AfetCadirKent_UiDeneme`, deneme sonunda silindi), Koordinatör hesabıyla doğrulananlar:
- Ribbon: "Depo" sayfasında "Dağıtım", yeni "Talepler" sayfasında "Talepler" ekranı açıldı.
- Dağıtım (bebek maması): "Liste oluştur" 5 bebekli aileyle taslak liste hazırladı, hepsi "Malzeme ihtiyacı ✔" ile kalın ve önde. Eklenebilir aile yokken "Aile ekle" bunu bildirdi. Onayda 5 adet ayrıldı. Teslim alan seçilmeden teslim "Teslim alan aile üyesini seçin." uyarısı verdi. Yılmaz ailesine 0,5 adet kısmi teslim yapıldı: "Kalan 0,5 adet bekleyen hak olarak kaldı"; teslim geçmişinde zaman, miktar, en yakın SKT'li parti (P-261027-04), teslim eden ve teslim alan göründü; teslim olan listede "Listeyi iptal et" kapandı. "Kalan teslimi iptal et" açıklamayla ayırmayı kaldırdı (ayrılan 0,5 → 0). Çelik ailesine tam teslim yapıldı.
- Gün sonu: onaydan sonra "Kapanan liste: 1, iptal edilen taslak: 0, stoğa dönen ayrılmış miktar: 3". Aynı gün yeni mama listesi 4 aileyle (Yılmaz'ın 0,5 bekleyen hakkı dahil, Çelik hariç) hazırlandı. "Aile ekle" Çelik'i "istisna gerekir, sonraki hak 03.11.2026" ile sundu; gerekçesiz eklemeyi engelledi, gerekçeyle ekledi. Satır açıklamayla çıkarıldı ve gri kaldı. Taslak liste açıklamayla iptal edildi.
- Talepler: aile seçilip türsüz talep girildi; çadır (C1-02) kendiliğinden yazıldı ve talep "Sınıflandırılmamış" açıldı. İlk "Yapay zekadan öneri al" denemesinde model ilk kez yüklendiği için 180 sn'de cevap gelmedi; ekran uyardı ve talep "Sınıflandırılmamış" kaldı (şartname M10 hata davranışı). Model yüklendikten sonra öneri geldi (Çadır/arıza, yardım önceliği Yüksek, gerekçe); "Öneriyi onayla" ile talep saha görevlisine yönlendirildi. Atama → işleme alma yapıldı; sonuçsuz tamamlama "Sonuç yazılmadan talep tamamlanamaz." uyarısı verdi, sonuçla tamamlandı ve açık talepler listesinden düştü.
- Sağlık talebi ("Çocuğumuz geceden beri ateşleniyor", tür Sağlık): yardım önceliği kutusu kapandı; talep "Sağlık personeli değerlendirecek" olarak sağlık personeline yönlendirildi. Sonuç yazılarak iptal edildi, "(tümü)" filtresinde gri ve sonucuyla göründü.
- Denemede bulunan ve düzeltilenler: uzun açıklama ve ayrıntı yazıları tek satırda kesiliyordu (sarmalı etiket); talep ayrıntısında "Ç" harfi "#199;" görünüyordu (HTML kaçışı, K-086); seçim yokken sonuç kutusunda eski yazı kalıyordu; dar sütunlar (BestFit); istisna gerekçesi unutulunca diyalog seçimle yeniden açılıyor; Ribbon grup adı kısaltıldı.
- Denenmeyenler: Koordinatör dışındaki roller (kullanıcı ekleme ekranı Ekran 17 ile gelecek; atama/üstlenme ve görünürlük kuralları `TalepServisiTestleri`'nde), refakatsiz çocuk ailesinin teslimi (`DagitimServisiTestleri`).

## Arayüz denemesi (P12, elle)
2026-10-31'de ayrı deneme veritabanıyla (`AfetCadirKent_UiDeneme`, deneme sonunda silindi), Koordinatör hesabıyla doğrulananlar:
- Ribbon: "Kayıt" sayfasında "Yakın bulma", "Ana sayfa" sayfasında "İşlem geçmişi" açıldı.
- Yakın bulma: başvuran "Fatma Arayan" (telefonuyla), aranan "ayse" "yilmaz" (Türkçe karaktersiz, küçük harf) başvurusu kaydedildi ve arama kendiliğinden yapıldı. "K-000002 Ayşe Yılmaz" bulundu (yaş, cinsiyet, memleket, durum; çadır ve telefon yok). "Olası eşleşme olarak işaretle" onayla durumu değiştirdi. Görüşme kutusu işaretlenmeden doğrulama "Fotoğraf benzerliği tek başına doğrulama sayılmaz…" uyarısıyla engellendi; açıklama ve kutuyla "Doğrulandı" oldu. Sonuç yazılıp kapatıldı; "Kapanan başvuruları da göster" ile sonuç ve doğrulama açıklamasıyla göründü.
- İşlem geçmişi: ilk kurulum, giriş ve dört yakın bulma adımı (açıldı, olası eşleşme, doğrulandı, kapandı) zaman, kullanıcı, işlem, Türkçe kayıt türü ve açıklamayla listelendi. Kayıt türü "Kullanıcı" filtresi yalnızca kurulum ve giriş kayıtlarını getirdi.
- Denemede bulunan ve düzeltilenler: Ribbon grup adı ("Yakın bulma" kesiliyordu → "Arama"); kapalı başvuruda aday tablosundaki yanıltıcı "kişi bulunamadı" yazısı.
- Denenmeyenler: yaş/memleket daraltması ve refakatsiz çocuk gizliliği ekranda denenmedi (`YakinBulmaServisiTestleri`); fotoğraflı aday (deneme veritabanında fotoğraf yok; fotoğraf alanı "Fotoğraf yok" gösterdi).

## Arayüz denemesi (P13, elle)
2026-10-31'de ayrı deneme veritabanıyla (`AfetCadirKent_UiDeneme`, deneme sonunda silindi) doğrulananlar:
- Gönüllüler (Koordinatör): "Talepler → Gönüllüler" açıldı. "Mert Kaya, Arama kurtarma" eklendi. Yarın 08:00–12:00 için "B bölgesinde çadır kurulumu" vardiyası kaydedildi ve takvimde (saat cetvelli tam hafta) göründü. Aynı saate ikinci vardiya "…başka vardiya var; vardiyalar çakışamaz." uyarısıyla engellendi. Vardiyası olan gönüllüyü silme "Bu kayıt kullanıldığı için silinemez, pasif yapabilirsiniz." dedi. "Sonraki hafta" vardiyaları yeniden okudu (0 vardiya). Boş saate çift tıklama o aralığı ve seçili gönüllüyü yeni vardiya alanlarına getirdi.
- Kiosk: deneme veritabanına doğrudan eklenen Kiosk rolündeki hesapla girişte ana ekran yerine çerçevesiz tam ekran kiosk açıldı; iki duyuru kutucuk olarak göründü. Yanlış doğum yılı ekranda "Aile numarası veya doğum yılı hatalı…" mesajı verdi. "A-000001" (küçük harfle de) ve doğru yılla giriş yapıldı. Talep gönderildi ("Talebiniz alındı (No: 1)") ve "Taleplerim"de "Yeni" durumuyla listelendi. Alt+F4 kiosku kapatmadı. Ctrl+Shift+Q ile açılan parola kutusunda (gizli yazı) hatalı parola "Parola hatalı." dedi; doğru parolayla uygulama giriş ekranına döndü.
- Denemede bulunan ve düzeltilenler: takvimde saat cetveli yoktu (kodla eklenen takvimde cetvel boş geliyor); Gönüllüler penceresi ekrana sığmıyordu; takvimin kendi okları vardiyaları yenilemiyordu; kioskta büyük yazıda etiketler kutuların üstüne biniyordu, talep sütunu dardı ve kutucuk yazısı kesiliyordu.
- Denenmeyenler: 120 saniyelik hareketsizlikte aile çıkışı (zamanlayıcıyla çalışır, elle beklenmedi); talebe bağlı görev ataması ve pasif yapma ekranda denenmedi (`GonulluServisiTestleri`).

## Arayüz denemesi (P14, elle)
2026-10-31'de ayrı deneme veritabanıyla (`AfetCadirKent_UiDeneme`, deneme sonunda silindi) doğrulananlar:
- Ayarlar ve kullanıcılar (Koordinatör):
  - "depo1" kullanıcısı Depo sorumlusu rolüyle eklendi (parola gizli yazılıyor).
  - "Roller ve yetkiler" sekmesi rol–modül–izin tablosunu gösterdi.
  - "Gerekçe ayarları"nda "65 yaş üstü" için Su da işaretlendi; açıklamayla kaydedildi ve listede "Battaniye, Su" oldu.
  - "Duyurular"da yeni duyuru eklendi ("Yayında").
- Raporlar (Koordinatör): dört rapor listelendi.
  - Demo verisindeki ekmek listesinin dağıtım tutanağı oluştu (20 aile, hak/teslim/bekleyen, teslim alan, imza alanları) ve PDF'e kaydedildi. PDF açılıp Türkçe karakterler, tablo, özet ve "Sayfa 1 / 1" doğrulandı.
  - Nüfus raporu oluştu ve Excel'e aktarıldı; xlsx içeriğindeki Türkçe karakterler doğrulandı.
  - Stok raporu oluştu (yatay sayfa).
  - Talebi olmayan tarih aralığında talep raporu "Bu rapor için kayıt yok." ve "hesaplanamıyor (tamamlanan talep yok)" gösterdi.
- Aile fişi: kayıtlı aile seçilip "Aile fişi"ne basılınca A6 önizleme açıldı (aile no, aile adı, çadır C1-01, üyeler, kiosk girişi).
- Depo sorumlusu (ekrandan eklenen hesapla giriş): Ribbon'da Raporlar var; Ayarlar, İşlem geçmişi, Çadır ve Gönüllü yok. Raporlar ekranında yalnızca "Dağıtım tutanağı" ve "Stok raporu" listelendi.
- Denemede bulunan ve düzeltilenler:
  - Rapor türü değişince önceki önizleme kalıyor ve dışa aktarılabiliyordu; artık temizleniyor.
  - Yatay rapor önizlemeye sığmıyordu; sayfa genişliğine yakınlaştırılıyor.
  - Nüfus raporundaki kapasite bakımdaki/kapalı çadırı da sayıyordu; ana ekranla aynı sayaca bağlandı.
  - Tutanakta "Bekleyen" sütunu dardı.
  - Fiş önizleme penceresine Türkçe başlık verildi.
- Denenmeyenler: yazıcıya gerçek çıktı (yazdırma iletişim kutusu DevExpress'in kendi penceresi); kullanıcı parola sıfırlama, pasif yapma ve silme ekranda denenmedi (servis kuralları `KullaniciVeOturumTestleri`'nde).
- Bilinen: DevExpress önizleme penceresinin menüleri (File, View…) İngilizcedir; DevExpress Türkçe yerelleştirme paketi kurulu değildir.

## Arayüz denemesi (P15, elle)
2026-11-02'de ayrı deneme veritabanıyla (`AfetCadirKent_UiDeneme`, deneme sonunda silindi) doğrulananlar:
- İlk kurulum ekranında Koordinatör oluşturuldu ve giriş yapıldı.
- Ayarlar → Yedekleme sekmesi: açıklama, "Yedek al" ve "Yedekten geri yükle" bölümleri ve boş geçmiş metni göründü.
- Yedek al: kaydetme penceresi tarih-saatli dosya adı önerdi; yedek alındı, "Yedek alındı ve doğrulandı" mesajında dosya ve boyut (9,1 MB) göründü.
- Yedekten geri yükle:
  - Dosya seçilince yedek zamanı ve "sonrasında yapılan işlemler kaybolacak" uyarısı gösterildi (varsayılan düğme "Hayır").
  - Onaydan sonra geri yükleme tamamlandı; güvenlik yedeğinin yolu gösterildi.
  - Program kendiliğinden yeniden başladı ve giriş ekranı açıldı. Yeniden girişte yedekleme geçmişinde "Geri yükleme" kaydı göründü.
- Denemede bulunan ve düzeltilen: kaydetme penceresinin önerdiği Belgeler klasörü bu bilgisayarda OneDrive ile eşitleniyordu. Varsayılan klasör ayardan (`Uygulama:YedekKlasoru`) ya da bulutla eşitlenmeyen kullanıcı klasöründen alınıyor; ekrana uyarı eklendi (K-091).
- Ekranda denenmeyenler:
  - Bağlantı kesintisi mesajları: LocalDB durdurulsa da sonraki bağlantıda kendiliğinden yeniden başlar. Bu yüzden davranış, kopmayı gerçekten oluşturan otomatik testlerle doğrulandı.
  - İki kullanıcının aynı anda çakışması: tek bilgisayarda iki oturumla elle denenmedi; çakışma kuralı ve mesajı testlerle doğrulandı. Ekranların yenilenmesi Aşama 9 kabul testinde iki uygulama penceresiyle denenecek.

## Kabul testi (P16, Aşama 9 – CLAUDE.md 9.2, elle)
2026-11-09/10'da ayrı deneme veritabanıyla (`AfetCadirKent_UiDeneme`, sonunda silindi) gerçek kullanıcı gibi yapıldı. Ekran görüntüleri: `docs/ekran-goruntuleri/`.

| Adım | Sonuç |
|---|---|
| İlk açılış → ilk yönetici (Koordinatör) → giriş; hatalı parola | ✅ "Kullanıcı adı veya parola hatalı." |
| Ayarlar → kayıt görevlisi, depo sorumlusu, sağlık personeli, saha görevlisi, kiosk hesapları; boş formla kaydet | ✅ "Kullanıcının rolünü seçin." |
| Senaryo 1: bebekli + hamile aile (A-000021) | ✅ Destek önceliği "Yüksek (0–2 yaş bebek, hamile)" ve malzeme ihtiyaçları ayrı görünür; aile fişi (no, çadır, kiosk bilgisi) |
| Senaryo 2: çadır önerisi → onay | ✅ A2-01 (sağlık noktasına yakın, boş yatak 0); çadır 4/4 kırmızı |
| Senaryo 3: mama listesi → aile öne çıkar → teslim; su 9 lt hakta 5 lt kısmi teslim | ✅ "Kalan 4 lt bekleyen hak olarak kaldı"; ertesi gün ayırmalar stoğa döndü |
| Senaryo 4: "Çadır su alıyor" → YZ: Çadır/arıza, Yüksek → saha görevlisine atama → işlemde → sonuçsuz kapatma denemesi → sonuçla kapatma | ✅ "Sonuç yazılmadan talep tamamlanamaz." |
| Senaryo 5: "Çocuk ateşleniyor" | ✅ YZ: Sağlık, öncelik verilmedi, "Sağlık personeli değerlendirecek"; sağlık personeli üstlenip sonuçla kapattı |
| Senaryo 6: aileden ayırma (gerekçesiz deneme, sonra gerekçeyle) | ✅ "Ayırma gerekçesi yazılmadan işlem yapılamaz."; yeni aile A-000022, öncelik "Normal" yeniden hesaplandı |
| Senaryo 7: stok uyarıları + günlük özet | ✅ Kritik seviye, SKT yaklaşan/geçen partiler; YZ özeti Türkçe ve doğru sayılarla |
| Hatalı girişler: geçersiz TC, aynı TC, TC'siz benzer ad ("Ayse Ozturk"), SKT'si geçmiş parti, partide olandan fazla fire | ✅ Hepsi anlaşılır mesajla engellendi; SKT'si geçen parti "dağıtıma çıkamaz", fire ile düşüldü; FEFO sırası doğru |
| Stok tahmini | ✅ Verisi olmayan üründe "hesaplanamıyor", dayanılan dönem gösterilir |
| Rollerle giriş | ✅ Kayıt görevlisi: Kayıt/Çadır/Talepler (Depo, Rapor, Ayarlar gizli). Depo sorumlusu: Depo, Raporlar; aile ekranı yalnızca görüntüleme. Sağlık personeli: yalnızca sağlık talepleri. Saha görevlisi: Çadır, Talepler. Kiosk: tam ekran kiosk |
| Kiosk: hatalı doğum yılı, doğru giriş, talep bırakma, Ctrl+Shift+Q ile görevli çıkışı (hatalı/doğru parola) | ✅ |
| Ollama'ya ulaşılamıyorken talep (deneme kopyasında adres çalışmayan porta yönlendirildi) | ✅ Talep "Sınıflandırılmamış" kaldı, uyarı çıktı; tür ve öncelik elle seçilip saha görevlisine yönlendirildi |
| Raporlar: dağıtım tutanağı, stok (PDF), nüfus (Excel), talep | ✅ Dosyalar oluştu |
| İki pencereyle aynı anda: aynı aileyi aynı çadıra yerleştirme; aynı dağıtım satırına teslim | ✅ İkinci işlem engellendi (kapasite/hak aşılmadı); düzeltmeden sonra ekran güncel veriyle yenileniyor |
| Oturumu kapat / tekrar giriş | ✅ |

**Bulunan ve düzeltilen hatalar:** aile arama kutusu adla arama yapmıyordu; ana ekran göstergeleri alt ekran kapanınca yenilenmiyordu; önizleme, pencere ipuçları ve dosya pencereleri İngilizceydi; talep grafiğinde ondalık eksen; eşzamanlı işlem başarısız olunca ekran eski veriyi göstermeye devam ediyordu; dağıtım tutanağında hak sahibi sayısı güncel üye sayısından geliyordu (K-093, K-094).
**Bilinen küçük konular:** dağıtımda "teslim alan" listesinde bebekler de yer alır (görevli seçer); ayrılan kişinin yeni ailedeki "yakınlık" alanı eski değerinde kalır (görevli düzeltebilir).

