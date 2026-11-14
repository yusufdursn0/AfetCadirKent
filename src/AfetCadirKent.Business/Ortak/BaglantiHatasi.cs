using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Storage;

namespace AfetCadirKent.Business.Ortak;

/// <summary>
/// Veritabanı bağlantısının koptuğunu ya da kurulamadığını gösteren hataları tanır (M14). Yazma işlemleri
/// <see cref="ServisYardimcilari.GuvenliKaydetAsync"/> içinde her zaman bir veritabanı işlemiyle (transaction) yapıldığı
/// için onaydan önceki kopma "kaydedilmedi", onay sırasındaki kopma "belirsiz" olarak bildirilir.
/// </summary>
public static class BaglantiHatasi
{
    /// <summary>
    /// SQL Server/SqlClient'ın bağlantı hataları: -2 zaman aşımı, -1/2/53 sunucuya ulaşılamadı, 64/121/233/10053/10054
    /// bağlantı koptu, 10060/10061/11001 ağ hatası, 4060 veritabanı açılamadı, 40613 veritabanı kullanılamıyor.
    /// </summary>
    private static readonly HashSet<int> BaglantiNumaralari = [-2, -1, 2, 53, 64, 121, 233, 4060, 10053, 10054, 10060, 10061, 11001, 40613];

    /// <summary>Hata (ya da iç hatalarından biri) bağlantı kopması/kurulamaması mı.</summary>
    public static bool Mi(Exception? hata)
    {
        for (var h = hata; h is not null; h = h.InnerException)
        {
            // 20 ve üstü önem derecesi SQL Server'da bağlantıyı kapatan hatalardır.
            if (h is SqlException sql && (sql.Class >= 20 || sql.Errors.Cast<SqlError>().Any(e => BaglantiNumaralari.Contains(e.Number))))
                return true;
        }

        return false;
    }

    /// <summary>Veritabanı işlemini onaylar; bağlantı onay sırasında koparsa sonuç belirsizdir.</summary>
    public static async Task OnaylaAsync(this IDbContextTransaction islem, CancellationToken iptal = default)
    {
        try
        {
            await islem.CommitAsync(iptal);
        }
        catch (Exception ex) when (Mi(ex))
        {
            throw new BaglantiKesildiException(kayitBelirsiz: true, ex);
        }
    }
}
