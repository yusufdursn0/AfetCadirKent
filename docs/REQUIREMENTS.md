# Gereksinim Envanteri

Projenin ana kontrol listesi. Her aşamada güncellenir.

**Kaynak kısaltmaları:** `F` = Dönem Projesi Föyü (bölüm no), `Ş` = Proje Şartnamesi (modül no / bölüm adı), `C` = CLAUDE.md
**Öncelik:** `Y` yüksek (ana akış veya Föy zorunluluğu) · `O` orta · `D` düşük
**Durum:** `IMPLEMENTED` · `PARTIALLY IMPLEMENTED` · `NOT IMPLEMENTED` · `BLOCKED`
**Test:** `BT` birim testi · `VT` veritabanı (entegrasyon) testi · `MT` elle test (UI) · `KT` kabul testi · `DK` doküman kontrolü

---

## 1. Föy (ders şartnamesi) gereksinimleri

| ID | Gereksinim | Kaynak | Ön. | Bağımlılık | Durum | Test |
|---|---|---|---|---|---|---|
| REQ-001 | C#, Visual Studio 2026, Windows Forms masaüstü uygulaması — P17 denetimi: 5 projeli çözüm, UI `net10.0-windows` WinForms; Visual Studio 2026 ile derlenir | F 2.1 | Y | — | IMPLEMENTED | MT |
| REQ-002 | Arayüzde DevExpress kontrolleri (GridControl, form kontrolleri, rapor araçları); DevExpress karşılığı olan yerde standart WinForms kontrolü yok — P7–P10: ilk kurulum, giriş, ana ekran, parola, kayıt, kişi listesi, çadır planı, bekleme listesi, ürün, stok girişi ve stok durumu formları yalnızca DevExpress kontrolleriyle; diğer ekranlar Aşama 6–7 — P17 denetimi (2026-12-04): 18 ekranın tamamı DevExpress; UI kodunda standart WinForms kontrolü (Button, TextBox, DataGridView …) oluşturulmuyor | F 2.2, Ş DevExpress | Y | DevExpress kurulumu | IMPLEMENTED | MT, DK |
| REQ-003 | Veritabanı: SQL Server LocalDB (Access yok) | F 2.3 | Y | — | IMPLEMENTED | VT |
| REQ-004 | Veri erişimi EF Core; veritabanı migration ile tek komutla kurulur, demo verisi otomatik yüklenir — açılışta migration + boş veritabanına demo verisi; `dotnet ef database update` ile de kurulur | F 2.3, Ş GitHub | Y | REQ-003 | IMPLEMENTED | VT, KT |
| REQ-005 | GitHub'da düzenli, küçük, anlamlı Türkçe commit geçmişi — 79+ commit (2026-10-16 – 2026-12-04), Türkçe ve konu başına küçük commit'ler | F 2.4, F 8 | Y | — | IMPLEMENTED | DK |
| REQ-006 | README: tanıtım, kurulum/çalıştırma, teknolojiler ve sürümleri, Ollama kurulumu ve `ollama pull`, ilk yönetici oluşturma, rol ekleme adımları — P17: README tamamlandı (özellikler, kurulum, setup.exe, ilk açılış, roller, yapay zeka beyanı) | F 2.4, F 6.1, Ş GitHub | Y | — | IMPLEMENTED | DK |
| REQ-007 | Gizli bilgi (bağlantı dizesi, parola, anahtar) repoda ve kodda yok; `appsettings.json` .gitignore'da, `appsettings.example.json` repoda — P17 denetimi: kodda ve repoda parola/bağlantı dizesi yok; `appsettings.json` .gitignore'da | F 2.4, F 8 | Y | — | IMPLEMENTED | DK |
| REQ-008 | Yapay zeka entegrasyonu (yerel LLM – Ollama) — P6: Business servisi; P7: ana ekranda günlük özet; P11: Talepler ekranında sınıflandırma önerisi ve onayı (K-086) | F 2.5 | Y | M10 | IMPLEMENTED | BT, KT |
| REQ-009 | OOP: anlamlı sınıf tasarımı, sınıflar ve nesneler — entity, servis ve kural sınıfları (ARCHITECTURE, rapor 2.5 OOP tablosu) | F 3 | Y | — | IMPLEMENTED | DK |
| REQ-010 | OOP: kapsülleme (property, erişim belirleyici, doğrulama) — private set'li property'ler ve entity metotlarında doğrulama (ör. `Talep`, `Parti`, `Cadir`) | F 3, Ş OOP | Y | — | IMPLEMENTED | BT, DK |
| REQ-011 | OOP: kalıtım ve çok biçimlilik — `Kisi` → `Afetzede`/`Gorevli`/`Gonullu`; `StokHareketi` türleri; 10 `IGerekceKurali` | F 3, Ş OOP | Y | REQ-230, REQ-231 | IMPLEMENTED | BT, DK |
| REQ-012 | OOP: interface ve soyut sınıf — `IGerekceKurali`, `IYapayZekaServisi`, `IRepository<T>`; soyut `Kisi`, `StokHareketi` | F 3, Ş OOP | Y | REQ-060, REQ-130, REQ-232 | IMPLEMENTED | DK |
| REQ-013 | OOP: koleksiyonlar (List, Dictionary) ve generic yapılar — `List`, `Dictionary`, `HashSet`; `IRepository<T>`, `YzSonucu<T>` | F 3, Ş OOP | Y | REQ-232 | IMPLEMENTED | DK |
| REQ-014 | İstisna yönetimi (try/catch), anlaşılır mesaj, teknik ayrıntı logda — `HataYonetimi` (iş kuralı/doğrulama/yetki/bağlantı ayrımı), genel yakalayıcılar, Serilog | F 3, Ş M14 | Y | — | IMPLEMENTED | BT, MT |
| REQ-015 | Katmanlı yapı: UI → Business → DataAccess → Entities; UI DbContext kullanmaz — P17 denetimi: UI'da DbContext kullanımı yok | F 3, C 4.1 | Y | — | IMPLEMENTED | DK |
| REQ-016 | Veritabanı üzerinde ekle / listele / güncelle / sil — 18 ekranda ekle/listele/güncelle/sil veya pasif yapma; rapor 3.1 mesaj kutusu çıktıları | F 5 | Y | REQ-180, REQ-181 | IMPLEMENTED | VT, MT |
| REQ-017 | Birden fazla ilişkili tablo içeren düşünülmüş veritabanı tasarımı | F 5 | Y | REQ-190 | IMPLEMENTED | VT, DK |
| REQ-018 | Girdi doğrulama ve anlamlı hata/uyarı mesajları — servis ve entity doğrulamaları; ekranda "Eksik bilgi" / iş kuralı mesajları (rapor 3.1 Çıktılar) | F 5, Ş M14 | Y | — | IMPLEMENTED | BT, MT |
| REQ-019 | Raporlama / dışa aktarma (PDF/Excel) — P14: XtraReports önizleme, PDF/Excel'e aktarma, yazdırma (K-089) | F 5, Ş M13 | Y | REQ-161 | IMPLEMENTED | MT |
| REQ-020 | Yazılı rapor için malzeme: ER şeması, sınıf yapısı/UML, OOP eşlemesi, zorluklar ve çözümler — P17: `AfetCadirKent_Proje_Raporu.docx/.pdf` (ana klasör) (ER, UML, OOP eşlemesi, zorluklar, kurulum) | F 6.2 | O | — | IMPLEMENTED | DK |
| REQ-021 | Sunum notları (mimari, veritabanı, OOP, yapay zeka; olası sorular) — P17: `docs/SUNUM_NOTLARI.md` | F 6.3 | O | — | IMPLEMENTED | DK |
| REQ-022 | Yapay zeka araçlarının (Claude Code, Ollama) kullanıldığı README ve PROJECT_DECISIONS'ta beyan edilir — README, PROJECT_DECISIONS ve rapor 7.2'de beyan edildi | F 8 | Y | — | IMPLEMENTED | DK |

