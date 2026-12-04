using DevExpress.LookAndFeel;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.Utils.Layout;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using DevExpress.XtraTab;

namespace AfetCadirKent.UI.Altyapi;

/// <summary>
/// Arayüzün ortak görünümü (K-095, "Konsept 7"): açık gri zemin, beyaz kartlar, modül renginde ana düğme ve ekran başlığı,
/// sade tablolar. Yalnızca görünümü değiştirir; ekranların işleyişine dokunmaz.
/// Renklerin iki ayrı görevi vardır (K-096):
/// - Modül rengi (hangi bölümdesiniz): yalnızca ekran başlığındaki şerit, ana düğme ve ana sayfa kutucuğu. Kayıt mavi, çadır
///   yeşil, depo ve dağıtım petrol, talep mor, yönetim (ayarlar, raporlar, işlem geçmişi, gönüllüler) arduvaz grisi.
/// - Durum rengi (bir şeyin durumu): kırmızı = hemen ilgilenilecek sorun (son kullanma tarihi geçmiş parti, kritik stok),
///   turuncu = yaklaşan sorun ya da dikkat, yeşil = iyi/uygun, gri = pasif. Turuncu hiçbir modülün rengi değildir.
/// Sağlık talepleri nötr renkte ve öncelik işareti olmadan gösterilir (şartname M10).
/// </summary>
public static class Gorunum
{
    public static readonly Color Zemin = Color.FromArgb(240, 243, 248);
    public static readonly Color Koyu = Color.FromArgb(17, 24, 39);
    public static readonly Color Soluk = Color.FromArgb(107, 114, 128);
    public static readonly Color Cizgi = Color.FromArgb(229, 231, 235);
    public static readonly Color Secili = Color.FromArgb(232, 240, 254);

    public static readonly Color Mavi = Color.FromArgb(25, 118, 210);
    public static readonly Color Yesil = Color.FromArgb(46, 160, 67);
    public static readonly Color Turuncu = Color.FromArgb(245, 124, 0);
    public static readonly Color Mor = Color.FromArgb(123, 31, 162);
    public static readonly Color Kirmizi = Color.FromArgb(211, 47, 47);
    public static readonly Color Petrol = Color.FromArgb(0, 137, 123);

    /// <summary>Menü ve Ribbon simgelerinin tek rengi.</summary>
    public static readonly Color Simge = Color.FromArgb(75, 85, 99);

    /// <summary>Yönetim ekranlarının modül rengi.</summary>
    public static readonly Color Arduvaz = Color.FromArgb(71, 85, 105);

    /// <summary>Sağlık talepleri için: öncelik çağrıştırmayan gri-mavi.</summary>
    public static readonly Color Notr = Color.FromArgb(84, 110, 122);

    /// <summary>Pasif, kapanmış veya iptal edilmiş kayıtların durum noktası.</summary>
    public static readonly Color PasifNokta = Color.FromArgb(190, 196, 204);

    /// <summary>
    /// Tablolardaki durum sütunlarında metnin önüne konan küçük renkli nokta. Yazı siyah kalır; renk yalnızca noktadadır.
    /// Talep: yeni turuncu, atandı mavi, işlemde mor, tamamlandı yeşil. Sorun kırmızı, dikkat turuncu, pasif/kapanmış gri.
    /// Listede olmayan metin (ör. "Aktif") noktasız gösterilir.
    /// </summary>
    private static readonly Dictionary<string, Color> DurumRenkleri = new()
    {
        // Talep
        ["Yeni"] = Turuncu, ["Atandı"] = Mavi, ["İşlemde"] = Mor, ["Tamamlandı"] = Yesil, ["İptal"] = PasifNokta,
        // Kişi ve kayıt
        ["Burada"] = Yesil, ["Hastanede"] = Turuncu, ["Ayrıldı"] = PasifNokta, ["Nakil"] = PasifNokta, ["Pasif"] = PasifNokta,
        ["Geri alındı"] = PasifNokta,
        // Çadır
        ["Kullanılabilir"] = Yesil, ["Bakımda"] = Turuncu, ["Kapalı"] = PasifNokta,
        // Dağıtım listesi
        ["Taslak"] = Turuncu, ["Onaylandı"] = Mavi, ["Kapandı"] = PasifNokta,
        // Yakın bulma
        ["Açık"] = Turuncu, ["Olası eşleşme"] = Mavi, ["Doğrulandı"] = Yesil,
        // Stok ve parti
        ["Yeterli"] = Yesil, ["Uygun"] = Yesil, ["SKT yaklaşıyor"] = Turuncu, ["Tamamı dağıtıma ayrıldı"] = PasifNokta,
        // Duyuru
        ["Yayında"] = Yesil, ["Henüz başlamadı"] = PasifNokta, ["Süresi doldu"] = PasifNokta,
        // İşlem geçmişi
        ["Oluşturma"] = Yesil, ["Güncelleme"] = Mavi, ["Silme"] = PasifNokta, ["Pasif yapma"] = PasifNokta, ["Giriş"] = PasifNokta,
        ["Diğer"] = PasifNokta,
    };

