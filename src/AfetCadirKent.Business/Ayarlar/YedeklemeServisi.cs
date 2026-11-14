using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AfetCadirKent.Business.Ayarlar;

/// <summary>appsettings.json → Uygulama:YedekKlasoru. Boşsa kullanıcı klasöründeki "AfetCadirKent Yedekleri" önerilir.</summary>
public sealed class YedeklemeAyarlari
{
    public string? Klasor { get; init; }

    /// <summary>
    /// Önerilen yedek klasörü. Belgeler çoğu bilgisayarda OneDrive ile eşitlendiği için varsayılan kullanıcı klasörüdür;
    /// kişisel ve sağlık bilgisi içeren yedek kendiliğinden buluta gitmesin.
    /// </summary>
    public string VarsayilanKlasor => string.IsNullOrWhiteSpace(Klasor)
        ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "AfetCadirKent Yedekleri")
        : Klasor;
}

/// <summary>Bir yedek dosyasının başlık bilgisi (geri yüklemeden önce kullanıcıya gösterilir).</summary>
public sealed record YedekBilgisi(string DosyaYolu, string VeritabaniAdi, DateTime YedekZamani, long BoyutBayt);

/// <summary>Ayarlar → Yedekleme sekmesindeki geçmiş satırı (işlem geçmişinden).</summary>
public sealed record YedekKaydi(DateTime Zaman, string Islem, string KullaniciAdi, string Aciklama);

public interface IYedeklemeServisi
{
    /// <summary>Yedek kaydetme/açma penceresinin başlangıç klasörü (ayar dosyasından).</summary>
    string VarsayilanKlasor { get; }

    /// <summary>Önerilen yedek dosya adı (tarih ve saatli).</summary>
    string VarsayilanDosyaAdi(string onEk = "AfetCadirKent");

    /// <summary>Veritabanının tam yedeğini verilen .bak dosyasına alır ve yedeğin okunabildiğini doğrular.</summary>
    Task<YedekBilgisi> YedekAlAsync(string dosyaYolu, CancellationToken iptal = default);

    /// <summary>Yedek dosyasının başlığını okur; dosya geçerli bir SQL Server yedeği değilse anlaşılır hata verir.</summary>
    Task<YedekBilgisi> YedekBilgisiOkuAsync(string dosyaYolu, CancellationToken iptal = default);

    /// <summary>
    /// Önce mevcut durumun güvenlik yedeğini alır, sonra veritabanını yedekten geri yükler ve şemayı günceller.
    /// Geri yükleme sırasında diğer bağlantılar kesilir; uygulama ardından yeniden başlatılmalıdır.
    /// </summary>
    /// <returns>Geri yüklemeden önce alınan güvenlik yedeğinin yolu.</returns>
    Task<string> GeriYukleAsync(string dosyaYolu, CancellationToken iptal = default);

    /// <summary>Son yedek alma/geri yükleme işlemleri (en yeni önce).</summary>
    Task<IReadOnlyList<YedekKaydi>> GecmisiGetirAsync(int enFazla = 50, CancellationToken iptal = default);
}