## 2. M1 – İlk kurulum, giriş ve yetki

| ID | Gereksinim | Kaynak | Ön. | Bağımlılık | Durum | Test |
|---|---|---|---|---|---|---|
| REQ-030 | Hiç kullanıcı yoksa ilk açılışta "İlk yönetici hesabını oluştur" ekranı | Ş M1 | Y | — | IMPLEMENTED | VT, KT |
| REQ-031 | Kodda hiçbir parola bulunmaz; seed kullanıcı içermez | Ş M1, Ş Demo | Y | — | IMPLEMENTED | DK |
| REQ-032 | Parolalar BCrypt ile hash'lenerek saklanır | Ş M1 | Y | — | IMPLEMENTED | BT |
| REQ-033 | Kullanıcı adı ve parolayla giriş; pasif kullanıcı giremez | Ş Ekran 2 | Y | REQ-032 | IMPLEMENTED | BT, KT |
| REQ-034 | Görme, değiştirme ve rapor alma ayrı izinlerdir (Yetkiler tablosu) | Ş M1 | Y | — | IMPLEMENTED | BT |
| REQ-035 | Altı rol ve yetki matrisi (Koordinatör, Kayıt görevlisi, Depo sorumlusu, Sağlık personeli, Saha görevlisi, Kiosk) | Ş Roller | Y | REQ-034 | IMPLEMENTED | BT |
| REQ-036 | Yetkisiz ekran/butonlar gizlenir **ve** Business katmanında kontrol edilir — P7: `RibbonYetkileri` altyapısı hazır; her yeni ekran Ribbon öğesini izniyle kaydeder; P14: Ekran 1–18'in tamamı izinle eşlendi, depo sorumlusu hesabıyla ekranda denendi | C 4.5 | Y | REQ-035 | IMPLEMENTED | BT, KT |

## 3. M2 – Kayıt

