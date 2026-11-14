using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AfetCadirKent.Business.Ortak;

/// <summary>Servislerin ortak yardımcıları: işlem geçmişi, hata çevirili kaydetme, zaman, gösterim metinleri.</summary>
public static class ServisYardimcilari
{
    /// <summary>İşlem geçmişine (kim, ne zaman, neyi) kayıt ekler; kayıt aynı SaveChanges ile yazılır.</summary>
    public static void IslemKaydet(this IVeriOturumu veri, IOturum oturum, DateTime zaman,
        IslemTuru tur, string varlikAdi, int? varlikId, string aciklama)
    {
        var kullanici = oturum.Kullanici;
        veri.Repo<IslemKaydi>().Ekle(new IslemKaydi
        {
            Zaman = zaman,
            KullaniciId = oturum.KullaniciId,
            KullaniciAdi = kullanici?.KullaniciAdi ?? "sistem",
            IslemTuru = tur,
            VarlikAdi = varlikAdi,
            VarlikId = varlikId,
            Aciklama = aciklama.Kisalt(2000),
        });
    }

    /// <summary>
    /// Bekleyen değişiklikleri ve işlem geçmişi kaydını tek transaction içinde yazar. İki adımlıdır: önce kayıt yazılır
    /// (Id ve aile/kişi numarası gibi veritabanında üretilen değerler oluşur), sonra bu değerleri kullanan işlem geçmişi.
    /// Açıklama bu yüzden ilk kayıttan sonra hesaplanır.
    /// </summary>
    public static async Task KaydetVeGecmiseYazAsync(this IVeriOturumu veri, IOturum oturum, DateTime zaman,
        IslemTuru tur, string varlikAdi, Func<int?> varlikId, Func<string> aciklama, CancellationToken iptal = default)
    {
        await using var islem = await veri.GuvenliIslemBaslatAsync(iptal);
        await veri.GuvenliKaydetAsync(iptal);
        veri.IslemKaydet(oturum, zaman, tur, varlikAdi, varlikId(), aciklama());
        await veri.GuvenliKaydetAsync(iptal);
        await islem.OnaylaAsync(iptal);
    }

    /// <summary>Veritabanı işlemi (transaction) başlatır; bağlantı kurulamazsa hiçbir şey kaydedilmemiştir.</summary>
    public static async Task<IDbContextTransaction> GuvenliIslemBaslatAsync(this IVeriOturumu veri, CancellationToken iptal = default)
    {
        try
        {
            return await veri.IslemBaslatAsync(iptal);
        }
        catch (Exception ex) when (BaglantiHatasi.Mi(ex))
        {
            throw new BaglantiKesildiException(kayitBelirsiz: false, ex);
        }
    }

    /// <summary>
    /// Kaydeder; eşzamanlılık, tekillik ve bağlantı hatalarını kullanıcıya anlaşılır istisnalara çevirir.
    /// Diğer veritabanı hataları olduğu gibi yükselir (UI loglar ve "kaydedilemedi" der).
    /// Açık bir veritabanı işlemi yoksa kayıt kendi işlemi içinde yapılır; böylece bağlantı koptuğunda sonucun
    /// "kaydedilmedi" mi (onaydan önce) yoksa "belirsiz" mi (onay sırasında) olduğu kesin bilinir (M14).
    /// </summary>
    public static async Task GuvenliKaydetAsync(this IVeriOturumu veri, CancellationToken iptal = default)
    {
        if (veri.IslemVar)
        {
            await CevirerekKaydetAsync(veri, iptal);
            return;
        }

        await using var islem = await veri.GuvenliIslemBaslatAsync(iptal);
        await CevirerekKaydetAsync(veri, iptal);
        await islem.OnaylaAsync(iptal);
    }

    private static async Task CevirerekKaydetAsync(IVeriOturumu veri, CancellationToken iptal)
    {
        try
        {
            await veri.KaydetAsync(iptal);
        }
        catch (Exception ex) when (BaglantiHatasi.Mi(ex))
        {
            // Onaylanmamış işlem bağlantı kopunca sunucuda geri alınır.
            throw new BaglantiKesildiException(kayitBelirsiz: false, ex);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new EszamanlilikException();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw new IsKuraliException("Aynı bilgilerle kayıtlı bir kayıt zaten var.", ex);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2628 or 8152 })
        {
            // Son savunma hattı: alan uzunlukları entity/servis doğrulamasında kontrol edilir.
            throw new DogrulamaException("Girilen metinlerden biri izin verilen uzunluğu aşıyor. Lütfen kısaltıp tekrar deneyin.", ex);
        }
    }

    /// <summary>
    /// Sistemin kendi oluşturduğu birleşik metinleri (ön ek + kullanıcı açıklaması) sütun uzunluğuna sığdırır.
    /// Kullanıcının tek başına girdiği metin kısaltılmaz, <see cref="Dogrula"/> ile reddedilir.
    /// </summary>
    public static string Kisalt(this string metin, int enFazla) =>
        metin.Length <= enFazla ? metin : metin[..(enFazla - 1)] + "…";

    public static DateTime Simdi(this TimeProvider zaman) => zaman.GetLocalNow().DateTime;

    public static DateOnly Bugun(this TimeProvider zaman) => DateOnly.FromDateTime(zaman.GetLocalNow().DateTime);
}