/// <summary>
/// Program içinden yedek alma ve geri yükleme (şartname M14, Ayarlar ekranı). SQL Server'ın BACKUP/RESTORE komutlarını
/// uygulamanın kendi bağlantı dizesiyle çalıştırır; yalnızca Ayarlar değiştirme izni olan (Koordinatör) kullanabilir.
/// </summary>
public class YedeklemeServisi(IDbContextFactory<AfetDbContext> contextFabrikasi, IVeriOturumuFabrikasi veriFabrikasi, IOturum oturum,
    TimeProvider zaman, YedeklemeAyarlari ayarlar) : IYedeklemeServisi
{
    /// <summary>İşlem geçmişinde yedek kayıtlarının varlık adı.</summary>
    public const string VarlikAdi = "Veritabani";

    /// <summary>Büyük veritabanlarında yedek/geri yükleme varsayılan 30 saniyelik komut süresini aşabilir.</summary>
    private const int KomutSuresiSaniye = 600;

    public string VarsayilanKlasor => ayarlar.VarsayilanKlasor;

    public string VarsayilanDosyaAdi(string onEk = "AfetCadirKent") => $"{onEk}_{zaman.Simdi():yyyyMMdd_HHmmss}.bak";

    public async Task<YedekBilgisi> YedekAlAsync(string dosyaYolu, CancellationToken iptal = default)
    {
        oturum.IzinGerekli(Modul.Ayarlar, Izin.Degistirme);
        var yol = DosyaYolunuDogrula(dosyaYolu);
        Directory.CreateDirectory(Path.GetDirectoryName(yol)!);

        var bilgi = await YedekleAsync(yol, iptal);
        await GecmiseYazAsync($"Yedek alındı: {yol} ({BoyutMetni(bilgi.BoyutBayt)}).", iptal);
        return bilgi;
    }

    public async Task<YedekBilgisi> YedekBilgisiOkuAsync(string dosyaYolu, CancellationToken iptal = default)
    {
        oturum.IzinGerekli(Modul.Ayarlar, Izin.Degistirme);
        var yol = MevcutDosyayiDogrula(dosyaYolu);
        await using var baglanti = await BaglantiAcAsync("master", iptal);
        return await BaslikOkuAsync(baglanti, yol, iptal);
    }

    public async Task<string> GeriYukleAsync(string dosyaYolu, CancellationToken iptal = default)
    {
        oturum.IzinGerekli(Modul.Ayarlar, Izin.Degistirme);
        var yol = MevcutDosyayiDogrula(dosyaYolu);
        var veritabani = VeritabaniAdi();

        string guvenlikYedegi;
        await using (var baglanti = await BaglantiAcAsync("master", iptal))
        {
            var yedek = await BaslikOkuAsync(baglanti, yol, iptal);
            var tasimalar = await TasimalariHazirlaAsync(baglanti, yol, veritabani, iptal);

            // Yanlış dosya seçildiyse ya da yedek bozuksa dönüş yolu kalsın: önce mevcut durum yedeklenir.
            guvenlikYedegi = BosDosyaYolu(Path.Combine(Path.GetDirectoryName(yol)!, VarsayilanDosyaAdi("AfetCadirKent_GeriYuklemeOncesi")));
            await YedekleAsync(guvenlikYedegi, iptal);

            SqlConnection.ClearAllPools(); // uygulamanın kendi boştaki bağlantıları veritabanını tutmasın
            var ad = Ad(veritabani);
            await CalistirAsync(baglanti, $"ALTER DATABASE {ad} SET SINGLE_USER WITH ROLLBACK IMMEDIATE;", iptal);
            try
            {
                await CalistirAsync(baglanti, $"RESTORE DATABASE {ad} FROM DISK = @yol WITH REPLACE, RECOVERY{tasimalar};", iptal,
                    new SqlParameter("@yol", yol));
            }
            finally
            {
                await CalistirAsync(baglanti, $"ALTER DATABASE {ad} SET MULTI_USER;", CancellationToken.None);
            }

            SqlConnection.ClearAllPools();

            // Eski sürümde alınmış yedek, uygulamanın şemasına yükseltilir.
            await using (var db = await contextFabrikasi.CreateDbContextAsync(iptal))
                await db.Database.MigrateAsync(iptal);

            await GecmiseYazAsync($"Veritabanı yedekten geri yüklendi: {yol} (yedek zamanı {yedek.YedekZamani:dd.MM.yyyy HH:mm}). " +
                                  $"Önceki durumun yedeği: {guvenlikYedegi}.", iptal, kullaniciVarsa: true);
        }

        return guvenlikYedegi;
    }

    public async Task<IReadOnlyList<YedekKaydi>> GecmisiGetirAsync(int enFazla = 50, CancellationToken iptal = default)
    {
        oturum.IzinGerekli(Modul.Ayarlar, Izin.Gorme);
        await using var veri = veriFabrikasi.Ac();
        var kayitlar = await veri.Repo<IslemKaydi>().Sorgu().AsNoTracking()
            .Where(k => k.VarlikAdi == VarlikAdi)
            .OrderByDescending(k => k.Zaman).ThenByDescending(k => k.Id)
            .Take(enFazla)
            .ToListAsync(iptal);
        return kayitlar.Select(k => new YedekKaydi(k.Zaman, k.Aciklama.StartsWith("Veritabanı yedekten") ? "Geri yükleme" : "Yedek alma",
            k.KullaniciAdi, k.Aciklama)).ToList();
    }

    private async Task<YedekBilgisi> YedekleAsync(string yol, CancellationToken iptal)
    {
        var veritabani = VeritabaniAdi();
        await using var baglanti = await BaglantiAcAsync("master", iptal);
        await CalistirAsync(baglanti,
            $"BACKUP DATABASE {Ad(veritabani)} TO DISK = @yol WITH INIT, FORMAT, CHECKSUM, NAME = @ad;", iptal,
            new SqlParameter("@yol", yol), new SqlParameter("@ad", $"Afet Çadır Kent yedeği ({zaman.Simdi():dd.MM.yyyy HH:mm})"));
        await CalistirAsync(baglanti, "RESTORE VERIFYONLY FROM DISK = @yol WITH CHECKSUM;", iptal, new SqlParameter("@yol", yol));
        return await BaslikOkuAsync(baglanti, yol, iptal);
    }

    private static async Task<YedekBilgisi> BaslikOkuAsync(SqlConnection baglanti, string yol, CancellationToken iptal)
    {
        try
        {
            await using var komut = Komut(baglanti, "RESTORE HEADERONLY FROM DISK = @yol;", new SqlParameter("@yol", yol));
            await using var okuyucu = await komut.ExecuteReaderAsync(iptal);
            if (!await okuyucu.ReadAsync(iptal))
                throw new IsKuraliException("Seçilen dosyada yedek bulunamadı.");
            var tur = Convert.ToInt32(okuyucu["BackupType"]);
            if (tur != 1)
                throw new IsKuraliException("Seçilen dosya tam veritabanı yedeği değil; yalnızca bu ekrandan alınan yedekler geri yüklenebilir.");
            return new YedekBilgisi(yol, (string)okuyucu["DatabaseName"], (DateTime)okuyucu["BackupFinishDate"], new FileInfo(yol).Length);
        }
        catch (SqlException ex) when (!BaglantiHatasi.Mi(ex))
        {
            throw new IsKuraliException("Seçilen dosya okunamadı; geçerli bir Afet Çadır Kent yedeği değil ya da bozuk.", ex);
        }
    }

    /// <summary>
    /// Yedek başka bir veritabanından (ör. başka bilgisayar) alınmış olabilir; dosyaları bu veritabanının mevcut
    /// veri/log dosyalarının yerine yazmak için RESTORE ... MOVE seçenekleri hazırlanır.
    /// </summary>
    private static async Task<string> TasimalariHazirlaAsync(SqlConnection baglanti, string yol, string veritabani, CancellationToken iptal)
    {
        var mevcut = new Dictionary<string, string>(); // tür (D/L) → fiziksel dosya
        await using (var komut = Komut(baglanti,
            "SELECT type_desc, physical_name FROM sys.master_files WHERE database_id = DB_ID(@db) ORDER BY file_id;",
            new SqlParameter("@db", veritabani)))
        await using (var okuyucu = await komut.ExecuteReaderAsync(iptal))
        {
            while (await okuyucu.ReadAsync(iptal))
                mevcut.TryAdd(okuyucu.GetString(0) == "LOG" ? "L" : "D", okuyucu.GetString(1));
        }

        if (mevcut.Count == 0)
            return ""; // veritabanı yoksa yedekteki yollar kullanılır

        var tasimalar = new List<string>();
        await using (var komut = Komut(baglanti, "RESTORE FILELISTONLY FROM DISK = @yol;", new SqlParameter("@yol", yol)))
        await using (var okuyucu = await komut.ExecuteReaderAsync(iptal))
        {
            var kullanilan = new HashSet<string>();
            while (await okuyucu.ReadAsync(iptal))
            {
                var tur = ((string)okuyucu["Type"]).Trim();
                if (!mevcut.TryGetValue(tur, out var hedef) || !kullanilan.Add(tur))
                    throw new IsKuraliException("Yedekteki dosya yapısı bu veritabanıyla uyumlu değil; geri yükleme yapılmadı.");
                tasimalar.Add($", MOVE N'{((string)okuyucu["LogicalName"]).Replace("'", "''")}' TO N'{hedef.Replace("'", "''")}'");
            }
        }

        return string.Concat(tasimalar);
    }

    private async Task GecmiseYazAsync(string aciklama, CancellationToken iptal, bool kullaniciVarsa = false)
    {
        await using var veri = veriFabrikasi.Ac();
        var kullaniciId = oturum.KullaniciId;
        // Geri yüklenen yedekte bu kullanıcı olmayabilir; kayıt yine de kullanıcı adıyla yazılır.
        if (kullaniciVarsa && kullaniciId is { } id && !await veri.Repo<Gorevli>().VarMiAsync(g => g.Id == id, iptal))
            kullaniciId = null;
        veri.Repo<IslemKaydi>().Ekle(new IslemKaydi
        {
            Zaman = zaman.Simdi(), KullaniciId = kullaniciId, KullaniciAdi = oturum.Kullanici?.KullaniciAdi ?? "sistem",
            IslemTuru = IslemTuru.Diger, VarlikAdi = VarlikAdi, Aciklama = aciklama.Kisalt(2000),
        });
        await veri.GuvenliKaydetAsync(iptal);
    }

    private string VeritabaniAdi()
    {
        using var db = contextFabrikasi.CreateDbContext();
        var ad = new SqlConnectionStringBuilder(db.Database.GetConnectionString()).InitialCatalog;
        return string.IsNullOrWhiteSpace(ad) ? throw new IsKuraliException("Bağlantı ayarında veritabanı adı yok; yedekleme yapılamaz.") : ad;
    }

    private async Task<SqlConnection> BaglantiAcAsync(string veritabani, CancellationToken iptal)
    {
        await using var db = await contextFabrikasi.CreateDbContextAsync(iptal);
        var baglanti = new SqlConnection(new SqlConnectionStringBuilder(db.Database.GetConnectionString())
        {
            InitialCatalog = veritabani, Pooling = false,
        }.ConnectionString);
        await baglanti.OpenAsync(iptal);
        return baglanti;
    }

    private static async Task CalistirAsync(SqlConnection baglanti, string sql, CancellationToken iptal, params SqlParameter[] parametreler)
    {
        await using var komut = Komut(baglanti, sql, parametreler);
        await komut.ExecuteNonQueryAsync(iptal);
    }

    private static SqlCommand Komut(SqlConnection baglanti, string sql, params SqlParameter[] parametreler)
    {
        var komut = new SqlCommand(sql, baglanti) { CommandTimeout = KomutSuresiSaniye };
        komut.Parameters.AddRange(parametreler);
        return komut;
    }

    /// <summary>Veritabanı adı parametre olamaz; köşeli parantezle güvenli biçimde yazılır.</summary>
    private static string Ad(string veritabani) => $"[{veritabani.Replace("]", "]]")}]";

    private static string DosyaYolunuDogrula(string dosyaYolu)
    {
        if (string.IsNullOrWhiteSpace(dosyaYolu) || !Path.IsPathFullyQualified(dosyaYolu))
            throw new DogrulamaException("Yedek dosyasının tam yolunu seçin.");
        if (!string.Equals(Path.GetExtension(dosyaYolu), ".bak", StringComparison.OrdinalIgnoreCase))
            throw new DogrulamaException("Yedek dosyasının uzantısı .bak olmalıdır.");
        return Path.GetFullPath(dosyaYolu);
    }

    /// <summary>
    /// Var olan bir dosyanın (özellikle geri yüklenecek yedeğin) üzerine yazılmasın diye adın sonuna sıra numarası ekler.
    /// </summary>
    private static string BosDosyaYolu(string yol)
    {
        var aday = yol;
        for (var i = 2; File.Exists(aday); i++)
            aday = Path.Combine(Path.GetDirectoryName(yol)!, $"{Path.GetFileNameWithoutExtension(yol)}_{i}{Path.GetExtension(yol)}");
        return aday;
    }

    private static string MevcutDosyayiDogrula(string dosyaYolu)
    {
        var yol = DosyaYolunuDogrula(dosyaYolu);
        return File.Exists(yol) ? yol : throw new DogrulamaException("Seçilen yedek dosyası bulunamadı.");
    }

    public static string BoyutMetni(long bayt) => bayt >= 1024 * 1024 ? $"{bayt / 1024d / 1024d:0.0} MB" : $"{Math.Max(1, bayt / 1024)} KB";
}