    /// <summary>Durum noktası çizilen sütun başlıkları.</summary>
    private static readonly HashSet<string> DurumSutunlari = ["Durum", "Kayıt durumu", "İşlem", "Yayın durumu"];

    /// <summary>Ekranın modül rengi, başlık şeridi olup olmadığı ve modül renginde gösterilecek ana düğmeleri.</summary>
    private sealed record EkranTanimi(Color Renk, bool Baslikli, params string[] AnaDugmeler);

    /// <summary>Ana ekranlara başlık şeridi eklenir; giriş, diyaloglar ve kiosk başlıksızdır.</summary>
    private static readonly Dictionary<string, EkranTanimi> Ekranlar = new()
    {
        ["AileKayitForm"] = new(Mavi, true, "btnAileKaydet", "btnKisiKaydet"),
        ["KisiListesiForm"] = new(Mavi, true, "btnAra"),
        ["YakinBulmaForm"] = new(Mavi, true, "btnBasvuruAc"),
        ["CadirPlaniForm"] = new(Yesil, true, "btnOner"),
        ["BeklemeListesiForm"] = new(Yesil, true, "btnOner"),
        ["UrunTanimlariForm"] = new(Petrol, true, "btnKaydet"),
        ["StokGirisiForm"] = new(Petrol, true, "btnKaydet"),
        ["StokDurumuForm"] = new(Petrol, true, "btnListele"),
        ["DagitimForm"] = new(Petrol, true, "btnListeOlustur", "btnOnayla", "btnTeslimEt"),
        ["TaleplerForm"] = new(Mor, true, "btnOlustur"),
        ["GonullulerForm"] = new(Arduvaz, true, "btnKaydet", "btnVKaydet"),
        ["RaporlarForm"] = new(Arduvaz, true, "btnOlustur"),
        ["AyarlarForm"] = new(Arduvaz, true, "btnKKaydet", "btnGKaydet", "btnDKaydet", "btnYedekAl"),
        ["IslemGecmisiForm"] = new(Arduvaz, true, "btnListele"),
        ["GirisForm"] = new(Mavi, false, "btnGiris"),
        ["IlkKurulumForm"] = new(Mavi, false, "btnOlustur"),
        ["ParolaDegistirForm"] = new(Mavi, false, "btnKaydet"),
        ["IslemDiyalogu"] = new(Mavi, false, "btnTamam"),
        ["KioskForm"] = new(Mor, false, "btnGiris", "btnTalepGonder"),
    };

    /// <summary>
    /// Kullanılamazken gizlenen düğmeler ve kutular (ör. yeni kayıt girilirken "Sil", "Pasif yap"; rapor oluşturulmadan "PDF olarak kaydet").
    /// Soluk düğme kalabalığı olmasın diye; düğmenin ne zaman kullanılabileceğini ekranın kendi kodu belirlemeye devam eder.
    /// </summary>
    private static readonly Dictionary<string, string[]> KapaliykenGizlenenler = new()
    {
        ["AileKayitForm"] = ["btnKisiKaydet", "btnAilePasif", "btnCadiraYerlestir", "btnAileFisi", "btnGerekceEkle", "btnGerekceKaldir", "btnGerekceGeriAl"],
        ["KisiListesiForm"] = ["btnDurum", "btnPasif", "btnAileyiAc"],
        ["BeklemeListesiForm"] = ["btnOner", "btnListedenCikar", "btnYerAcilanYerlestir"],
        ["CadirPlaniForm"] = ["btnTasi", "btnBekleyeniYerlestir", "btnBolgeSil", "btnBolgeAktiflik", "btnCadirSil", "btnCadirAktiflik"],
        ["GonullulerForm"] = ["btnSil", "btnAktiflik", "btnVKaydet", "btnVSil"],
        ["StokDurumuForm"] = ["btnFireyeDus", "btnIslemUygula", "btnHareketPasif"],
        ["StokGirisiForm"] = ["btnBagisciAktiflik"],
        ["UrunTanimlariForm"] = ["btnSil", "btnAktiflik"],
        ["AyarlarForm"] = ["btnKParola", "btnKAktiflik", "btnKSil", "btnDAktiflik", "btnGKaydet", "txtGAciklama"],
        ["RaporlarForm"] = ["btnOlustur", "btnPdf", "btnExcel", "btnYazdir"],
    };

