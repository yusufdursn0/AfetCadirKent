using AfetCadirKent.Business.Ayarlar;
using AfetCadirKent.Business.Ortak;
using AfetCadirKent.DataAccess;
using AfetCadirKent.Entities.Cadirlar;
using AfetCadirKent.Entities.Enumlar;
using AfetCadirKent.Entities.Ortak;
using AfetCadirKent.Tests.Altyapi;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using static AfetCadirKent.Tests.Altyapi.TestYardimcilari;

namespace AfetCadirKent.Tests.Business;

/// <summary>M14 program içinden yedek alma ve geri yükleme; kendi veritabanında (AfetCadirKent_Test_Yedek) çalışır.</summary>
[Collection(YedekKoleksiyonu.Ad)]
public sealed class YedeklemeServisiTestleri(YedekVeritabaniFixture fixture) : IDisposable
{
    private readonly string _klasor = Path.Combine(Path.GetTempPath(), "afet_yedek_test_" + Guid.NewGuid().ToString("N")[..8]);

    public void Dispose()
    {
        if (Directory.Exists(_klasor))
            Directory.Delete(_klasor, recursive: true);
    }

    [Fact]
    public async Task YedekAlinir_DosyaDogrulanir_VeIslemGecmisineYazilir()
    {
        var servis = await ServisAsync();
        var yol = Path.Combine(_klasor, servis.VarsayilanDosyaAdi());

        var bilgi = await servis.YedekAlAsync(yol);

        Assert.True(File.Exists(yol));
        Assert.Equal(YedekVeritabaniFixture.Ad, bilgi.VeritabaniAdi);
        Assert.True(bilgi.BoyutBayt > 0);
        var okunan = await servis.YedekBilgisiOkuAsync(yol);
        Assert.Equal(bilgi.YedekZamani, okunan.YedekZamani);
        var gecmis = await servis.GecmisiGetirAsync();
        Assert.Contains(gecmis, k => k.Islem == "Yedek alma" && k.Aciklama.Contains(yol));
    }

    [Fact]
    public async Task GeriYukleme_YedektekiDurumaDoner_OncesindeGuvenlikYedegiAlinir()
    {
        var servis = await ServisAsync();
        var yol = Path.Combine(_klasor, "once.bak");
        await servis.YedekAlAsync(yol);
        var kod = BenzersizBolgeKodu();
        await using (var db = fixture.YeniContext())
        {
            db.Bolgeler.Add(new Bolge { Kod = kod, Ad = "Yedekten sonra eklenen" });
            await db.SaveChangesAsync();
        }

        var guvenlikYedegi = await servis.GeriYukleAsync(yol);

        SqlConnection.ClearAllPools(); // geri yükleme kesilen bağlantıları havuzdan atar
        await using (var db = fixture.YeniContext())
            Assert.False(await db.Bolgeler.AnyAsync(b => b.Kod == kod));
        Assert.True(File.Exists(guvenlikYedegi));
        Assert.Contains("GeriYuklemeOncesi", guvenlikYedegi);
        Assert.Contains(await servis.GecmisiGetirAsync(), k => k.Islem == "Geri yükleme" && k.Aciklama.Contains(guvenlikYedegi));

        // Güvenlik yedeği gerçekten geri yüklemeden önceki durumu (eklenen bölgeyle) içerir.
        await servis.GeriYukleAsync(guvenlikYedegi);
        SqlConnection.ClearAllPools();
        await using (var db = fixture.YeniContext())
            Assert.True(await db.Bolgeler.AnyAsync(b => b.Kod == kod));
    }

    [Fact]
    public async Task YedekOlmayanDosya_AnlasilirHatayla_Reddedilir()
    {
        var servis = await ServisAsync();
        Directory.CreateDirectory(_klasor);
        var sahte = Path.Combine(_klasor, "sahte.bak");
        await File.WriteAllTextAsync(sahte, "bu bir yedek değil");

        var hata = await Assert.ThrowsAsync<IsKuraliException>(() => servis.GeriYukleAsync(sahte));
        Assert.Contains("geçerli bir Afet Çadır Kent yedeği değil", hata.Message);
        await Assert.ThrowsAsync<DogrulamaException>(() => servis.YedekAlAsync(Path.Combine(_klasor, "yedek.txt")));
        await Assert.ThrowsAsync<DogrulamaException>(() => servis.YedekBilgisiOkuAsync(Path.Combine(_klasor, "yok.bak")));
        await Assert.ThrowsAsync<DogrulamaException>(() => servis.YedekAlAsync("goreli.bak"));
    }

    [Theory]
    [InlineData(RolTuru.KayitGorevlisi)]
    [InlineData(RolTuru.DepoSorumlusu)]
    [InlineData(RolTuru.SahaGorevlisi)]
    public async Task YalnizcaAyarlarIzniOlan_YedekAlabilir(RolTuru rol)
    {
        var servis = Servis(OturumAc(rol));
        await Assert.ThrowsAsync<YetkisizIslemException>(() => servis.YedekAlAsync(Path.Combine(_klasor, "x.bak")));
        await Assert.ThrowsAsync<YetkisizIslemException>(() => servis.GeriYukleAsync(Path.Combine(_klasor, "x.bak")));
        Assert.False(Directory.Exists(_klasor));
    }

    private async Task<YedeklemeServisi> ServisAsync() => Servis(await fixture.KullaniciOturumuAsync(RolTuru.Koordinator));

    private YedeklemeServisi Servis(IOturum oturum) =>
        new(new ContextFabrikasi(fixture), fixture.OturumFabrikasi(), oturum, TimeProvider.System, new YedeklemeAyarlari { Klasor = _klasor });

    private sealed class ContextFabrikasi(TestVeritabaniTemel fixture) : IDbContextFactory<AfetDbContext>
    {
        public AfetDbContext CreateDbContext() => fixture.YeniContext();
    }
}