| ID | Gereksinim | Kaynak | Ön. | Bağımlılık | Durum | Test |
|---|---|---|---|---|---|---|
| REQ-040 | Her kişiye ve aileye benzersiz numara | Ş M2 | Y | — | IMPLEMENTED | VT |
| REQ-041 | Kimliği (TC) olmayan kişi kaydedilebilir | Ş M2 | Y | — | IMPLEMENTED | BT |
| REQ-042 | TC doğrulama (11 hane + algoritma); aynı TC ile ikinci kayıt engellenir | Ş M2, C 9.2 | Y | — | IMPLEMENTED | BT, VT |
| REQ-043 | TC yoksa: ad-soyad aynı ve yaş farkı 2'den az ise olası eşleşmeler gösterilir | Ş M2 | Y | REQ-044 | IMPLEMENTED | BT |
| REQ-044 | Türkçe karakter farkları (ı/i, ş/s, ç/c, ğ/g, ö/o, ü/u) karşılaştırmada yok sayılır | Ş M2, M8 | Y | — | IMPLEMENTED | BT |
| REQ-045 | Geliş, ayrılış, nakil ve çadır değişiklikleri geçmişiyle tutulur (KisiHareketleri) | Ş M2 | Y | — | IMPLEMENTED | VT |
| REQ-046 | Aileye sonradan gelen yakın eklenebilir | Ş M2 | Y | — | IMPLEMENTED | VT |
| REQ-047 | Bir aile iki çadıra yerleşebilir | Ş M2 | O | REQ-073 | IMPLEMENTED | VT |
| REQ-048 | Aileden ayırma: seçilen kişiler yeni aile olur, yeni numara, AileGecmisi kaydı, gerekçe ve haklar iki aile için yeniden hesaplanır (yeni aile kaynak ailenin ayırma öncesi teslim geçmişini tekrar alma süresi için devralır, K-084) | Ş M2 | Y | REQ-060 | IMPLEMENTED | VT, KT |
| REQ-049 | Aile fişi (aile no, çadır, kiosk giriş bilgisi) XtraReports ile yazdırılır — P14: kayıt bitince sorulur, Ekran 4'te "Aile fişi" düğmesi (A6) (K-089) | Ş M2 | O | DevExpress | IMPLEMENTED | MT |
| REQ-050 | Refakatsiz çocuk kaydını yalnızca Koordinatör görür | Ş M2 | Y | REQ-036 | IMPLEMENTED | BT |
| REQ-051 | İsteğe bağlı fotoğraf: kamerayla çekilir, 300×300'e küçültülür, `varbinary` saklanır — P8: DevExpress TakePictureDialog, ortadan kare kırpma + 300×300 JPEG (`FotografIslemleri`) | Ş M2 | O | DevExpress | IMPLEMENTED | BT, MT |
| REQ-052 | Hastanede durumu: çadırdaki yer korunur, dağıtım hakkı ailede kalır, dönüşte "Burada" | Ş M2 | Y | — | IMPLEMENTED | BT |
| REQ-053 | Kişi durumları: Burada / Ayrıldı / Nakil / Hastanede | Ş Durumlar | Y | — | IMPLEMENTED | BT |

## 4. M3 – Gerekçeli öncelik

| ID | Gereksinim | Kaynak | Ön. | Bağımlılık | Durum | Test |
|---|---|---|---|---|---|---|
| REQ-060 | 10 gerekçe kuralı interface + polimorfizmle; her kural destek önceliğini, yerleşim etkisini, öncelikli malzemelerini döndürür | Ş M3, Ş OOP | Y | — | IMPLEMENTED | BT |
| REQ-061 | Ailenin destek önceliği (Yüksek/Orta/Normal) en yüksek gerekçeye göre | Ş M3 | Y | REQ-060 | IMPLEMENTED | BT |
| REQ-062 | Malzemeye özel ihtiyaç ürün bazında hesaplanır | Ş M3 | Y | REQ-060 | IMPLEMENTED | BT |
| REQ-063 | Ekranda iki ayrı alan: "Destek önceliği: … (gerekçeler)" ve "Malzeme ihtiyaçları: Mama ✔ …" — P8: aile kayıt ekranında iki ayrı alan | Ş M3 | Y | DevExpress | IMPLEMENTED | MT |
| REQ-064 | Görevli gerekçe ekleyip çıkarabilir; açıklama zorunlu; değişiklik kaydedilir | Ş M3 | Y | REQ-170 | IMPLEMENTED | BT |
| REQ-065 | "Acil" kelimesi hiçbir ekranda yok; etiket "Yardım önceliği"; tıbbi değerlendirme değildir — P17 denetimi: kodda "Acil" etiketi yok; yapay zeka cevabındaki "acil" temizlenir | Ş M3 | Y | — | IMPLEMENTED | DK, MT |
| REQ-066 | Gerekçe ayarları (Ayarlar ekranı): gerekçe–ürün eşleşmeleri düzenlenebilir — P14: `IGerekceAyarServisi`, açıklama zorunlu, işlem geçmişine yazılır (K-089) | Ş Ekran 17 | O | REQ-060 | IMPLEMENTED | VT |