    /// <summary>Uygulama açılırken bir kez: tema. Yazı boyutu değiştirilmez; ekran düzenleri bu boyuta göre kurulmuştur.</summary>
    public static void TemayiUygula()
    {
        WindowsFormsSettings.AllowAutoScale = DefaultBoolean.True;
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
    }

    /// <summary>Formu ortak görünüme getirir (<see cref="FormAcici"/> her formu oluştururken çağırır).</summary>
    public static void Uygula(Form form)
    {
        var tanim = Ekranlar.GetValueOrDefault(form.GetType().Name);
        Duzenle(form);
        foreach (var ad in KapaliykenGizlenenler.GetValueOrDefault(form.GetType().Name) ?? [])
            if (form.Controls.Find(ad, true).FirstOrDefault() is { } kontrol)
                KapaliykenGizle(kontrol);
        if (tanim is null)
            return;

        foreach (var ad in tanim.AnaDugmeler)
            if (form.Controls.Find(ad, true).FirstOrDefault() is SimpleButton dugme)
                AnaDugme(dugme, tanim.Renk);

        if (tanim.Baslikli)
            BaslikEkle(form, tanim.Renk);
    }

    /// <summary>
    /// Düğme kullanılamazken yerleşimden gizlenir, kullanılabilir olunca yeniden görünür. Yetki yüzünden zaten gizlenmiş düğmeye
    /// dokunulmaz (yetkisiz düğme hiçbir zaman görünür olmaz). Ekranın tamamı geçici olarak kilitlendiğinde (üst kontrol kapalı)
    /// düğmeler yerinde kalır, ekran zıplamaz.
    /// </summary>
    private static void KapaliykenGizle(Control dugme)
    {
        if (dugme.Parent is not LayoutControl lc || lc.GetItemByControl(dugme) is not LayoutControlItem oge ||
            oge.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Never)
            return;
        var kendiDurumu = true;
        void Ayarla()
        {
            if (dugme.Parent is { Enabled: false })
                return;
            if (kendiDurumu == dugme.Enabled)
                return;
            kendiDurumu = dugme.Enabled;
            oge.Visibility = kendiDurumu ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        }
        dugme.EnabledChanged += (_, _) => Ayarla();
        Ayarla();
    }

    /// <summary>Formun ana yerleşimindeki (iç içe panellerdeki değil) en üst düzey öğe.</summary>
    private static LayoutControlItem? KokOgesi(Form form, string kontrolAdi) =>
        form.Controls.OfType<LayoutControl>().FirstOrDefault() is { } lc
            ? lc.Items.OfType<LayoutControlItem>().FirstOrDefault(i => i.Control?.Name == kontrolAdi && i.Parent == lc.Root)
            : null;

    /// <summary>
    /// Düğmeyi modül renginde, beyaz yazılı "ana işlem" düğmesi yapar. Devre dışıyken diğer düğmeler gibi soluk gri görünür;
    /// renkli kalsaydı kullanıcı tıklanabilir sanırdı.
    /// </summary>
    public static void AnaDugme(SimpleButton dugme, Color renk)
    {
        DugmeRenginiAyarla(dugme, renk);
        dugme.EnabledChanged += (_, _) => DugmeRenginiAyarla(dugme, renk);
    }