/// <summary>Enum değerlerinin ekranda gösterilen Türkçe karşılıkları.</summary>
public static class Gosterim
{
    /// <summary>Refakatsiz çocuk kayıtları Koordinatör dışındaki rollere bu metinle gösterilir (K-068).</summary>
    public const string GizliKayit = "Koordinatör takibinde";

    public static string Metin(this DestekOnceligi oncelik) => oncelik switch
    {
        DestekOnceligi.Yuksek => "Yüksek",
        DestekOnceligi.Orta => "Orta",
        _ => "Normal",
    };

    public static string Metin(this KisiDurumu durum) => durum switch
    {
        KisiDurumu.Burada => "Burada",
        KisiDurumu.Ayrildi => "Ayrıldı",
        KisiDurumu.Nakil => "Nakil",
        KisiDurumu.Hastanede => "Hastanede",
        _ => durum.ToString(),
    };

    public static string Metin(this Cinsiyet cinsiyet) => cinsiyet switch
    {
        Cinsiyet.Kadin => "Kadın",
        Cinsiyet.Erkek => "Erkek",
        _ => "Belirtilmemiş",
    };

    public static string Metin(this KisiHareketTuru tur) => tur switch
    {
        KisiHareketTuru.Gelis => "Geliş",
        KisiHareketTuru.Ayrilis => "Ayrılış",
        KisiHareketTuru.Nakil => "Nakil",
        KisiHareketTuru.CadirDegisikligi => "Çadır değişikliği",
        KisiHareketTuru.HastaneyeSevk => "Hastaneye sevk",
        KisiHareketTuru.HastanedenDonus => "Hastaneden dönüş",
        KisiHareketTuru.AileDegisikligi => "Aile değişikliği",
        _ => tur.ToString(),
    };

    public static string Metin(this YerlesimEtkisi etki) => etki switch
    {
        YerlesimEtkisi.SicakCadir => "Sıcak çadır",
        YerlesimEtkisi.SaglikNoktasinaYakin => "Sağlık noktasına yakın",
        YerlesimEtkisi.ErisilebilirCadir => "Erişilebilir çadır",
        YerlesimEtkisi.KoordinatorTakibi => "Koordinatör takibi",
        YerlesimEtkisi.GorevliTakibi => "Görevli takibi",
        YerlesimEtkisi.BuyukCadir => "Büyük çadır",
        _ => "—",
    };

    public static string Metin(this HesaplamaTuru tur) => tur switch
    {
        HesaplamaTuru.KisiBasi => "Kişi başı",
        HesaplamaTuru.AileBasi => "Aile başı",
        HesaplamaTuru.BebekBasi => "Bebek başı",
        _ => tur.ToString(),
    };

    public static string Metin(this Birim birim) => birim switch
    {
        Birim.Adet => "adet",
        Birim.Paket => "paket",
        Birim.Kg => "kg",
        Birim.Litre => "lt",
        _ => birim.ToString(),
    };

    public static string Metin(this UrunKategorisi kategori) => kategori switch
    {
        UrunKategorisi.Su => "Su",
        UrunKategorisi.Gida => "Gıda",
        UrunKategorisi.Mama => "Mama",
        UrunKategorisi.Bez => "Bez",
        UrunKategorisi.Hijyen => "Hijyen",
        UrunKategorisi.Battaniye => "Battaniye",
        UrunKategorisi.Giyim => "Giyim",
        UrunKategorisi.Diger => "Diğer",
        _ => kategori.ToString(),
    };

    public static string Metin(this StokHareketTuru tur) => tur switch
    {
        StokHareketTuru.Giris => "Giriş",
        StokHareketTuru.Dagitim => "Dağıtım",
        StokHareketTuru.Iade => "İade",
        StokHareketTuru.Hasar => "Hasar/Fire",
        StokHareketTuru.SayimFarki => "Sayım farkı",
        _ => tur.ToString(),
    };