## 5. M4 – Çadır ve bekleme listesi

| ID | Gereksinim | Kaynak | Ön. | Bağımlılık | Durum | Test |
|---|---|---|---|---|---|---|
| REQ-070 | Çadır: bölge, sıra, numara, kapasite, doluluk, durum, erişilebilirlik, sağlık noktasına yakınlık | Ş M4 | Y | — | IMPLEMENTED | VT |
| REQ-071 | Çadır durumları: Kullanılabilir / Bakımda / Kapalı | Ş Durumlar | Y | — | IMPLEMENTED | BT |
| REQ-072 | Öneri sırası: kullanılabilir → yeterli yer → yerleşim etkisi → en az boş yatak israfı | Ş M4 | Y | REQ-060 | IMPLEMENTED | BT |
| REQ-073 | Sistem önerir, görevli onaylar | Ş M4 | Y | REQ-072 | IMPLEMENTED | VT, KT |
| REQ-074 | Kapasite asla aşılmaz (eşzamanlı işlemlerde de) | Ş M4, M14 | Y | REQ-171 | IMPLEMENTED | BT, VT |
| REQ-075 | Yer yoksa aile bekleme listesine alınır | Ş M4 | Y | — | IMPLEMENTED | VT |
| REQ-076 | Yer açılınca o çadıra uyan aile önerilir: önce destek önceliği, eşitlikte en uzun bekleyen | Ş M4 | Y | REQ-061 | IMPLEMENTED | BT |
| REQ-077 | Görevli onaylayınca aile yerleşir ve listeden çıkar | Ş M4 | Y | REQ-076 | IMPLEMENTED | VT |
| REQ-078 | Renkli, tıklanabilir çadır planı (TileControl) — P9: Ekran 6, renk = boş/kısmen dolu/dolu/kullanılamaz | Ş M4, Ş DevExpress | Y | DevExpress | IMPLEMENTED | MT, KT |

## 6. M5 – Depo

| ID | Gereksinim | Kaynak | Ön. | Bağımlılık | Durum | Test |
|---|---|---|---|---|---|---|
| REQ-080 | Stok parti ve SKT'ye göre tutulur; SKT'si en yakın uygun parti önce önerilir (FEFO) | Ş M5 | Y | — | IMPLEMENTED | BT |
| REQ-081 | Birimler: adet, paket, kg, litre | Ş M5 | Y | — | IMPLEMENTED | BT |
| REQ-082 | Hareket türleri: giriş, dağıtım, iade, hasar, sayım farkı | Ş M5 | Y | REQ-231 | IMPLEMENTED | BT |
| REQ-083 | Dağıtıma ayrılmış ama teslim edilmemiş miktar ayrıca görünür — P10: Ekran 10 "Dağıtıma ayrılan (teslim bekliyor)" sütunu, ürün ve parti bazında | Ş M5 | Y | REQ-084 | IMPLEMENTED | BT, MT |
| REQ-084 | Ayırma: liste onayı → ayrıldı (kullanılabilirden düşer); teslim → dağıtım hareketi; iptal/gün sonu → ayırma kalkar | Ş M5 | Y | — | IMPLEMENTED | BT, VT |
| REQ-085 | SKT'si geçmiş parti dağıtıma çıkamaz, seçilemez, "hasar/fire" hareketiyle düşülür | Ş M5 | Y | REQ-080 | IMPLEMENTED | BT |
| REQ-086 | Stok girişinde bağışçı seçilir / yeni bağışçı kaydedilir — P10: Ekran 9 "Bağışçılar" bölümü; yeni bağışçı stok girişinde hemen seçili gelir | Ş Ekran 9 | O | — | IMPLEMENTED | VT |

## 7. M6 – Dağıtım

| ID | Gereksinim | Kaynak | Ön. | Bağımlılık | Durum | Test |
|---|---|---|---|---|---|---|
| REQ-090 | Ürün ayarları: hesaplama türü (kişi/aile/bebek başı), hak miktarı, tekrar alma süresi, kritik seviye; tablodaki varsayılanlar | Ş M6 | Y | — | IMPLEMENTED | BT |
| REQ-091 | Hak hesabı kişi başı / aile başı / bebek başı | Ş M6 | Y | REQ-090 | IMPLEMENTED | BT |
| REQ-092 | Tekrar alma süresi dolmadan yeni hak verilmez | Ş M6 | Y | REQ-090 | IMPLEMENTED | BT |
| REQ-093 | Dağıtım listesi o ürüne özel ihtiyacı olan aileler önde olacak şekilde sıralanır | Ş M6 | Y | REQ-062 | IMPLEMENTED | BT |
| REQ-094 | Gerekçe yazılarak istisna yapılabilir | Ş M6 | O | — | IMPLEMENTED | BT |
| REQ-095 | Kısmi teslimatta kalan miktar bekleyen hak olarak kalır | Ş M6 | Y | — | IMPLEMENTED | BT |
| REQ-096 | Teslim eden, teslim alan, miktar ve zaman kaydedilir | Ş M6 | Y | — | IMPLEMENTED | VT |