    /// <summary>Tema devre dışı düğmeyi kendi rengiyle çizdiği için renk, düğmenin durumuna göre her seferinde yeniden verilir.</summary>
    private static void DugmeRenginiAyarla(SimpleButton dugme, Color renk)
    {
        if (dugme.Enabled)
        {
            dugme.Appearance.BackColor = renk;
            dugme.Appearance.ForeColor = Color.White;
            dugme.Appearance.FontStyleDelta = FontStyle.Bold;
            dugme.AppearanceHovered.BackColor = ControlPaint.Dark(renk, 0.1f);
            dugme.AppearanceHovered.ForeColor = Color.White;
            dugme.AppearancePressed.BackColor = ControlPaint.Dark(renk, 0.2f);
            dugme.AppearancePressed.ForeColor = Color.White;
        }
        else
        {
            // Yazı tipi gibi ekranın verdiği diğer ayarlar korunur; yalnızca renkler temaya bırakılır.
            dugme.Appearance.BackColor = Color.Empty;
            dugme.Appearance.ForeColor = Color.Empty;
            dugme.Appearance.FontStyleDelta = FontStyle.Regular;
            dugme.AppearanceHovered.BackColor = Color.Empty;
            dugme.AppearanceHovered.ForeColor = Color.Empty;
            dugme.AppearancePressed.BackColor = Color.Empty;
            dugme.AppearancePressed.ForeColor = Color.Empty;
        }
    }

    /// <summary>
    /// SVG simgenin tek renkli kopyası: simgedeki bütün renkler verilen renkle değiştirilir (saydamlık korunur). Menü ve kutucuk
    /// simgeleri böylece renk kalabalığı yapmaz (K-096). Hazır simgeler rengini "Red", "Blue" gibi sınıf adlarından alır ve tema
    /// bu adlara göre yeniden boyar; bu yüzden sınıf adları da kaldırılıp yerine doğrudan renk yazılır.
    /// </summary>
    public static SvgImage? TekRenk(SvgImage? simge, Color renk)
    {
        if (simge is null)
            return null;
        using var kaynak = new MemoryStream();
        simge.Save(kaynak);
        var xml = Encoding.UTF8.GetString(kaynak.ToArray());
        xml = Regex.Replace(xml, @"#[0-9A-Fa-f]{6}\b", Hex(renk));
        xml = Regex.Replace(xml, @"class=""[^""]*""", $@"fill=""{Hex(renk)}""");
        using var hedef = new MemoryStream(Encoding.UTF8.GetBytes(xml));
        return SvgImage.FromStream(hedef);
    }

