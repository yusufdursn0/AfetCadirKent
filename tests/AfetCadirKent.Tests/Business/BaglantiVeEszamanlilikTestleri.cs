using System.Data.Common;
using AfetCadirKent.Business.Ortak;
using AfetCadirKent.DataAccess;
using AfetCadirKent.DataAccess.Depolar;
using AfetCadirKent.Entities.Cadirlar;
using AfetCadirKent.Entities.Ortak;
using AfetCadirKent.Tests.Altyapi;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using static AfetCadirKent.Tests.Altyapi.TestYardimcilari;

namespace AfetCadirKent.Tests.Business;

/// <summary>
/// M14: RowVersion çakışmasında anlaşılır mesaj; bağlantı kesilince işlemin kaydedilip kaydedilmediğinin açıkça bildirilmesi.
/// Bağlantı kopması, test veritabanındaki oturum başka bir bağlantıdan KILL ile sonlandırılarak gerçekten oluşturulur.
/// </summary>
[Collection(VeritabaniKoleksiyonu.Ad)]
public class BaglantiVeEszamanlilikTestleri(VeritabaniFixture fixture)
{
    [Fact]
    public async Task AyniCadirEsZamanliIkiAileyeVerilemez_IkinciyeAnlasilirMesaj()
    {
        var cadirId = await TestCadiriAsync(kapasite: 4);
        var fabrika = fixture.OturumFabrikasi();

        await using var birinci = fabrika.Ac();
        await using var ikinci = fabrika.Ac();
        var c1 = await birinci.Repo<Cadir>().BulAsync(cadirId);
        var c2 = await ikinci.Repo<Cadir>().BulAsync(cadirId);
        c1!.Yerlestir(3);
        c2!.Yerlestir(3); // ikisi de çadırı boş gördü; ikisi birden kaydedilse kapasite aşılırdı

        await birinci.GuvenliKaydetAsync();
        try
        {
            var hata = await Assert.ThrowsAsync<EszamanlilikException>(() => ikinci.GuvenliKaydetAsync());
            Assert.Contains("başka bir kullanıcı", hata.Message);
            Assert.Contains("yenilendi", hata.Message);
            Assert.Equal(3, await DolulukAsync(cadirId));
        }
        finally
        {
            // Yerleşim kaydı olmayan doluluk, demo verisi tutarlılık testini bozmasın.
            c1.Bosalt(3);
            await birinci.GuvenliKaydetAsync();
        }
    }

    [Fact]
    public async Task SunucuyaUlasilamazsa_KaydedilmediBildirilir()
    {
        var baglanti = new SqlConnectionStringBuilder(fixture.BaglantiDizesi)
        {
            DataSource = "tcp:127.0.0.1,1", // dinlenmeyen port: bağlantı kurulamaz
            ConnectTimeout = 2,
            Pooling = false,
        }.ConnectionString;
        await using var veri = new VeriOturumu(new AfetDbContext(
            new DbContextOptionsBuilder<AfetDbContext>().UseSqlServer(baglanti).Options));
        veri.Repo<Bolge>().Ekle(new Bolge { Kod = BenzersizBolgeKodu(), Ad = "Ulaşılamayan sunucu" });

        var hata = await Assert.ThrowsAsync<BaglantiKesildiException>(() => veri.GuvenliKaydetAsync());

        Assert.False(hata.KayitBelirsiz);
        Assert.Contains("KAYDEDİLMEDİ", hata.Message);
        Assert.True(BaglantiHatasi.Mi(hata.InnerException));
    }

    [Fact]
    public async Task KayitSirasindaBaglantiKoparsa_KaydedilmediBildirilir_VeVeriYazilmaz()
    {
        var kod = BenzersizBolgeKodu();
        var kesici = new BaglantiKesici(fixture.BaglantiDizesi, komutIcerirse: "INSERT INTO [Bolgeler]");
        await using var veri = KesiciliOturum(kesici);
        veri.Repo<Bolge>().Ekle(new Bolge { Kod = kod, Ad = "Kopma testi" });

        var hata = await Assert.ThrowsAsync<BaglantiKesildiException>(() => veri.GuvenliKaydetAsync());

        Assert.True(kesici.Kesti);
        Assert.False(hata.KayitBelirsiz);
        Assert.False(await BolgeVarMiAsync(kod));
    }