## 8. M7 – Stok tahmini

| ID | Gereksinim | Kaynak | Ön. | Bağımlılık | Durum | Test |
|---|---|---|---|---|---|---|
| REQ-100 | Yeterlilik süresi = kullanılabilir stok ÷ günlük ortalama tüketim | Ş M7 | O | REQ-084 | IMPLEMENTED | BT |
| REQ-101 | Kişi başı tüketime göre ikinci tahmin | Ş M7 | O | REQ-091 | IMPLEMENTED | BT |
| REQ-102 | Hesabın dayandığı dönem gösterilir; veri yoksa "hesaplanamıyor" | Ş M7 | O | — | IMPLEMENTED | BT |
| REQ-103 | SKT'si yaklaşan ürünler için uyarı | Ş M7 | O | — | IMPLEMENTED | BT |
| REQ-104 | Kritik seviyenin altındaki ürünler için uyarı | Ş M6, M13 | O | REQ-090 | IMPLEMENTED | BT |

## 9. M8 – Yakın bulma

| ID | Gereksinim | Kaynak | Ön. | Bağımlılık | Durum | Test |
|---|---|---|---|---|---|---|
| REQ-110 | Aramayı yalnızca yetkili görevli yapar — P12: Yakın bulma izni (Koordinatör, Kayıt görevlisi); diğer rollerde servis reddeder, menü gizli (K-087) | Ş M8 | O | REQ-036 | IMPLEMENTED | BT |
| REQ-111 | Sonuçlar yaş ve memleketle daraltılır; Türkçe karakter farkları yok sayılır — P12: ad/soyad tam kelime, yaş ±5, memleket (bilinmeyen elenmez) (K-087) | Ş M8 | O | REQ-044 | IMPLEMENTED | BT |
| REQ-112 | Başvuru durumları: Açık → Olası eşleşme → Doğrulandı → Kapandı — P12: geçişler varlıkta; eşleşme kaldırılınca Açık'a döner; kapatmada sonuç zorunlu (K-087) | Ş M8 | O | — | IMPLEMENTED | BT |
| REQ-113 | Fotoğraf tek başına doğrulama sayılmaz; çadır ve iletişim bilgisi otomatik paylaşılmaz — P12: doğrulama yazılı açıklama ve kişiyle görüşme teyidi ister; aday bilgisinde çadır, telefon ve aile yok (K-087) | Ş M8 | O | — | IMPLEMENTED | BT |

## 10. M9 – Talep ve görev takibi

| ID | Gereksinim | Kaynak | Ön. | Bağımlılık | Durum | Test |
|---|---|---|---|---|---|---|
| REQ-120 | Talep kaynakları: kayıt masası, görevli, kiosk | Ş M9 | Y | — | IMPLEMENTED | VT |
| REQ-121 | Durumlar ve geçişler: Yeni → Atandı → İşlemde → Tamamlandı / İptal | Ş M9 | Y | — | IMPLEMENTED | BT |
| REQ-122 | Yönlendirme: Sağlık → sağlık personeli, Malzeme → depo, Çadır/arıza → saha görevlisi, Diğer → koordinatör | Ş M9 | Y | — | IMPLEMENTED | BT |
| REQ-123 | Talep alanları: aile/çadır, açıklama, tür, sorumlu görevli, durum, açılış/kapanış zamanı, sonuç | Ş M9 | Y | — | IMPLEMENTED | VT |
| REQ-124 | "Tamamlandı" veya "İptal" yapılırken sonuç yazılması zorunlu | Ş M9 | Y | REQ-121 | IMPLEMENTED | BT |
| REQ-125 | Saha görevlisi yalnızca kendine atanan talepleri görür | Ş Roller | Y | REQ-036 | IMPLEMENTED | BT |

## 11. M10 – Yapay zeka (Ollama)