    /// <summary>"#RRGGBB" biçimi (HTML biçimli etiketlerde renk vermek için).</summary>
    public static string Hex(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";

    /// <summary>HTML etiketlerde renkli küçük rozet: açık zemin üzerinde renkli kalın yazı.</summary>
    public static string Rozet(string metin, Color c)
    {
        var acik = Color.FromArgb(c.R + (255 - c.R) * 85 / 100, c.G + (255 - c.G) * 85 / 100, c.B + (255 - c.B) * 85 / 100);
        return $"<backcolor={Hex(acik)}><color={Hex(c)}><b>  {metin}  </b></color></backcolor>";
    }

    /// <summary>Tabloyu sade görünüme getirir: rahat satır yüksekliği, yalnızca yatay çizgiler, açık mavi seçili satır.</summary>
    public static void Tablo(GridView v)
    {
        v.RowHeight = Math.Max(v.RowHeight, 32);
        v.ColumnPanelRowHeight = Math.Max(v.ColumnPanelRowHeight, 32);
        v.Appearance.HeaderPanel.ForeColor = Soluk;
        v.Appearance.HorzLine.BackColor = Cizgi;
        v.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        v.OptionsView.ShowHorizontalLines = DefaultBoolean.True;
        v.OptionsView.EnableAppearanceEvenRow = false;
        v.OptionsView.EnableAppearanceOddRow = false;
        v.OptionsView.ShowIndicator = false;
        v.Appearance.FocusedRow.BackColor = Secili;
        v.Appearance.FocusedRow.ForeColor = Koyu;
        v.Appearance.SelectedRow.BackColor = Secili;
        v.Appearance.SelectedRow.ForeColor = Koyu;
        v.Appearance.HideSelectionRow.BackColor = Secili;
        v.Appearance.HideSelectionRow.ForeColor = Koyu;
        v.FocusRectStyle = DrawFocusRectStyle.None;
        if (v.Columns.Any(c => DurumSutunlari.Contains(c.Caption)))
        {
            v.CustomDrawCell -= DurumNoktasiCiz;
            v.CustomDrawCell += DurumNoktasiCiz;
            v.CustomColumnDisplayText -= DurumMetnineYerAc;
            v.CustomColumnDisplayText += DurumMetnineYerAc;
        }
    }

    /// <summary>Metnin rengi: tam eşleşme, yoksa birleşik metinlerde (ör. "Kritik seviyenin altında · SKT geçmiş parti var") en ağır durum.</summary>
    public static Color? DurumRengi(string? metin)
    {
        if (string.IsNullOrEmpty(metin))
            return null;
        if (DurumRenkleri.TryGetValue(metin, out var renk))
            return renk;
        if (metin.Contains("Kritik", StringComparison.OrdinalIgnoreCase) || metin.Contains("SKT geç", StringComparison.Ordinal))
            return Kirmizi;
        if (metin.Contains("SKT", StringComparison.Ordinal))
            return Turuncu;
        return null;
    }

    /// <summary>Nokta için metnin önünde boşluk: sütun genişliği hesaplanırken ("en uygun genişlik") nokta da sayılır, yazı kesilmez.</summary>
    private static void DurumMetnineYerAc(object? sender, CustomColumnDisplayTextEventArgs e)
    {
        var metin = e.DisplayText?.TrimStart();
        if (e.Column is not null && DurumSutunlari.Contains(e.Column.Caption) && DurumRengi(metin) is not null)
            e.DisplayText = "      " + metin;
    }

    /// <summary>
    /// Durum hücresini tema ile normal çizer, yalnızca metnin önüne boşluk bırakıp oraya nokta koyar. Değer, sıralama ve
    /// filtreleme değişmez (yalnızca çizim).
    /// </summary>
    private static void DurumNoktasiCiz(object? sender, RowCellCustomDrawEventArgs e)
    {
        // Tema hücreyi aynı argümanla birden çok kez çizebilir; metin her seferinde boşluksuz haliyle değerlendirilir.
        var metin = e.DisplayText?.TrimStart();
        if (!DurumSutunlari.Contains(e.Column.Caption) || DurumRengi(metin) is not { } renk)
            return;
        e.DisplayText = "      " + metin;
        e.DefaultDraw();
        var olcek = e.Cache.Graphics.DpiX / 96f;
        var cap = (int)Math.Round(8 * olcek);
        var x = e.Bounds.X + (int)Math.Round(5 * olcek);
        var y = e.Bounds.Y + (e.Bounds.Height - cap) / 2;
        var eski = e.Cache.Graphics.SmoothingMode;
        e.Cache.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using (var firca = new SolidBrush(renk))
            e.Cache.Graphics.FillEllipse(firca, x, y, cap, cap);
        e.Cache.Graphics.SmoothingMode = eski;
        e.Handled = true;
    }

    /// <summary>
    /// Başlığın altındaki tek satırlık özet kutuları (liste ekranları): büyük sayı, ad ve kısa açıklama. Sayılar ekranın zaten
    /// yüklediği listeden sayılır; yeni bir iş kuralı içermez. Sayı siyahtır; yalnızca verilen renk (sorun/dikkat) sayıyı boyar.
    /// İlk çağrıda şerit oluşturulur, sonraki çağrılarda yalnızca metinler yenilenir.
    /// </summary>
    public static void Ozet(Form form, params (string Ad, string Deger, string Alt, Color? Renk)[] kutular)
    {
        if (form.Controls["ozetSeridi"] is not PanelControl serit)
        {
            var k = Olcek(form);
            serit = new PanelControl { Name = "ozetSeridi", Dock = DockStyle.Top, Height = YaziYuksekligi(18f) + (int)(16 * k), Padding = new Padding((int)(12 * k), 0, (int)(12 * k), (int)(4 * k)),
                                       BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
            serit.Appearance.BackColor = Zemin;
            serit.Appearance.Options.UseBackColor = true;
            var tablo = new TablePanel { Dock = DockStyle.Fill, BackColor = Zemin };
            tablo.Columns.Clear();
            tablo.Rows.Clear();
            tablo.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Relative, 1));
            for (var i = 0; i < kutular.Length; i++)
            {
                if (i > 0)
                    tablo.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Absolute, (int)(12 * k)));
                tablo.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 1));
                var yazi = new LabelControl { Name = "ozet" + i, AllowHtmlString = true, Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None };
                yazi.Appearance.Font = new Font("Segoe UI", 10f);
                yazi.Appearance.ForeColor = Koyu;
                yazi.Appearance.TextOptions.VAlignment = VertAlignment.Center;
                yazi.Appearance.TextOptions.WordWrap = WordWrap.NoWrap;
                yazi.Appearance.TextOptions.Trimming = Trimming.EllipsisCharacter;
                // Beyaz kart: 1 piksellik açık gri çerçeve
                var cerceve = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(1), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
                cerceve.Appearance.BackColor = Cizgi;
                cerceve.Appearance.Options.UseBackColor = true;
                var ic = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding((int)(14 * k), (int)(2 * k), (int)(8 * k), (int)(2 * k)), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
                ic.Appearance.BackColor = Color.White;
                ic.Appearance.Options.UseBackColor = true;
                ic.Controls.Add(yazi);
                cerceve.Controls.Add(ic);
                tablo.Controls.Add(cerceve);
                tablo.SetCell(cerceve, 0, i * 2);
            }
            serit.Controls.Add(tablo);
            form.Controls.Add(serit);
            // Başlığın hemen altına: önce başlık, sonra şerit yerleşsin
            if (form.Controls["baslikSeridi"] is { } baslik)
                form.Controls.SetChildIndex(serit, form.Controls.GetChildIndex(baslik));
        }

        for (var i = 0; i < kutular.Length; i++)
        {
            if (serit.Controls.Find("ozet" + i, true).FirstOrDefault() is not LabelControl yazi)
                continue;
            var (ad, deger, alt, renk) = kutular[i];
            yazi.Text = $"<size=+8><b><color={Hex(renk ?? Koyu)}>{deger}</color></b></size>   {ad}" +
                        $"  <color={Hex(Soluk)}><size=-1>· {alt}</size></color>";
        }
    }

    private static void Duzenle(Control kap)
    {
        foreach (Control c in kap.Controls)
        {
            switch (c)
            {
                case LayoutControl lc:
                    Yerlesim(lc);
                    break;
                case GridControl grid:
                    foreach (var v in grid.Views.OfType<GridView>())
                        Tablo(v);
                    break;
                case TileControl kutucuklar:
                    kutucuklar.AppearanceGroupText.ForeColor = Koyu;
                    break;
                case XtraTabControl sekme:
                    sekme.AppearancePage.Header.Font = new Font("Segoe UI Semibold", 9.5f);
                    break;
            }
            Duzenle(c);
        }
    }

    /// <summary>Başlıklı gruplar beyaz kart, aralar açık gri zemin olur. Sekmeli grupların sayfaları düz kalır.</summary>
    private static void Yerlesim(LayoutControl lc)
    {
        lc.BackColor = Zemin;
        lc.Root.AppearanceGroup.BackColor = Zemin;
        lc.Root.AppearanceGroup.Options.UseBackColor = true;
        foreach (var g in lc.Items.OfType<LayoutControlGroup>())
        {
            if (g == lc.Root || !g.GroupBordersVisible || g.ParentTabbedGroup is not null)
                continue;
            g.GroupStyle = GroupStyle.Card;
            g.AppearanceGroup.BackColor = Color.White;
            g.AppearanceGroup.Options.UseBackColor = true;
            g.AppearanceGroup.Font = new Font("Segoe UI Semibold", 10.5f);
            g.AppearanceGroup.ForeColor = Koyu;
            g.AppearanceGroup.Options.UseFont = true;
            g.AppearanceGroup.Options.UseForeColor = true;
        }
        foreach (var oge in lc.Items.OfType<LayoutControlItem>())
        {
            if (oge.TextVisible)
            {
                oge.AppearanceItemCaption.ForeColor = Soluk;
                oge.AppearanceItemCaption.Options.UseForeColor = true;
                // Alt alta duran kutular birbirine yapışmasın
                if (oge.Control is BaseEdit)
                {
                    var ek = 6 - oge.Spacing.Top - oge.Spacing.Bottom;
                    oge.Spacing = new DevExpress.XtraLayout.Utils.Padding(oge.Spacing.Left, oge.Spacing.Right, 3, 3);
                    // Yüksekliği tasarımda sabitlenmiş öğede boşluk kutunun yerinden yemesin: sınırlar boşluk kadar büyütülür
                    if (ek > 0 && oge.SizeConstraintsType == SizeConstraintsType.Custom)
                    {
                        if (oge.MaxSize.Height > 0)
                            oge.MaxSize = new Size(oge.MaxSize.Width, oge.MaxSize.Height + ek);
                        if (oge.MinSize.Height > 0)
                            oge.MinSize = new Size(oge.MinSize.Width, oge.MinSize.Height + ek);
                    }
                }
                // Etiket, yanındaki kutunun ortasına hizalanır (üstte kalıp kayık görünmesin); çok satırlı kutularda üstte kalır
                if (oge.Control is not MemoEdit)
                {
                    oge.AppearanceItemCaption.TextOptions.VAlignment = VertAlignment.Center;
                    oge.AppearanceItemCaption.Options.UseTextOptions = true;
                }
            }
        }
    }

    /// <summary>Yazıların çizildiği gerçek ölçek (%100 = 1); çalışırken eklenen kontrollerin boyutları bununla çarpılır.</summary>
    private static float Olcek(Control kontrol)
    {
        using var g = kontrol.CreateGraphics();
        return g.DpiY / 96f;
    }

    /// <summary>Verilen punto büyüklüğündeki bir satır yazının ekrandaki piksel yüksekliği.</summary>
    private static int YaziYuksekligi(float punto)
    {
        using var yazi = new Font("Segoe UI", punto, FontStyle.Bold);
        return TextRenderer.MeasureText("Ağ", yazi).Height;
    }

    /// <summary>Formun üstüne büyük başlık (form adı); solda modül renginde ince şerit.</summary>
    private static void BaslikEkle(Form form, Color renk)
    {
        form.BackColor = Zemin;
        // Çalışırken eklenen kontroller ekran ölçeğine göre otomatik büyümez; boyutlar ölçekle çarpılır
        var k = Olcek(form);
        var serit = new PanelControl { Name = "baslikSeridi", Dock = DockStyle.Top, Height = YaziYuksekligi(18f) + (int)(14 * k), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                                       Padding = new Padding((int)(16 * k), (int)(10 * k), (int)(16 * k), (int)(4 * k)) };
        serit.Appearance.BackColor = Zemin;
        serit.Appearance.Options.UseBackColor = true;
        var cizgi = new PanelControl { Dock = DockStyle.Left, Width = Math.Max(4, (int)(4 * k)), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        cizgi.Appearance.BackColor = renk;
        cizgi.Appearance.Options.UseBackColor = true;

        // Ekranın en üstündeki bilgi paragrafı gizlenir (yer açılsın; ekranın ne yaptığı başlığından ve düzeninden anlaşılır)
        if (KokOgesi(form, "lblBilgi") is { } bilgiOgesi)
            bilgiOgesi.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

        var baslik = new LabelControl
        {
            Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None, Padding = new Padding((int)(12 * k), 0, 0, 0),
            Text = form.Text,
        };
        baslik.Appearance.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
        baslik.Appearance.ForeColor = Koyu;
        baslik.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        serit.Controls.Add(baslik);

        // "Yenile" düğmesi başlığın sağına: ekrandaki asıl düğmenin tıklamasını çalıştırır (yenileme kodu aynı kalır)
        if (KokOgesi(form, "btnYenile") is { Control: SimpleButton asil } yenileOgesi)
        {
            yenileOgesi.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            var sag = new PanelControl { Dock = DockStyle.Right, Width = (int)(110 * k), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
                                         Padding = new Padding(0, (int)(4 * k), 0, (int)(4 * k)) };
            sag.Appearance.BackColor = Zemin;
            sag.Appearance.Options.UseBackColor = true;
            var yenile = new SimpleButton { Text = asil.Text, Dock = DockStyle.Fill };
            // Asıl düğme gizli olduğu için PerformClick çalışmaz; Click olayını tetikleyen OnClick doğrudan çağrılır.
            var tikla = typeof(Control).GetMethod("OnClick", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
            yenile.Click += (_, _) => tikla.Invoke(asil, [EventArgs.Empty]);
            sag.Controls.Add(yenile);
            serit.Controls.Add(sag);
        }

        serit.Controls.Add(cizgi);
        form.Controls.Add(serit);
    }
}