    public static string Metin(this DagitimDurumu durum) => durum switch
    {
        DagitimDurumu.Taslak => "Taslak",
        DagitimDurumu.Onaylandi => "Onaylandı",
        DagitimDurumu.Kapandi => "Kapandı",
        DagitimDurumu.Iptal => "İptal",
        _ => durum.ToString(),
    };

    public static string Metin(this TalepTuru? tur) => tur is { } t ? t.Metin() : "Sınıflandırılmamış";

    public static string Metin(this TalepTuru tur) => tur switch
    {
        TalepTuru.Saglik => "Sağlık",
        TalepTuru.Malzeme => "Malzeme",
        TalepTuru.CadirAriza => "Çadır/arıza",
        TalepTuru.Diger => "Diğer",
        _ => tur.ToString(),
    };

    public static string Metin(this TalepDurumu durum) => durum switch
    {
        TalepDurumu.Yeni => "Yeni",
        TalepDurumu.Atandi => "Atandı",
        TalepDurumu.Islemde => "İşlemde",
        TalepDurumu.Tamamlandi => "Tamamlandı",
        TalepDurumu.Iptal => "İptal",
        _ => durum.ToString(),
    };

    public static string Metin(this TalepKaynagi kaynak) => kaynak switch
    {
        TalepKaynagi.KayitMasasi => "Kayıt masası",
        TalepKaynagi.Gorevli => "Görevli",
        TalepKaynagi.Kiosk => "Kiosk",
        _ => kaynak.ToString(),
    };

    public static string Metin(this CadirDurumu durum) => durum switch
    {
        CadirDurumu.Kullanilabilir => "Kullanılabilir",
        CadirDurumu.Bakimda => "Bakımda",
        CadirDurumu.Kapali => "Kapalı",
        _ => durum.ToString(),
    };

    public static string Metin(this CadirYonetimi.PlanDurumu durum) => durum switch
    {
        CadirYonetimi.PlanDurumu.Bos => "Boş",
        CadirYonetimi.PlanDurumu.KismenDolu => "Kısmen dolu",
        CadirYonetimi.PlanDurumu.Dolu => "Dolu",
        CadirYonetimi.PlanDurumu.Kullanilamaz => "Kullanılamaz",
        _ => durum.ToString(),
    };

    public static string Metin(this Modul modul) => modul switch
    {
        Modul.Kayit => "Kayıt",
        Modul.Cadir => "Çadır",
        Modul.Depo => "Depo",
        Modul.Dagitim => "Dağıtım",
        Modul.Talep => "Talep",
        Modul.SaglikBilgisi => "Sağlık bilgisi",
        Modul.YakinBulma => "Yakın bulma",
        Modul.Gonullu => "Gönüllü",
        Modul.Duyuru => "Duyuru",
        Modul.KullaniciYonetimi => "Kullanıcı yönetimi",
        Modul.Ayarlar => "Ayarlar",
        Modul.IslemGecmisi => "İşlem geçmişi",
        Modul.Kiosk => "Kiosk",
        _ => modul.ToString(),
    };

    public static string Metin(this RolTuru rol) => rol switch
    {
        RolTuru.Koordinator => "Koordinatör",
        RolTuru.KayitGorevlisi => "Kayıt görevlisi",
        RolTuru.DepoSorumlusu => "Depo sorumlusu",
        RolTuru.SaglikPersoneli => "Sağlık personeli",
        RolTuru.SahaGorevlisi => "Saha görevlisi",
        RolTuru.Kiosk => "Kiosk",
        _ => rol.ToString(),
    };

    public static string Metin(this DepoYonetimi.StokUyariTuru tur) => tur switch
    {
        DepoYonetimi.StokUyariTuru.KritikSeviye => "Kritik seviye",
        DepoYonetimi.StokUyariTuru.SktYaklasiyor => "SKT yaklaşıyor",
        DepoYonetimi.StokUyariTuru.SktGecti => "SKT geçti",
        _ => tur.ToString(),
    };

    public static string Metin(this IslemTuru tur) => tur switch
    {
        IslemTuru.Olusturma => "Oluşturma",
        IslemTuru.Guncelleme => "Güncelleme",
        IslemTuru.Iptal => "İptal",
        IslemTuru.Silme => "Silme",
        IslemTuru.PasifYapma => "Pasif yapma",
        IslemTuru.Giris => "Giriş",
        IslemTuru.Diger => "Diğer",
        _ => tur.ToString(),
    };
}
