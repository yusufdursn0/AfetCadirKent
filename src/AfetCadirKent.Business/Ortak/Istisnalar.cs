namespace AfetCadirKent.Business.Ortak;

/// <summary>Oturumdaki kullanıcının bu işlem için izni yok.</summary>
public class YetkisizIslemException(string mesaj = "Bu işlem için yetkiniz yok.") : IsKuraliException(mesaj);

/// <summary>Kullanılmış bir kayıt silinmek istendi (şartname: "Ekle / Listele / Güncelle / Sil").</summary>
public class SilinemezException() : IsKuraliException("Bu kayıt kullanıldığı için silinemez, pasif yapabilirsiniz.");

/// <summary>İyimser eşzamanlılık çakışması (RowVersion).</summary>
public class EszamanlilikException() : IsKuraliException(
    "Bu kayıt siz işlem yaparken başka bir kullanıcı tarafından değiştirildi. Liste yenilendi, lütfen tekrar deneyin.");

/// <summary>Aranan kayıt bulunamadı (silinmiş/pasif ya da kullanıcının görme yetkisi dışında).</summary>
public class KayitBulunamadiException(string kayit) : IsKuraliException($"{kayit} bulunamadı.");

/// <summary>
/// Veritabanı bağlantısı yazma sırasında koptu (M14: "bağlantı kesilirse işlemin kaydedilip kaydedilmediği açıkça
/// gösterilir"). <see cref="KayitBelirsiz"/> false ise işlem kesin olarak kaydedilmedi (veritabanı işlemi geri alındı);
/// true ise bağlantı tam onay anında koptu, kaydın durumu ancak liste yenilenince görülebilir.
/// </summary>
public class BaglantiKesildiException(bool kayitBelirsiz, Exception icHata) : Exception(
    kayitBelirsiz
        ? "Veritabanı bağlantısı işlem onaylanırken kesildi. İşlemin kaydedilip kaydedilmediği doğrulanamadı.\n\n" +
          "Aynı işlemi ikinci kez yapmamak için bağlantı düzelince önce listeyi yenileyip kaydın oluşup oluşmadığını kontrol edin."
        : "Veritabanı bağlantısı kesildi. İşlem KAYDEDİLMEDİ, hiçbir değişiklik yapılmadı.\n\n" +
          "Bağlantı düzelince işlemi tekrar yapabilirsiniz.",
    icHata)
{
    public bool KayitBelirsiz { get; } = kayitBelirsiz;
}