| ID | Gereksinim | Kaynak | Ön. | Bağımlılık | Durum | Test |
|---|---|---|---|---|---|---|
| REQ-130 | Yapay zeka servisi interface ile tasarlanır; yeni servis tek sınıf eklemekle eklenir | Ş M10 | Y | — | IMPLEMENTED | DK, BT |
| REQ-131 | `HttpClient` ile `http://localhost:11434`; JSON çıktı modu; adres ve model adı ayar dosyasında; internet gerekmez | Ş M10 | Y | — | IMPLEMENTED | BT |
| REQ-132 | Talep sınıflandırma: tür, yardım önceliği ve gerekçe önerisi (JSON) | Ş M10 | Y | REQ-131 | IMPLEMENTED | BT, KT |
| REQ-133 | Sağlık talepleri öncelik almaz, doğrudan sağlık personeline gider, "Sağlık personeli değerlendirecek" işaretlenir | Ş M10 | Y | REQ-122 | IMPLEMENTED | BT, KT |
| REQ-134 | Ollama çalışmıyor / zaman aşımı / cevap okunamıyorsa talep "Sınıflandırılmamış" kalır, görevli elle devam eder | Ş M10 | Y | — | IMPLEMENTED | BT, KT |
| REQ-135 | Koordinatör için günlük durum özeti | Ş M10 | Y | REQ-131 | IMPLEMENTED | BT, KT |
| REQ-136 | Son karar görevlide: yapay zeka yalnızca öneri yapar, görevli onaylar/değiştirir — P6: öneri ayrı alanlarda tutulur; P11: Talepler ekranında “Öneriyi onayla” veya tür/öncelik seçip kaydetme (K-086) | Ş M10 | Y | — | IMPLEMENTED | MT |
| REQ-137 | Türkçe'yi iyi anlayan orta boyutlu model denenerek seçilir — K-079: llama3.1:8b seçildi | Ş M10 | O | Ollama kurulumu | IMPLEMENTED | MT |

## 12. M11 – Kiosk

| ID | Gereksinim | Kaynak | Ön. | Bağımlılık | Durum | Test |
|---|---|---|---|---|---|---|
| REQ-140 | Tam ekran kiosk modu (TileControl) — P13: Kiosk hesabıyla girişte çerçevesiz tam ekran; menü ve duyurular TileControl; görevli parolası olmadan kapanmaz (K-088) | Ş M11 | O | DevExpress | IMPLEMENTED | MT |
| REQ-141 | Giriş aile numarası ve doğum yılıyla | Ş M11 | O | — | IMPLEMENTED | BT |
| REQ-142 | Kioskta talep bırakılır, talep durumu ve duyurular görülür; yalnızca kendi ailesi — P13: ekran; hareketsizlikte aile oturumu kapanır (K-088) | Ş M11, Roller | O | REQ-120 | IMPLEMENTED | BT, MT |
| REQ-143 | Duyuruları Koordinatör ekler (başlık, metin, başlangıç, bitiş); süresi dolan görünmez — P14: `IDuyuruServisi`, Ayarlar → Duyurular (K-089) | Ş M11 | O | — | IMPLEMENTED | BT |

## 13. M12 – Gönüllüler

| ID | Gereksinim | Kaynak | Ön. | Bağımlılık | Durum | Test |
|---|---|---|---|---|---|---|
| REQ-150 | Gönüllü kaydı ve uzmanlık alanı — P13: `IGonulluServisi`, ekle/güncelle/sil/pasif-aktif, telefon tekrarı engeli (K-088) | Ş M12 | O | — | IMPLEMENTED | VT |
| REQ-151 | Vardiya planı (SchedulerControl takvimi) — P13: haftalık takvim; en fazla 24 saat, aynı gönüllüde çakışma yok, bitmiş vardiya değişmez (K-088) | Ş M12 | O | DevExpress | IMPLEMENTED | VT, MT |
| REQ-152 | Görev ataması — P13: vardiyaya görev tanımı ve/veya açık talep bağlanır (K-053, K-088) | Ş M12 | O | — | IMPLEMENTED | VT |
| REQ-153 | Gönüllüleri yalnızca Koordinatör yönetir; gönüllüler giriş yapmaz — P13: "Gönüllü" izni yalnızca Koordinatörde; gönüllünün kullanıcı hesabı yok (K-088) | Ş M12 | O | REQ-036 | IMPLEMENTED | BT |

## 14. M13 – Ana ekran ve raporlar

| ID | Gereksinim | Kaynak | Ön. | Bağımlılık | Durum | Test |
|---|---|---|---|---|---|---|
| REQ-160 | Ana ekran: toplam kişi, boş yatak, bekleme listesi, kritik stoklar, SKT'si yaklaşanlar, açık talepler, yapay zeka özeti — P7: `AnaEkranServisi` + ana ekran; bölümler rol iznine göre (K-081) | Ş M13 | Y | — | IMPLEMENTED | BT, MT |
| REQ-161 | Raporlar: dağıtım tutanağı, stok, nüfus, talep (PDF/Excel) — P14: `IRaporServisi` + XtraReports; her rapor ilgili modülün Rapor iznini ister (K-089) | Ş M13 | Y | DevExpress | IMPLEMENTED | MT |

## 15. M14 – Teknik altyapı