    [Fact]
    public async Task OnaySirasindaBaglantiKoparsa_SonucBelirsizBildirilir()
    {
        var kod = BenzersizBolgeKodu();
        var kesici = new BaglantiKesici(fixture.BaglantiDizesi, onaydaKes: true);
        await using var veri = KesiciliOturum(kesici);
        veri.Repo<Bolge>().Ekle(new Bolge { Kod = kod, Ad = "Onay kopma testi" });

        var hata = await Assert.ThrowsAsync<BaglantiKesildiException>(() => veri.GuvenliKaydetAsync());

        Assert.True(kesici.Kesti);
        Assert.True(hata.KayitBelirsiz);
        Assert.Contains("doğrulanamadı", hata.Message);
        Assert.Contains("listeyi yenileyip", hata.Message);
        Assert.False(await BolgeVarMiAsync(kod)); // sunucu onaylanmamış işlemi geri aldı; kullanıcı listeden görür
    }

    [Fact]
    public void BaglantiDisiHatalar_BaglantiHatasiSayilmaz()
    {
        Assert.False(BaglantiHatasi.Mi(new IsKuraliException("kural")));
        Assert.False(BaglantiHatasi.Mi(new InvalidOperationException("başka", new TimeoutException())));
        Assert.False(BaglantiHatasi.Mi(null));
    }

    private VeriOturumu KesiciliOturum(BaglantiKesici kesici)
    {
        var baglanti = new SqlConnectionStringBuilder(fixture.BaglantiDizesi) { Pooling = false }.ConnectionString;
        return new VeriOturumu(new AfetDbContext(new DbContextOptionsBuilder<AfetDbContext>()
            .UseSqlServer(baglanti).AddInterceptors(kesici).Options));
    }

    private async Task<int> TestCadiriAsync(int kapasite)
    {
        await using var db = fixture.YeniContext();
        var cadir = new Cadir { Bolge = new Bolge { Kod = BenzersizBolgeKodu(), Ad = "Eşzamanlılık testi" }, Sira = 1, Numara = 1, Kapasite = kapasite };
        db.Cadirlar.Add(cadir);
        await db.SaveChangesAsync();
        return cadir.Id;
    }

    private async Task<int> DolulukAsync(int cadirId)
    {
        await using var db = fixture.YeniContext();
        return await db.Cadirlar.Where(c => c.Id == cadirId).Select(c => c.Doluluk).SingleAsync();
    }

    private async Task<bool> BolgeVarMiAsync(string kod)
    {
        await using var db = fixture.YeniContext();
        return await db.Bolgeler.AnyAsync(b => b.Kod == kod);
    }

    /// <summary>
    /// Belirtilen komut çalışmadan hemen önce (ya da işlem onaylanırken) EF'in kullandığı veritabanı oturumunu ayrı bir
    /// bağlantıdan KILL ile sonlandırır; gerçek bir bağlantı kopmasını taklit eder.
    /// </summary>
    private sealed class BaglantiKesici(string baglantiDizesi, string? komutIcerirse = null, bool onaydaKes = false)
        : DbCommandInterceptor, IDbTransactionInterceptor
    {
        public bool Kesti { get; private set; }

        public override async ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,
            CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        {
            if (komutIcerirse is not null && command.CommandText.Contains(komutIcerirse))
                await KesAsync(command.Connection!);
            return result;
        }

        public async ValueTask<InterceptionResult> TransactionCommittingAsync(DbTransaction transaction, TransactionEventData eventData,
            InterceptionResult result, CancellationToken cancellationToken = default)
        {
            if (onaydaKes)
                await KesAsync(transaction.Connection!);
            return result;
        }

        private async Task KesAsync(DbConnection hedef)
        {
            if (Kesti)
                return;
            var oturumNo = ((SqlConnection)hedef).ServerProcessId;
            await using var yonetici = new SqlConnection(new SqlConnectionStringBuilder(baglantiDizesi) { Pooling = false }.ConnectionString);
            await yonetici.OpenAsync();
            await using var komut = new SqlCommand($"KILL {oturumNo}", yonetici);
            await komut.ExecuteNonQueryAsync();
            Kesti = true;
        }
    }
}
