using System.Text.RegularExpressions;
using AfetCadirKent.Business.AnaEkran;
using AfetCadirKent.Business.DagitimYonetimi;
using AfetCadirKent.Business.DepoYonetimi;
using AfetCadirKent.Business.Ortak;
using AfetCadirKent.Business.YapayZeka;
using AfetCadirKent.Entities.Enumlar;
using AfetCadirKent.UI.Altyapi;
using DevExpress.Images;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGauges.Core.Base;
using DevExpress.XtraGauges.Core.Drawing;
using DevExpress.XtraGauges.Core.Model;
using DevExpress.XtraGauges.Win.Gauges.Circular;
using LayoutVisibility = DevExpress.XtraLayout.Utils.LayoutVisibility;

namespace AfetCadirKent.UI.Formlar;

/// <summary>
/// Ekran 3 – Ana ekran: Ribbon menü ve özet göstergeler (REQ-160, REQ-202). Görünüm K-095: solda simgeli menü, üstte gösterge
/// kutucukları, yatak doluluğu göstergesi, stok yeterlilik grafiği, "Şimdi yapılacaklar" listesi ve yapay zeka özeti.
/// Göstergeler ve menü öğeleri oturumdaki rolün izinlerine göre gösterilir (K-081); Business her işlemde izni ayrıca kontrol eder.
/// "Şimdi yapılacaklar" yeni bir iş kuralı değildir: ana ekran özetindeki bilgilerin (bekleme listesi, stok uyarıları,
/// açık talepler) ilgili ekrana götüren satırlar olarak gösterilmesidir.
/// </summary>
public partial class AnaForm : RibbonForm
{
    /// <summary>
    /// "Şimdi yapılacaklar" satırı: modül etiketi ve modül rengi, durum rengi (soldaki şerit: kırmızı sorun, turuncu dikkat, gri
    /// bilgi), başlık, ayrıntı, düğme metni ve açılacak ekranın menü öğesi.
    /// </summary>
    private sealed record IsSatiri(string Modul, Color ModulRengi, Color Durum, string Baslik, string Ayrinti, string Eylem, BarButtonItem Ekran);

    /// <summary>Stok grafiğinde aynı anda görünen ürün sayısı; fazlası grafik kaydırılarak görülür (hiçbir ürün dışarıda kalmaz).</summary>
    private const int GrafiktekiUrunSayisi = 7;

    /// <summary>Kritik seviyenin bu katından fazla stok grafikte çubuğun sonuna sığdırılır (etikette gerçek miktar yazar).</summary>
    private const double GrafikUstKat = 3;

    /// <summary>Stok grafiğindeki ürünler, eksendeki sırayla (en riskli sonda, grafikte en üstte); fare tekerleğiyle kaydırmak için.</summary>
    private List<string> _grafikUrunleri = [];

    /// <summary>Stok grafiğinde görünen ilk (en alttaki) ürünün <see cref="_grafikUrunleri"/> içindeki sırası.</summary>
    private int _grafikIlk;

    private readonly IOturum _oturum;
    private readonly IAnaEkranServisi _anaEkranServisi;
    private readonly IGunlukOzetServisi _gunlukOzetServisi;
    private readonly IDagitimServisi _dagitimServisi;
    private readonly IStokServisi _stokServisi;
    private readonly FormAcici _formAcici;
    private readonly RibbonYetkileri _yetkiler = new();
    private readonly ArcScaleComponent _dolulukOlcegi;
    private bool _uyariGosterildi;

