using AfetCadirKent.Business.Ortak;
using DevExpress.XtraSplashScreen;

namespace AfetCadirKent.UI.Altyapi;

/// <summary>
/// Uzun işlemlerde bekleme göstergesi ve hata yönetimi (CLAUDE.md 4.5 "Loading/Error state"). İşlem sürerken kontrolün
/// üzerine yarı saydam bekleme katmanı çizilir; kullanıcı aynı butona ikinci kez basamaz, arayüz donmaz.
/// </summary>
public static class Bekleme
{
    /// <returns>İşlem hatasız bittiyse true; hata kullanıcıya gösterildiyse false.</returns>
    public static async Task<bool> CalistirAsync(Control kaplanacak, Func<Task> islem)
    {
        IOverlaySplashScreenHandle? katman = null;
        try
        {
            if (kaplanacak.IsHandleCreated && kaplanacak.Visible)
                katman = SplashScreenManager.ShowOverlayForm(kaplanacak);
            await islem();
            return true;
        }
        catch (Exception ex)
        {
            if (katman is not null)
            {
                SplashScreenManager.CloseOverlayForm(katman);
                katman = null;
            }

            var form = kaplanacak.FindForm();
            HataYonetimi.Goster(form, ex);
            // Çakışmada (RowVersion) ekran güncel veriyle yenilenir; kullanıcı son durumu görüp yeniden dener (M14).
            if (ex is EszamanlilikException && form is IYenilenebilirEkran ekran)
                await YenileAsync(form, ekran);
            return false;
        }
        finally
        {
            if (katman is not null)
                SplashScreenManager.CloseOverlayForm(katman);
        }
    }

    private static async Task YenileAsync(Form form, IYenilenebilirEkran ekran)
    {
        try
        {
            await ekran.EkraniYenileAsync();
        }
        catch (Exception ex)
        {
            HataYonetimi.Goster(form, ex);
        }
    }
}

/// <summary>
/// Kayıt değiştiren ekranlar: eşzamanlılık çakışmasından sonra <see cref="Bekleme"/> bu ekranı güncel veriyle
/// yeniden yükler, böylece "Liste yenilendi" mesajı gerçekten doğru olur.
/// </summary>
public interface IYenilenebilirEkran
{
    Task EkraniYenileAsync();
}