| ID | Gereksinim | Kaynak | Ön. | Bağımlılık | Durum | Test |
|---|---|---|---|---|---|---|
| REQ-170 | İşlem geçmişi: kim oluşturdu, değiştirdi, iptal etti (ne zaman, neyi) | Ş M14 | Y | — | IMPLEMENTED | VT |
| REQ-171 | `RowVersion` ile iyimser eşzamanlılık: aynı çadır/stok iki kişiye verilemez; anlaşılır mesaj — P15: çakışmada mesaj ve değişiklik yapan 12 ekranın güncel veriyle kendiliğinden yenilenmesi (K-092) | Ş M14 | Y | — | IMPLEMENTED | VT |
| REQ-172 | Program içinden yedek alma ve geri yükleme — P15: Ayarlar → Yedekleme; doğrulanan yedek, geri yüklemeden önce otomatik güvenlik yedeği, şema güncelleme ve yeniden başlatma (K-091) | Ş M14 | O | — | IMPLEMENTED | VT, MT |
| REQ-173 | Bağlantı kesilirse işlemin kaydedilip kaydedilmediği açıkça gösterilir — P15: her kayıt bir veritabanı işleminde; "kaydedilmedi" / "sonuç belirsiz, listeyi kontrol edin" / okuma hatası ayrı mesajlarla (K-090) | Ş M14 | O | — | IMPLEMENTED | VT, MT |
| REQ-174 | Beklenmeyen hatalar `logs/` klasörüne loglanır | C 4.2 | O | — | IMPLEMENTED | MT |
| REQ-175 | `appsettings.json` yoksa anlaşılır kurulum mesajı | C 4.3 | O | — | IMPLEMENTED | MT |

## 16. Ekle / Listele / Güncelle / Sil kuralları

| ID | Gereksinim | Kaynak | Ön. | Bağımlılık | Durum | Test |
|---|---|---|---|---|---|---|
| REQ-180 | Silinebilir: ürün, çadır, bölge, kullanıcı, gönüllü; kullanılmışsa "Bu kayıt kullanıldığı için silinemez, pasif yapabilirsiniz." — servis kuralları hazır; çadır ve bölge ekranı P9 (Ekran 6), ürün ekranı P10 (Ekran 8); gönüllü ekranı P13 (Ekran 14); kullanıcı ekranı P14 (Ekran 17) | Ş CRUD | Y | — | IMPLEMENTED | VT, KT |
| REQ-181 | Pasif yapılır, fiziksel silinmez: kişi, aile, dağıtım, stok hareketi | Ş CRUD | Y | — | IMPLEMENTED | VT |

## 17. Veritabanı ve OOP eşlemesi

| ID | Gereksinim | Kaynak | Ön. | Bağımlılık | Durum | Test |
|---|---|---|---|---|---|---|
| REQ-190 | ~25 tablo (Ş listesi); Türkçe karaktersiz isimler; PK/FK, unique, indeks, cascade tasarımı | Ş Veritabanı | Y | — | IMPLEMENTED | VT, DK |
| REQ-230 | Kalıtım: soyut `Kisi` → `Afetzede`, `Gorevli`, `Gonullu` | Ş OOP | Y | — | IMPLEMENTED | DK |
| REQ-231 | Soyut `StokHareketi` ve türleri (polimorfik stok etkisi) | Ş OOP | Y | — | IMPLEMENTED | BT |
| REQ-232 | Generic Repository (`IRepository<T>`) | Ş OOP | Y | — | IMPLEMENTED | VT |

## 18. Ekranlar (18 form)