    public AnaForm(IOturum oturum, IAnaEkranServisi anaEkranServisi, IGunlukOzetServisi gunlukOzetServisi,
        IDagitimServisi dagitimServisi, IStokServisi stokServisi, FormAcici formAcici)
    {
        InitializeComponent();
        _oturum = oturum;
        _anaEkranServisi = anaEkranServisi;
        _gunlukOzetServisi = gunlukOzetServisi;
        _dagitimServisi = dagitimServisi;
        _stokServisi = stokServisi;
        _formAcici = formAcici;

        SimgeAta(bbiYenile, "svgimages/icon%20builder/actions_refresh.svg");
        SimgeAta(bbiGunlukOzet, "svgimages/snap/summary.svg");
        SimgeAta(bbiParolaDegistir, "svgimages/xaf/action_security_changepassword.svg");
        SimgeAta(bbiOturumuKapat, "svgimages/xaf/action_logoff.svg");
        SimgeAta(bbiAileKayit, "svgimages/business%20objects/bo_customer.svg");
        SimgeAta(bbiKisiListesi, "svgimages/business%20objects/bo_employee.svg");
        SimgeAta(bbiCadirPlani, "svgimages/dashboards/treemap.svg");
        SimgeAta(bbiBeklemeListesi, "svgimages/business%20objects/bo_task.svg");
        SimgeAta(bbiUrunTanimlari, "svgimages/business%20objects/bo_product.svg");
        SimgeAta(bbiStokGirisi, "svgimages/scheduling/import.svg");
        SimgeAta(bbiStokDurumu, "svgimages/business%20objects/bo_list.svg");
        SimgeAta(bbiDagitim, "svgimages/icon%20builder/shopping_delivery.svg");
        SimgeAta(bbiTalepler, "svgimages/outlook%20inspired/employeetasklist.svg");
        SimgeAta(bbiYakinBulma, "svgimages/xaf/action_search.svg");
        SimgeAta(bbiIslemGecmisi, "svgimages/business%20objects/bo_audit_changehistory.svg");
        SimgeAta(bbiGonulluler, "svgimages/business%20objects/bo_employee.svg");
        SimgeAta(bbiRaporlar, "svgimages/business%20objects/bo_report.svg");
        SimgeAta(bbiAyarlar, "svgimages/setup/properties.svg");

        _dolulukOlcegi = DolulukGostergesiOlustur();
        StokGrafiginiHazirla();

        // Rol bazlı menü: sonraki ekranlar eklendikçe Ribbon öğeleri burada izinleriyle eşlenir.
        _yetkiler.Rol(bbiGunlukOzet, RolTuru.Koordinator)
            .Izin(bbiAileKayit, Modul.Kayit, Izin.Gorme)
            .Izin(bbiKisiListesi, Modul.Kayit, Izin.Gorme)
            .Izin(bbiCadirPlani, Modul.Cadir, Izin.Gorme)
            .Izin(bbiBeklemeListesi, Modul.Cadir, Izin.Gorme)
            .Izin(bbiUrunTanimlari, Modul.Depo, Izin.Gorme)
            .Izin(bbiStokGirisi, Modul.Depo, Izin.Degistirme)
            .Izin(bbiStokDurumu, Modul.Depo, Izin.Gorme)
            .Izin(bbiDagitim, Modul.Dagitim, Izin.Gorme)
            .Izin(bbiTalepler, Modul.Talep, Izin.Gorme)
            .Izin(bbiYakinBulma, Modul.YakinBulma, Izin.Gorme)
            .Izin(bbiIslemGecmisi, Modul.IslemGecmisi, Izin.Gorme)
            .Izin(bbiGonulluler, Modul.Gonullu, Izin.Gorme)
            // Raporlar: herhangi bir modülde rapor izni olan (Koordinatör, Depo sorumlusu); ekran yalnızca izinli raporları sunar.
            .Kural(bbiRaporlar, o => new[] { Modul.Dagitim, Modul.Depo, Modul.Kayit, Modul.Talep }.Any(m => o.IzinVarMi(m, Izin.Rapor)))
            .Kural(bbiAyarlar, o => new[] { Modul.KullaniciYonetimi, Modul.Ayarlar, Modul.Duyuru }.Any(m => o.IzinVarMi(m, Izin.Gorme)));
        _yetkiler.Uygula(ribbonControl, _oturum);
        ribbonControl.SelectedPage = ribbonPageAnaSayfa;
        MenuyuOlustur();

        var kullanici = _oturum.Kullanici;
        bsiKullanici.Caption = kullanici is null ? "" : $"Kullanıcı: {kullanici.AdSoyad} ({_oturum.Rol?.Metin()})";
        BaslikGoster(null);
    }

    /// <summary>Kullanıcı "Oturumu kapat" dediyse true: uygulama kapanmaz, giriş ekranına döner.</summary>
    public bool OturumKapatildi { get; private set; }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        await OncekiGunleriKapatAsync();
        await YenileAsync();
    }

    /// <summary>Simgeler tek renk (yazı rengi) çizilir: menü ve Ribbon renk kalabalığı yapmaz (K-096).</summary>
    private static void SimgeAta(BarButtonItem oge, string yol)
    {
        oge.ImageOptions.SvgImage = Gorunum.TekRenk(ImageResourceCache.Default.GetSvgImage(yol), Gorunum.Simge);
    }

    // ---------------------------------------------------------------- sol menü

    /// <summary>
    /// Sol menü Ribbon öğelerinin aynısını gösterir: her menü öğesi bir Ribbon düğmesine bağlıdır, tıklanınca o düğme çalışır.
    /// Böylece izin kuralı tek yerde (Ribbon öğeleri) kalır; görünmeyen düğmenin menü öğesi de görünmez.
    /// </summary>
    private void MenuyuOlustur()
    {
        (string grup, string simge, BarButtonItem[] ogeler)[] yapi =
        [
            ("Kayıt", "svgimages/business%20objects/bo_customer.svg", [bbiAileKayit, bbiKisiListesi, bbiYakinBulma]),
            ("Çadır", "svgimages/dashboards/treemap.svg", [bbiCadirPlani, bbiBeklemeListesi]),
            ("Depo", "svgimages/business%20objects/bo_product.svg", [bbiUrunTanimlari, bbiStokGirisi, bbiStokDurumu]),
            ("Dağıtım", "", [bbiDagitim]),
            ("Talepler", "", [bbiTalepler]),
            ("Gönüllüler", "", [bbiGonulluler]),
            ("Raporlar", "", [bbiRaporlar]),
            ("Yönetim", "svgimages/setup/properties.svg", [bbiAyarlar, bbiIslemGecmisi]),
        ];

        accordionMenu.BeginUpdate();
        try
        {
            var anaSayfa = MenuOgesi("Ana sayfa", Gorunum.TekRenk(ImageResourceCache.Default.GetSvgImage("svgimages/icon%20builder/actions_home.svg"), Gorunum.Simge), null);
            accordionMenu.Elements.Add(anaSayfa);
            foreach (var (grup, simge, ogeler) in yapi)
            {
                var gorunenler = ogeler.Where(o => o.Visibility != BarItemVisibility.Never).ToList();
                if (gorunenler.Count == 0)
                    continue;
                if (ogeler.Length == 1)
                {
                    accordionMenu.Elements.Add(MenuOgesi(grup, ogeler[0].ImageOptions.SvgImage, ogeler[0]));
                    continue;
                }

                var g = new AccordionControlElement { Text = grup, Style = ElementStyle.Group, Expanded = true };
                g.ImageOptions.SvgImage = Gorunum.TekRenk(ImageResourceCache.Default.GetSvgImage(simge), Gorunum.Simge);
                g.ImageOptions.SvgImageSize = new Size(22, 22);
                foreach (var oge in gorunenler)
                    g.Elements.Add(MenuOgesi(oge.Caption, oge.ImageOptions.SvgImage, oge));
                accordionMenu.Elements.Add(g);
            }
            accordionMenu.SelectedElement = anaSayfa;
        }
        finally
        {
            accordionMenu.EndUpdate();
        }
    }

    private static AccordionControlElement MenuOgesi(string metin, DevExpress.Utils.Svg.SvgImage? simge, BarButtonItem? ekran)
    {
        var oge = new AccordionControlElement { Text = metin, Style = ElementStyle.Item, Tag = ekran };
        oge.ImageOptions.SvgImage = simge;
        oge.ImageOptions.SvgImageSize = new Size(20, 20);
        return oge;
    }

    private async void accordionMenu_ElementClick(object? sender, ElementClickEventArgs e)
    {
        if (e.Element.Style != ElementStyle.Item)
            return;
        if (e.Element.Tag is BarButtonItem ekran)
            ekran.PerformClick();
        else
            await YenileAsync();
        accordionMenu.SelectedElement = accordionMenu.Elements[0];
    }

    // ---------------------------------------------------------------- göstergeler

    /// <summary>Yarım daire doluluk göstergesi: 0–70 yeşil, 70–90 turuncu, 90–100 kırmızı bölge ve ibre.</summary>
    private ArcScaleComponent DolulukGostergesiOlustur()
    {
        gaugeDoluluk.BackColor = Color.Transparent;
        chartStokSuresi.BackColor = Color.Transparent;
        tileGostergeler.Resize += (_, _) => KutucukBoyutunuAyarla();
        var gosterge = gaugeDoluluk.AddCircularGauge();
        var olcek = gosterge.AddScale();
        olcek.StartAngle = 180;
        olcek.EndAngle = 360;
        olcek.MinValue = 0;
        olcek.MaxValue = 100;
        olcek.Value = 0;
        olcek.Center = new PointF2D(125, 160);
        olcek.RadiusX = olcek.RadiusY = 100;
        olcek.MajorTickCount = 5;
        olcek.MinorTickCount = 0;
        olcek.MajorTickmark.ShowTick = false;
        olcek.MajorTickmark.TextOffset = -26;
        olcek.MajorTickmark.FormatString = "{0:F0}";
        olcek.AppearanceTickmarkText.TextBrush = new SolidBrushObject(Gorunum.Soluk);
        foreach (var (bas, son, renk) in new[] { (0f, 70f, Gorunum.Yesil), (70f, 90f, Gorunum.Turuncu), (90f, 100f, Gorunum.Kirmizi) })
        {
            var aralik = new ArcScaleRange { StartValue = bas, EndValue = son, StartThickness = 16, EndThickness = 16, ShapeOffset = 0 };
            aralik.AppearanceRange.ContentBrush = new SolidBrushObject(renk);
            olcek.Ranges.Add(aralik);
        }
        var ibre = gosterge.AddNeedle();
        ibre.ArcScale = olcek;
        ibre.ShapeType = NeedleShapeType.CircularFull_Style11;
        ibre.EndOffset = -6;
        var kapak = gosterge.AddSpindleCap();
        kapak.ArcScale = olcek;
        kapak.Size = new SizeF(20, 20);
        return olcek;
    }

    private void StokGrafiginiHazirla()
    {
        // Fare çubuğun üstüne gelince çıkan "Ürün : 150" kutusu kapalı: değer yüzde olduğundan yanıltır, gerçek miktar etikette yazar
        chartStokSuresi.CrosshairEnabled = DefaultBoolean.False;
        chartStokSuresi.ToolTipEnabled = DefaultBoolean.False;
        chartStokSuresi.CustomDrawSeriesPoint += (_, e) =>
        {
            if (e.SeriesPoint.Tag is string etiket)
                e.LabelText = etiket;
        };
        // Fare tekerleği grafiği bir ürün kaydırır (kaydırma çubuğuna tıklamak gerekmez)
        chartStokSuresi.MouseWheel += (_, e) =>
        {
            if (chartStokSuresi.Diagram is not XYDiagram d || !d.EnableAxisXScrolling || _grafikUrunleri.Count == 0)
                return;
            _grafikIlk = Math.Clamp(_grafikIlk + (e.Delta < 0 ? -1 : 1), 0, _grafikUrunleri.Count - GrafiktekiUrunSayisi);
            d.AxisX.VisualRange.SetMinMaxValues(_grafikUrunleri[_grafikIlk], _grafikUrunleri[_grafikIlk + GrafiktekiUrunSayisi - 1]);
            if (e is HandledMouseEventArgs h)
                h.Handled = true;
        };
        // Eksen %300'de biter (üstü etiketler için boşluk); daha fazla stok "%300+" çubuğunda gösterilir
        chartStokSuresi.CustomDrawAxisLabel += (_, e) =>
        {
            if (e.Item.Axis is AxisY && e.Item.AxisValue is double deger)
                e.Item.Text = deger > GrafikUstKat * 100 ? "" : deger == GrafikUstKat * 100 ? $"%{deger:0}+" : e.Item.Text;
        };
    }

    /// <summary>
    /// Önceki günlerden kalan dağıtım ayırmalarını kaldırır (şartname M5 "gün sonunda teslim edilmemişse ayırma kaldırılır",
    /// K-047). Yalnızca dağıtım değiştirme izni olan kullanıcının girişinde çalışır.
    /// </summary>
    private async Task OncekiGunleriKapatAsync()
    {
        if (!_oturum.IzinVarMi(Modul.Dagitim, Izin.Degistirme))
            return;

        await Bekleme.CalistirAsync(layoutControl, async () =>
        {
            var sonuc = await _dagitimServisi.OncekiGunleriKapatAsync();
            if (sonuc.KapananListe + sonuc.IptalEdilenTaslak > 0)
                alertControl.Show(this, "Önceki günlerin dağıtımları kapatıldı",
                    $"{sonuc.KapananListe} liste kapandı, {sonuc.IptalEdilenTaslak} taslak iptal edildi; " +
                    $"teslim edilmeyen {sonuc.SerbestBirakilanMiktar:0.##} birim stoğa döndü.");
        });
    }

    private async Task YenileAsync()
    {
        AnaEkranOzeti? ozet = null;
        IReadOnlyList<UrunStokDurumu>? stoklar = null;
        if (!await Bekleme.CalistirAsync(layoutControl, async () =>
            {
                ozet = await _anaEkranServisi.GetirAsync();
                if (_oturum.IzinVarMi(Modul.Depo, Izin.Gorme))
                    stoklar = await _stokServisi.StokDurumuAsync();
            }) || ozet is null)
            return;

        Goster(ozet, stoklar);
        bsiSonGuncelleme.Caption = $"Son güncelleme: {DateTime.Now:HH:mm}";

        if (!_uyariGosterildi && ozet.StokUyarilari is { Count: > 0 } uyarilar)
        {
            _uyariGosterildi = true;
            var kritik = uyarilar.Count(u => u.Tur == StokUyariTuru.KritikSeviye);
            var skt = uyarilar.Count - kritik;
            alertControl.Show(this, "Stok uyarısı", $"{kritik} ürün kritik seviyenin altında, {skt} partide son kullanma tarihi uyarısı var.");
        }
    }

    private void Goster(AnaEkranOzeti ozet, IReadOnlyList<UrunStokDurumu>? stoklar)
    {
        layoutControl.BeginUpdate();
        try
        {
            KutucuklariGoster(ozet);
            Gorunur(lciGostergeler, tileGostergeler.Groups.Count > 0 && tileGostergeler.Groups[0].Items.Count > 0);

            Gorunur(grpDoluluk, ozet.BosYatak is not null);
            _dolulukOlcegi.Value = (float)(ozet.DolulukYuzdesi ?? 0);
            lblDoluluk.Text = ozet.DolulukYuzdesi is { } yuzde
                ? $"<size=+8><b><color={Gorunum.Hex(Gorunum.Mavi)}>%{yuzde:0.#}</color></b></size><br><color={Gorunum.Hex(Gorunum.Soluk)}>" +
                  $"{ozet.ToplamKapasite - ozet.BosYatak} / {ozet.ToplamKapasite} yatak dolu · {ozet.BosYatak} boş · " +
                  $"bakımda/kapalı çadır {ozet.KullanilamayanCadir}</color>"
                : $"<color={Gorunum.Hex(Gorunum.Soluk)}>Kullanılabilir çadır yok.</color>";

            Gorunur(grpStokSuresi, stoklar is not null);
            if (stoklar is not null)
                StokGrafiginiDoldur(stoklar);

            var isler = Isler(ozet);
            Gorunur(grpIsler, ozet.BekleyenAile is not null || ozet.StokUyarilari is not null || ozet.AcikTalepler is not null);
            IsListesiniGoster(isler);
            BaslikGoster(isler.Count);

            Gorunur(grpOzet, ozet.GunlukOzetGorebilir);
            Gorunur(lciBos, ozet.BosMu);
        }
        finally
        {
            layoutControl.EndUpdate();
        }
    }

    private void BaslikGoster(int? isSayisi)
    {
        var kullanici = _oturum.Kullanici;
        var soluk = Gorunum.Hex(Gorunum.Soluk);
        var bilgi = string.Join(" · ", new[] { _oturum.Rol?.Metin(), kullanici?.AdSoyad, DateTime.Now.ToString("d MMMM yyyy dddd") }
            .Where(m => !string.IsNullOrEmpty(m)));
        var is_ = isSayisi is { } n ? $"  —  <b><color={Gorunum.Hex(Gorunum.Koyu)}>{(n == 0 ? "bekleyen iş yok" : $"{n} iş bekliyor")}</color></b>" : "";
        lblBaslik.Text = $"<size=+7><b>Ana sayfa</b></size>   <color={soluk}>{bilgi}{is_}</color>";
    }

    /// <summary>Modül renklerinde, tıklanınca ilgili ekranı açan gösterge kutucukları; yalnızca izinli göstergeler.</summary>
    private void KutucuklariGoster(AnaEkranOzeti ozet)
    {
        var kutucuklar = new List<(string Sayi, string Ad, string Alt, Color Renk, BarButtonItem Ekran)>();
        if (ozet.ToplamKisi is { } kisi)
            kutucuklar.Add(($"{kisi}", "Kişi", $"{ozet.AileSayisi} aile · {ozet.HastanedekiKisi} hastanede", Gorunum.Mavi, bbiKisiListesi));
        if (ozet.BosYatak is { } bos)
            kutucuklar.Add(($"{bos}", "Boş yatak", $"{ozet.ToplamKapasite} yataktan · %{ozet.DolulukYuzdesi:0.#} dolu", Gorunum.Yesil, bbiCadirPlani));
        if (ozet.BekleyenAile is { } bekleyen)
            kutucuklar.Add(($"{bekleyen}", "Bekleme listesi", bekleyen == 0 ? "yer bekleyen aile yok" : "yer bekleyen aile", Gorunum.Yesil, bbiBeklemeListesi));
        if (ozet.AcikTalepler is { } talepler)
        {
            var toplam = talepler.Values.Sum();
            var dagilim = toplam == 0 ? "açık talep yok" : string.Join(" · ", talepler.Select(t => $"{t.Value} {t.Key.ToLowerInvariant()}"));
            kutucuklar.Add(($"{toplam}", "Açık talep", dagilim, Gorunum.Mor, bbiTalepler));
        }
        if (ozet.StokUyarilari is { } uyarilar)
        {
            var kritik = uyarilar.Where(u => u.Tur == StokUyariTuru.KritikSeviye).Select(u => u.UrunAdi).Distinct().ToList();
            kutucuklar.Add(($"{kritik.Count}", "Kritik stok", kritik.Count == 0 ? "kritik seviyenin altında ürün yok" : string.Join(" · ", kritik),
                kritik.Count == 0 ? Gorunum.Petrol : Gorunum.Kirmizi, bbiStokDurumu));
        }

        tileGostergeler.BeginUpdate();
        try
        {
            tileGostergeler.Groups.Clear();
            var grup = new TileGroup();
            foreach (var (sayi, ad, alt, renk, ekran) in kutucuklar)
            {
                var oge = new TileItem { ItemSize = TileItemSize.Wide, Tag = ekran };
                oge.AppearanceItem.Normal.BackColor = renk;
                oge.AppearanceItem.Normal.BorderColor = renk;
                oge.AppearanceItem.Normal.ForeColor = Color.White;
                oge.AppearanceItem.Hovered.BackColor = ControlPaint.Dark(renk, 0.08f);
                oge.AppearanceItem.Hovered.BorderColor = ControlPaint.Dark(renk, 0.08f);
                oge.Elements.Add(new TileItemElement
                {
                    Text = sayi, TextAlignment = TileItemContentAlignment.TopLeft,
                    Appearance = { Normal = { Font = new Font("Segoe UI", 26f, FontStyle.Bold) } },
                });
                oge.Elements.Add(new TileItemElement
                {
                    Text = ad, TextAlignment = TileItemContentAlignment.BottomLeft, TextLocation = new Point(0, -18),
                    Appearance = { Normal = { Font = new Font("Segoe UI Semibold", 11.5f) } },
                });
                oge.Elements.Add(new TileItemElement
                {
                    Text = alt.Kisalt(38), TextAlignment = TileItemContentAlignment.BottomLeft,
                    Appearance = { Normal = { Font = new Font("Segoe UI", 8.5f), ForeColor = Color.FromArgb(235, 255, 255, 255) } },
                });
                // Dar pencerede alt yazı iki satıra inip başlığın üstüne binmesin: tek satır, sığmayan kısım "…"
                foreach (var yazi in oge.Elements.Cast<TileItemElement>().Skip(1))
                {
                    yazi.Appearance.Normal.TextOptions.WordWrap = WordWrap.NoWrap;
                    yazi.Appearance.Normal.TextOptions.Trimming = Trimming.EllipsisCharacter;
                }
                if (ekran.ImageOptions.SvgImage is { } simge)
                    oge.Elements.Add(new TileItemElement
                    {
                        ImageAlignment = TileItemContentAlignment.TopRight,
                        ImageOptions = { SvgImage = Gorunum.TekRenk(simge, Color.White), SvgImageSize = new Size(36, 36) },
                    });
                grup.Items.Add(oge);
            }
            tileGostergeler.Groups.Add(grup);
        }
        finally
        {
            tileGostergeler.EndUpdate();
        }
        KutucukBoyutunuAyarla();
    }

    /// <summary>Kutucuklar ekran genişliğine bölünür: kaç gösterge varsa tek satıra sığar.</summary>
    private void KutucukBoyutunuAyarla()
    {
        var adet = tileGostergeler.Groups.Count == 0 ? 0 : tileGostergeler.Groups[0].Items.Count;
        if (adet == 0 || tileGostergeler.Width <= 0)
            return;
        // DevExpress kutucuk ölçülerini ekran DPI'ı ve varsayılan yazı tipi boyutuyla (8,25 pt'ye göre) büyütür.
        var olcek = DeviceDpi / 96f * (WindowsFormsSettings.DefaultFont.Size / 8.25f);
        var aralik = tileGostergeler.IndentBetweenItems;
        var genislik = tileGostergeler.Width / olcek - 16;
        // Geniş kutucuk = 2 × ItemSize + aralık.
        var boyut = (int)((genislik - (adet - 1) * aralik) / adet - aralik) / 2;
        tileGostergeler.ItemSize = Math.Clamp(boyut, 60, 112);
    }

    private void tileGostergeler_ItemClick(object? sender, TileItemEventArgs e)
    {
        if (e.Item.Tag is BarButtonItem ekran && ekran.Visibility != BarItemVisibility.Never)
            ekran.PerformClick();
    }

    /// <summary>
    /// Her ürünün kullanılabilir stoğu, kendi kritik seviyesine göre (%100 = kritik seviye). Stoğu biten ve kritik seviyenin altındaki
    /// kırmızı, kritik seviyenin 1,5 katına kadar olan turuncu, diğerleri yeşil. Kritik seviye her üründe tanımlı olduğundan tüketim verisi
    /// olmadan da hesaplanır ("kaç gün yeter" tahmini Stok durumu ekranındadır). En riskli ürün en üstte; tüm ürünler grafikte,
    /// sığmayanlar kaydırılarak görülür.
    /// </summary>
    private void StokGrafiginiDoldur(IReadOnlyList<UrunStokDurumu> stoklar)
    {
        static double Kat(UrunStokDurumu u) =>
            u.KritikSeviye > 0 ? (double)(u.KullanilabilirMiktar / u.KritikSeviye) : GrafikUstKat;

        var siradakiler = stoklar.OrderBy(Kat).ThenBy(u => u.UrunAdi).ToList();
        var biten = siradakiler.Count(u => u.KullanilabilirMiktar <= 0);
        var kritik = siradakiler.Count(u => u.KritikAltinda);
        var sayilar = new List<string>();
        if (kritik > 0)
            sayilar.Add($"{kritik} ürün kritik seviyenin altında" + (biten > 0 ? $", {biten}'i bitti" : ""));
        if (siradakiler.Count > GrafiktekiUrunSayisi)
            sayilar.Add($"{siradakiler.Count} ürün · tümü için kaydırın");
        grpStokSuresi.Text = "Stok durumu: kritik seviyeye göre" + (sayilar.Count > 0 ? $"   ({string.Join(" · ", sayilar)})" : "");

        chartStokSuresi.Series.Clear();
        if (siradakiler.Count == 0)
            return;

        _grafikUrunleri = Enumerable.Reverse(siradakiler).Select(u => u.UrunAdi).ToList();
        var seri = new Series("Stok", ViewType.Bar) { ArgumentScaleType = ScaleType.Qualitative, LabelsVisibility = DefaultBoolean.True };
        foreach (var u in Enumerable.Reverse(siradakiler))
        {
            var kat = Kat(u);
            var renk = u.KritikAltinda || u.KullanilabilirMiktar <= 0 ? Gorunum.Kirmizi : kat < 1.5 ? Gorunum.Turuncu : Gorunum.Yesil;
            var birim = u.Birim.Metin();
            var miktar = $"{u.KullanilabilirMiktar:0.##} {birim}" + (u.KritikSeviye > 0 ? $" · kritik {u.KritikSeviye:0.##}" : "");
            // Stoğu biten üründe ince bir çubuk bırakılır ki "Bitti" etiketi görünsün
            seri.Points.Add(new SeriesPoint(u.UrunAdi, Math.Max(Math.Min(kat, GrafikUstKat) * 100, 2))
            {
                Color = renk,
                Tag = u.KullanilabilirMiktar <= 0 ? $"Bitti · {miktar}" : miktar,
            });
        }
        ((BarSeriesView)seri.View).BarWidth = 0.62;
        ((SideBySideBarSeriesLabel)seri.Label).Position = BarSeriesLabelPosition.Top;
        seri.Label.Border.Visibility = DefaultBoolean.False;
        seri.Label.BackColor = Color.Transparent;
        chartStokSuresi.Series.Add(seri);

        if (chartStokSuresi.Diagram is XYDiagram d)
        {
            d.Rotated = true;
            var ust = GrafikUstKat * 100 * 1.45;
            d.AxisY.WholeRange.SetMinMaxValues(0, ust);
            d.AxisY.VisualRange.SetMinMaxValues(0, ust);
            d.AxisY.Label.TextPattern = "%{V:0}";
            d.AxisY.NumericScaleOptions.AutoGrid = false;
            d.AxisY.NumericScaleOptions.GridSpacing = 100;
            d.AxisY.GridLines.Visible = false;
            d.AxisX.Label.ResolveOverlappingOptions.AllowHide = false;
            d.AxisX.QualitativeScaleOptions.AutoGrid = false;
            d.AxisY.ConstantLines.Clear();
            var cizgi = new ConstantLine("Kritik seviye", 100) { Color = Color.FromArgb(150, Gorunum.Kirmizi), ShowInLegend = false };
            cizgi.LineStyle.DashStyle = DashStyle.Dash;
            cizgi.Title.Visible = false;
            d.AxisY.ConstantLines.Add(cizgi);

            // Sığmayan ürünler dışarıda kalmaz: grafik kaydırılır, ilk açılışta en riskli ürünler görünür
            d.EnableAxisXScrolling = siradakiler.Count > GrafiktekiUrunSayisi;
            _grafikIlk = Math.Max(0, _grafikUrunleri.Count - GrafiktekiUrunSayisi);
            if (d.EnableAxisXScrolling)
                d.AxisX.VisualRange.SetMinMaxValues(_grafikUrunleri[_grafikIlk], _grafikUrunleri[^1]);
            else
                d.AxisX.VisualRange.Auto = true;
        }
    }

    // ---------------------------------------------------------------- şimdi yapılacaklar

    /// <summary>Ana ekran özetinden, ilgili ekrana götüren iş satırları. Sağlık talepleri nötr renkte ve öncelik işaretsizdir.</summary>
    private List<IsSatiri> Isler(AnaEkranOzeti ozet)
    {
        var isler = new List<IsSatiri>();
        var uyarilar = ozet.StokUyarilari ?? [];
        var stokEkrani = bbiStokDurumu;
        var girisEkrani = bbiStokGirisi.Visibility != BarItemVisibility.Never ? bbiStokGirisi : bbiStokDurumu;

        foreach (var u in uyarilar.Where(u => u.Tur == StokUyariTuru.SktGecti))
            isler.Add(new("DEPO", Gorunum.Petrol, Gorunum.Kirmizi, $"{u.UrunAdi}: son kullanma tarihi geçti", u.Mesaj, "Stok durumu", stokEkrani));

        if (ozet.BekleyenAile is > 0 and var bekleyen)
            isler.Add(new("ÇADIR", Gorunum.Yesil, Gorunum.Turuncu, $"{bekleyen} aile yer bekliyor",
                "Bekleme listesinde · çadırda yer açılınca sistem uygun aileyi önerir, görevli onaylar", "Bekleme listesi", bbiBeklemeListesi));

        foreach (var u in uyarilar.Where(u => u.Tur == StokUyariTuru.KritikSeviye))
            isler.Add(new("DEPO", Gorunum.Petrol, Gorunum.Kirmizi, $"{u.UrunAdi} kritik seviyenin altında", u.Mesaj, "Stok girişi", girisEkrani));

        if (ozet.AcikTalepler is { } talepler)
        {
            var saglikAdi = TalepTuru.Saglik.Metin();
            var siniflandirilmamisAdi = ((TalepTuru?)null).Metin();
            if (talepler.TryGetValue(saglikAdi, out var saglik) && saglik > 0)
                isler.Add(new("SAĞLIK TALEBİ", Gorunum.Notr, Gorunum.Notr, $"{saglik} açık sağlık talebi",
                    "Sağlık personeli değerlendirecek · sistem sağlık taleplerine öncelik vermez", "Talepler", bbiTalepler));
            if (talepler.TryGetValue(siniflandirilmamisAdi, out var sinifsiz) && sinifsiz > 0)
                isler.Add(new("TALEP", Gorunum.Mor, Gorunum.Turuncu, $"{sinifsiz} talep sınıflandırılmadı",
                    "Yapay zeka sırada veya cevap veremedi · görevli elle sınıflandırabilir", "Talepler", bbiTalepler));
            var digerleri = talepler.Where(t => t.Key != saglikAdi && t.Key != siniflandirilmamisAdi && t.Value > 0).ToList();
            if (digerleri.Count > 0)
                isler.Add(new("TALEP", Gorunum.Mor, Gorunum.Soluk, $"{digerleri.Sum(t => t.Value)} açık talep",
                    string.Join(" · ", digerleri.Select(t => $"{t.Key} {t.Value}")), "Talepler", bbiTalepler));
        }

        foreach (var u in uyarilar.Where(u => u.Tur == StokUyariTuru.SktYaklasiyor))
            isler.Add(new("DEPO", Gorunum.Petrol, Gorunum.Turuncu, $"{u.UrunAdi}: son kullanma tarihi yaklaşıyor", u.Mesaj, "Stok durumu", stokEkrani));

        return isler;
    }

    private void IsListesiniGoster(List<IsSatiri> isler)
    {
        grpIsler.Text = isler.Count == 0 ? "Şimdi yapılacaklar" : $"Şimdi yapılacaklar   ({isler.Count} iş · düğmeye basınca ilgili ekran açılır)";
        panelIsler.SuspendLayout();
        try
        {
            foreach (var eski in panelIsler.Controls.Cast<Control>().ToList())
                eski.Dispose();

            if (isler.Count == 0)
            {
                panelIsler.Controls.Add(new LabelControl
                {
                    Text = "Bekleyen iş yok.", Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.None, Height = 40,
                    Appearance = { ForeColor = Gorunum.Soluk, TextOptions = { HAlignment = HorzAlignment.Center, VAlignment = VertAlignment.Center } },
                });
                return;
            }

            // Dock = Top sondan başa yerleştiği için satırlar ters sırayla eklenir.
            foreach (var isi in Enumerable.Reverse(isler))
            {
                panelIsler.Controls.Add(new PanelControl { Dock = DockStyle.Top, Height = 1, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                                                           Appearance = { BackColor = Gorunum.Cizgi, Options = { UseBackColor = true } } });
                panelIsler.Controls.Add(IsSatiriOlustur(isi));
            }
        }
        finally
        {
            panelIsler.ResumeLayout();
        }
    }

    private Control IsSatiriOlustur(IsSatiri isi)
    {
        var satir = new PanelControl { Dock = DockStyle.Top, Height = 70, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        var serit = new PanelControl { Dock = DockStyle.Left, Width = 5, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                                       Appearance = { BackColor = isi.Durum, Options = { UseBackColor = true } } };
        var yazi = new LabelControl
        {
            AllowHtmlString = true, Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None, Padding = new Padding(12, 6, 6, 0),
            Text = $"<color={Gorunum.Hex(isi.ModulRengi)}><b><size=-1>{isi.Modul}</size></b></color><br>" +
                   $"<size=+2><b>{isi.Baslik}</b></size><br><color={Gorunum.Hex(Gorunum.Soluk)}>{isi.Ayrinti}</color>",
            Appearance = { TextOptions = { VAlignment = VertAlignment.Top, WordWrap = WordWrap.Wrap, Trimming = Trimming.EllipsisCharacter } },
        };
        var dugmeKap = new PanelControl { Dock = DockStyle.Right, Width = 190, Padding = new Padding(8, 17, 6, 17),
                                          BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        var dugme = new SimpleButton { Text = isi.Eylem + "  →", Dock = DockStyle.Fill, Tag = isi.Ekran };
        dugme.Enabled = isi.Ekran.Visibility != BarItemVisibility.Never;
        dugme.Click += (_, _) => isi.Ekran.PerformClick();
        dugmeKap.Controls.Add(dugme);
        satir.Controls.Add(yazi);
        satir.Controls.Add(dugmeKap);
        satir.Controls.Add(serit);
        return satir;
    }

    private static void Gorunur(DevExpress.XtraLayout.BaseLayoutItem oge, bool gorunur) =>
        oge.Visibility = gorunur ? LayoutVisibility.Always : LayoutVisibility.Never;

    private async void bbiYenile_ItemClick(object? sender, ItemClickEventArgs e) => await YenileAsync();

    /// <summary>Ekranı açar; ekran kapanınca göstergeler (kişi, boş yatak, stok uyarıları…) güncel veriyle yenilenir.</summary>
    private void AltEkranAc<T>() where T : Form
    {
        var ekran = _formAcici.EkranAc<T>(this);
        ekran.FormClosed -= AltEkranKapandi;
        ekran.FormClosed += AltEkranKapandi;
    }

    private async void AltEkranKapandi(object? sender, FormClosedEventArgs e)
    {
        if (!IsDisposed && !Disposing)
            await YenileAsync();
    }

    /// <summary>
    /// Yapay zeka metni kutuda okunur gösterilir: modelin paragrafları korunur (model satır sonunu yalnızca LF ile yazar, kutu ise
    /// CRLF bekler; düzeltilmezse paragraflar birbirine yapışır), paragraflar arasında boş satır bırakılır. Bitişik yazılmış cümlelere
    /// ("…almaktadır.Kritik") boşluk eklenir; sayılardaki nokta (6.487, 26.11.2026) etkilenmez. Metnin içeriği değişmez.
    /// </summary>
    private static string OzetiDuzenle(string metin)
    {
        var paragraflar = metin.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(p => Regex.Replace(p, @"(?<=[a-zçğıöşü][.!?])(?=[A-ZÇĞİÖŞÜ])", " "));
        return string.Join(Environment.NewLine + Environment.NewLine, paragraflar);
    }

    private async void bbiGunlukOzet_ItemClick(object? sender, ItemClickEventArgs e)
    {
        bbiGunlukOzet.Enabled = false;
        try
        {
            // Yapay zeka cevabı uzun sürebilir; yalnızca özet alanı beklemeye alınır, diğer işlemler sürer.
            GunlukOzet? sonuc = null;
            if (!await Bekleme.CalistirAsync(memoOzet, async () => sonuc = await _gunlukOzetServisi.OlusturAsync()) || sonuc is null)
                return;

            if (sonuc.YapayZekaYazdi)
            {
                memoOzet.Text = OzetiDuzenle(sonuc.Metin ?? "");
                grpOzet.Text = $"Yapay zeka özeti   ({DateTime.Now:dd.MM.yyyy HH:mm})";
            }
            else
            {
                HataYonetimi.Uyari(this, (sonuc.HataMesaji ?? "Yapay zeka özeti oluşturulamadı.") +
                    "\n\nGöstergeler yapay zeka olmadan da güncel bilgiyi gösterir.", "Günlük özet");
            }
        }
        finally
        {
            bbiGunlukOzet.Enabled = true;
        }
    }

    private void bbiAileKayit_ItemClick(object? sender, ItemClickEventArgs e) => AltEkranAc<AileKayitForm>();

    private void bbiKisiListesi_ItemClick(object? sender, ItemClickEventArgs e) => AltEkranAc<KisiListesiForm>();

    private void bbiCadirPlani_ItemClick(object? sender, ItemClickEventArgs e) => AltEkranAc<CadirPlaniForm>();

    private void bbiBeklemeListesi_ItemClick(object? sender, ItemClickEventArgs e) => AltEkranAc<BeklemeListesiForm>();

    private void bbiUrunTanimlari_ItemClick(object? sender, ItemClickEventArgs e) => AltEkranAc<UrunTanimlariForm>();

    private void bbiStokGirisi_ItemClick(object? sender, ItemClickEventArgs e) => AltEkranAc<StokGirisiForm>();

    private void bbiStokDurumu_ItemClick(object? sender, ItemClickEventArgs e) => AltEkranAc<StokDurumuForm>();

    private void bbiDagitim_ItemClick(object? sender, ItemClickEventArgs e) => AltEkranAc<DagitimForm>();

    private void bbiTalepler_ItemClick(object? sender, ItemClickEventArgs e) => AltEkranAc<TaleplerForm>();

    private void bbiYakinBulma_ItemClick(object? sender, ItemClickEventArgs e) => AltEkranAc<YakinBulmaForm>();

    private void bbiIslemGecmisi_ItemClick(object? sender, ItemClickEventArgs e) => AltEkranAc<IslemGecmisiForm>();

    private void bbiGonulluler_ItemClick(object? sender, ItemClickEventArgs e) => AltEkranAc<GonullulerForm>();

    private void bbiRaporlar_ItemClick(object? sender, ItemClickEventArgs e) => AltEkranAc<RaporlarForm>();

    private void bbiAyarlar_ItemClick(object? sender, ItemClickEventArgs e) => AltEkranAc<AyarlarForm>();

    private void bbiParolaDegistir_ItemClick(object? sender, ItemClickEventArgs e) =>
        _formAcici.DiyalogAc<ParolaDegistirForm>(this);

    private void bbiOturumuKapat_ItemClick(object? sender, ItemClickEventArgs e)
    {
        if (!HataYonetimi.Onayla(this, "Oturumu kapatıp giriş ekranına dönmek istiyor musunuz?"))
            return;
        OturumKapatildi = true;
        Close();
    }
}