| ID | Form | Kaynak | Ön. | Bağımlılık | Durum | Test |
|---|---|---|---|---|---|---|
| REQ-200 | 1. İlk kurulum | Ş Ekranlar | Y | REQ-030 | IMPLEMENTED | KT |
| REQ-201 | 2. Giriş | Ş Ekranlar | Y | REQ-033 | IMPLEMENTED | KT |
| REQ-202 | 3. Ana ekran (Ribbon, göstergeler) | Ş Ekranlar | Y | REQ-160 | IMPLEMENTED | KT |
| REQ-203 | 4. Aile ve kişi kayıt (gerekçeler, fotoğraf, ayırma, fiş) — P8: aile/kişi, gerekçeler, fotoğraf, aileden ayırma hazır; P14: aile fişi (REQ-049) | Ş Ekranlar | Y | M2, M3 | IMPLEMENTED | KT |
| REQ-204 | 5. Kişi listesi ve arama (filtre, durum değiştirme) | Ş Ekranlar | Y | M2 | IMPLEMENTED | KT |
| REQ-205 | 6. Çadır planı (öneri ve onay) — P9: plan, seçili çadır ve taşıma, öneri/onay (iki çadırda kişi seçimi), bekleme listesine alma, bölge/çadır tanımları (K-083) | Ş Ekranlar | Y | M4 | IMPLEMENTED | KT |
| REQ-206 | 7. Bekleme listesi — P9: öncelik sırası, yer açılan çadır ve önerilen aile, onayla yerleştirme, iki çadırlık öneri, listeden çıkarma (K-083) | Ş Ekranlar | Y | M4 | IMPLEMENTED | KT |
| REQ-207 | 8. Ürün tanımları — P10: ekle/güncelle/sil/pasif-aktif, hesaplama türü, hak, tekrar alma, kritik seviye (K-085) | Ş Ekranlar | Y | M6 | IMPLEMENTED | KT |
| REQ-208 | 9. Stok girişi (bağışçı dahil) — P10: parti, miktar, SKT, bağışçı; son 30 günün girişleri (K-085) | Ş Ekranlar | Y | M5 | IMPLEMENTED | KT |
| REQ-209 | 10. Stok durumu (partiler, hareketler, tahmin, uyarılar) — P10: stok/partiler (dağıtım sırası), iade/hasar/sayım, hareketler ve geri alma, uyarılar, fireye düşme, iki tahmin ve dönem (K-085) | Ş Ekranlar | Y | M5, M7 | IMPLEMENTED | KT |
| REQ-210 | 11. Dağıtım (liste, teslim, kısmi teslimat) — P11: ürün için liste (malzeme ihtiyacı olanlar önde), gerekçeli istisnayla aile ekleme, satır çıkarma, onay ve FEFO ayırma, teslim/kısmi teslimat ve teslim geçmişi, teslim iptali, liste iptali, gün sonu (K-086) | Ş Ekranlar | Y | M6 | IMPLEMENTED | KT |
| REQ-211 | 12. Talepler (giriş, YZ sınıflandırma, atama, takip, sonuç) — P11: talep girişi (aile/çadır/kaynak), yapay zeka önerisi ve onayı, elle sınıflandırma, sağlık talebinde öncelik kapalı, atama/üstlenme, işleme alma, zorunlu sonuçla tamamlama/iptal, filtreler (K-086) | Ş Ekranlar | Y | M9, M10 | IMPLEMENTED | KT |
| REQ-212 | 13. Yakın bulma — P12: başvurular, yeni başvuru, otomatik arama, adayın fotoğrafı, olası eşleşme/kaldırma, doğrulama, sonuçla kapatma (K-087) | Ş Ekranlar | O | M8 | IMPLEMENTED | KT |
| REQ-213 | 14. Gönüllüler (vardiya takvimi, görev ataması) — P13 (K-088) | Ş Ekranlar | O | M12 | IMPLEMENTED | KT |
| REQ-214 | 15. Kiosk — P13: aile girişi (hatalı girişte ekranda mesaj, art arda hatada bekletme), talep bırakma, taleplerim, duyurular (K-088) | Ş Ekranlar | O | M11 | IMPLEMENTED | KT |
| REQ-215 | 16. Raporlar — P14 (K-089) | Ş Ekranlar | Y | M13 | IMPLEMENTED | KT |
| REQ-216 | 17. Ayarlar ve kullanıcılar (roller, gerekçe ayarları, yedekleme, duyurular) — P14: kullanıcılar, roller ve yetkiler, gerekçe ayarları, duyurular (K-089); P15: yedekleme sekmesi (K-091) | Ş Ekranlar | Y | M1, M11, M14 | IMPLEMENTED | KT |
| REQ-217 | 18. İşlem geçmişi — P12: tarih, kayıt türü (Türkçe adlarla), işlem, kullanıcı ve açıklama filtresi; en fazla 1.000 satır (K-087) | Ş Ekranlar | O | REQ-170 | IMPLEMENTED | KT |

## 19. Demo, test ve dokümantasyon

| ID | Gereksinim | Kaynak | Ön. | Bağımlılık | Durum | Test |
|---|---|---|---|---|---|---|
| REQ-220 | Seed: 3 bölge, 30 çadır, 20 aile (bebekli, engelli, yaşlı dahil), 10 ürün, SKT'si yaklaşmış bir parti | Ş Demo | Y | REQ-004 | IMPLEMENTED | VT |
| REQ-221 | Seed kullanıcı içermez | Ş Demo | Y | — | IMPLEMENTED | VT |
| REQ-222 | 7 adımlı demo senaryosu uçtan uca çalışır — P16 kabul testinde arayüzden uygulandı (TESTING.md "Kabul testi") | Ş Demo | Y | Tümü | IMPLEMENTED | KT |
| REQ-240 | xUnit birim testleri (C 9.1 listesindeki tüm kurallar) — 373 test; C 9.1 listesindeki kuralların tamamı (TESTING.md "Kapsanan kurallar") | C 9.1 | Y | — | IMPLEMENTED | BT |
| REQ-241 | Veritabanı testleri ayrı LocalDB test veritabanında | C 9.1 | Y | — | IMPLEMENTED | VT |
| REQ-250 | Dokümanlar: README, SETUP, ARCHITECTURE, PROJECT_DECISIONS, TESTING, PROJECT_STATUS, SUNUM_NOTLARI, FINAL_AUDIT — P17: SUNUM_NOTLARI ve FINAL_AUDIT eklendi; diğerleri güncel | C 7 | Y | — | IMPLEMENTED | DK |

---

**Özet (P17 final denetimi, 2026-12-04):** Toplam 142 gereksinim · IMPLEMENTED 142 · PARTIALLY 0 · NOT IMPLEMENTED 0 · BLOCKED 0
