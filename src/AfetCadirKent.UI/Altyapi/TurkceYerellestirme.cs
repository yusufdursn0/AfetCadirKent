using DevExpress.Dialogs.Core.Localization;
using DevExpress.XtraBars.Localization;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraPrinting.Localization;

namespace AfetCadirKent.UI.Altyapi;

/// <summary>
/// DevExpress'in hazır Türkçe kaynak paketi kurulu olmadığından ekranda görünen ortak metinler burada Türkçeleştirilir.
/// Listede olmayan metinler DevExpress'in varsayılanıyla gösterilir.
/// </summary>
public static class TurkceYerellestirme
{
    public static void Uygula()
    {
        Localizer.Active = new EditorMetinleri();
        GridLocalizer.Active = new GridMetinleri();
        PreviewLocalizer.Active = new OnizlemeMetinleri();
        BarLocalizer.Active = new SeritMetinleri();
        DialogsLocalizer.Active = new DosyaPenceresiMetinleri();
    }

    /// <summary>Rapor kaydetme ve yedek seçme pencerelerinin (XtraSaveFileDialog / XtraOpenFileDialog) metinleri.</summary>
    private sealed class DosyaPenceresiMetinleri : DialogsLocalizer
    {
        public override string GetLocalizedString(DialogsStringId id) => id switch
        {
            DialogsStringId.SaveFileDialogDefaultTitle => "Farklı kaydet",
            DialogsStringId.OpenFileDialogDefaultTitle => "Aç",
            DialogsStringId.FolderBrowserDialogDefaultTitle => "Klasör seç",
            DialogsStringId.SaveFileDialogOkButtonText => "Kaydet",
            DialogsStringId.OpenFileDialogOkButtonText => "Aç",
            DialogsStringId.OkButtonText => "Tamam",
            DialogsStringId.CancelButtonText => "Vazgeç",
            DialogsStringId.FileNameLabelText => "Dosya adı:",
            DialogsStringId.NewStyleFolderBrowserFileNameLabelText => "Klasör:",
            DialogsStringId.NewFolderButtonText => "Yeni klasör",
            DialogsStringId.NewFolderText => "Yeni klasör",
            DialogsStringId.MakeNewFolderButtonText => "Yeni klasör oluştur",
            DialogsStringId.DetailsView_NameColumnCaption => "Ad",
            DialogsStringId.DetailsView_DateModifiedColumnCaption => "Değiştirme tarihi",
            DialogsStringId.DetailsView_TypeColumnCaption => "Tür",
            DialogsStringId.DetailsView_SizeColumnCaption => "Boyut",
            DialogsStringId.ExtraLargeViewMode => "Çok büyük simgeler",
            DialogsStringId.LargeViewMode => "Büyük simgeler",
            DialogsStringId.MediumViewMode => "Orta simgeler",
            DialogsStringId.SmallViewMode => "Küçük simgeler",
            DialogsStringId.ListViewMode => "Liste",
            DialogsStringId.DetailsViewMode => "Ayrıntılar",
            DialogsStringId.TilesViewMode => "Döşemeler",
            DialogsStringId.ContentViewMode => "İçerik",
            DialogsStringId.EmptyViewText => "Bu klasör boş.",
            DialogsStringId.ItemsEnumerationViewText => "Yükleniyor...",
            DialogsStringId.FileNotSelectedText => "Önizleme için bir dosya seçin.",
            DialogsStringId.NoPreviewAvailableText => "Önizleme yok.",
            DialogsStringId.PromptMessagesCaption => "Farklı kaydet",
            DialogsStringId.MessageBoxCaption => "Hata",
            DialogsStringId.PathError_Caption => "Dosya Gezgini",
            DialogsStringId.PathError_MessageFormatString => "'{0}' bulunamadı. Yazımı kontrol edip yeniden deneyin.",
            DialogsStringId.PathNotExistsMessage => "Yol bulunamadı.\nYolu kontrol edip yeniden deneyin.",
            DialogsStringId.FileNotFoundMessage => "Dosya bulunamadı.\nDosya adını kontrol edip yeniden deneyin.",
            DialogsStringId.InvalidFileNameMessage => "Dosya adı geçerli değil.",
            DialogsStringId.InvalidFolderNameMessage => "Klasör adı geçerli değil.",
            DialogsStringId.OverwritePromptMessage => "{0} zaten var.\nÜzerine yazılsın mı?",
            DialogsStringId.CreatePromptMessage => "{0} yok.\nOluşturulsun mu?",
            DialogsStringId.FileIsReadOnlyMessage => "Bu dosya salt okunur.\nFarklı bir dosya adıyla yeniden deneyin.",
            DialogsStringId.SaveFileDialogFolderWritePermissionMessage =>
                "{0}\nBu konuma kaydetme izniniz yok.\nYöneticiden izin isteyin.\n\nBunun yerine {1} klasörüne kaydedilsin mi?",
            DialogsStringId.WideFolderBrowserInvalidFolderLocation => "Bu konum bu programla açılamaz.\nLütfen başka bir konum seçin.",
            DialogsStringId.UserCustomWildcard => "Özel",
            _ => base.GetLocalizedString(id),
        };
    }

    /// <summary>Pencere başlığındaki düğmelerin ve Ribbon görünüm seçeneklerinin ipuçları.</summary>
    private sealed class SeritMetinleri : BarLocalizer
    {
        public override string GetLocalizedString(BarString id) => id switch
        {
            BarString.CloseButton => "Kapat",
            BarString.MinimizeButton => "Simge durumuna küçült",
            BarString.MaximizeButton => "Ekranı kapla",
            BarString.RestoreButton => "Önceki boyuta getir",
            BarString.HelpButton => "Yardım",
            BarString.FullScreenButton => "Menü görünümü",
            BarString.ExpandRibbonSuperTipHeader => "Menüyü genişlet (Ctrl+F1)",
            BarString.CollapseRibbonSuperTipHeader => "Menüyü daralt (Ctrl+F1)",
            BarString.ExpandRibbonSuperTipText => "Bir komuta tıkladıktan sonra da menü açık kalır",
            BarString.CollapseRibbonSuperTipText => "Menüde yalnızca sekme adlarını göster",
            BarString.RibbonFullScreenItemCaption => "Menüyü otomatik gizle",
            BarString.RibbonFullScreenMenuItemCaption => "Tam ekran",
            BarString.RibbonFullScreenItemDescription => "Menüyü gizler. Göstermek için pencerenin üstüne tıklayın.",
            BarString.RibbonMinimizedItemCaption => "Sekmeleri göster",
            BarString.RibbonMinimizedItemDescription => "Yalnızca sekmeler görünür; komutlar için bir sekmeye tıklayın.",
            BarString.RibbonExpandedItemCaption => "Sekmeleri ve komutları göster",
            BarString.RibbonExpandedItemDescription => "Sekmeler ve komutlar her zaman görünür.",
            BarString.ShowRibbonGroupHeader => "Menüyü göster",
            _ => base.GetLocalizedString(id),
        };
    }

    private sealed class EditorMetinleri : Localizer
    {
        public override string GetLocalizedString(StringId id) => id switch
        {
            StringId.XtraMessageBoxOkButtonText => "Tamam",
            StringId.XtraMessageBoxCancelButtonText => "Vazgeç",
            StringId.XtraMessageBoxYesButtonText => "Evet",
            StringId.XtraMessageBoxNoButtonText => "Hayır",
            StringId.XtraMessageBoxAbortButtonText => "Durdur",
            StringId.XtraMessageBoxRetryButtonText => "Yeniden dene",
            StringId.XtraMessageBoxIgnoreButtonText => "Yok say",
            StringId.OK => "Tamam",
            StringId.Cancel => "Vazgeç",
            StringId.TextEditMenuCopy => "Kopyala",
            StringId.TextEditMenuCut => "Kes",
            StringId.TextEditMenuPaste => "Yapıştır",
            StringId.TextEditMenuDelete => "Sil",
            StringId.TextEditMenuSelectAll => "Tümünü seç",
            StringId.TextEditMenuUndo => "Geri al",
            StringId.DateEditToday => "Bugün",
            StringId.DateEditClear => "Temizle",
            StringId.TakePictureDialogTitle => "Kamerayla fotoğraf çek",
            StringId.TakePictureDialogCapture => "Çek",
            StringId.TakePictureDialogTryAgain => "Yeniden çek",
            StringId.TakePictureDialogSave => "Kullan",
            StringId.TakePictureMenuItem => "Kamerayla fotoğraf çek",
            StringId.CameraDeviceNotFound => "Kamera bulunamadı. Kameranın bağlı olduğunu kontrol edin.",
            StringId.CameraDeviceIsBusy => "Kamera başka bir uygulama tarafından kullanılıyor.",
            StringId.CameraSettingsCaption => "Kamera ayarları",
            StringId.CameraSettingsActiveDevice => "Kamera",
            StringId.CameraSettingsResolution => "Çözünürlük",
            StringId.CameraSettingsBrightness => "Parlaklık",
            StringId.CameraSettingsContrast => "Karşıtlık",
            StringId.CameraSettingsDesaturate => "Siyah beyaz",
            StringId.CameraSettingsDefaults => "Varsayılanlar",
            _ => base.GetLocalizedString(id),
        };
    }

    private sealed class GridMetinleri : GridLocalizer
    {
        public override string GetLocalizedString(GridStringId id) => id switch
        {
            GridStringId.GridGroupPanelText => "Gruplamak için bir sütun başlığını buraya sürükleyin",
            GridStringId.FindControlFindButton => "Bul",
            GridStringId.FindControlClearButton => "Temizle",
            GridStringId.FindNullPrompt => "Aranacak metni yazın…",
            GridStringId.MenuColumnSortAscending => "Artan sırala",
            GridStringId.MenuColumnSortDescending => "Azalan sırala",
            GridStringId.MenuColumnClearSorting => "Sıralamayı kaldır",
            GridStringId.MenuColumnGroup => "Bu sütuna göre grupla",
            GridStringId.MenuColumnUnGroup => "Gruplamayı kaldır",
            GridStringId.MenuColumnBestFit => "En uygun genişlik",
            GridStringId.MenuColumnBestFitAllColumns => "Tüm sütunlarda en uygun genişlik",
            GridStringId.MenuColumnFindFilterShow => "Arama panelini göster",
            GridStringId.MenuColumnFindFilterHide => "Arama panelini gizle",
            GridStringId.MenuColumnAutoFilterRowShow => "Filtre satırını göster",
            GridStringId.MenuColumnAutoFilterRowHide => "Filtre satırını gizle",
            GridStringId.MenuColumnClearFilter => "Filtreyi kaldır",
            GridStringId.MenuColumnFilterEditor => "Filtre düzenleyici…",
            GridStringId.MenuColumnColumnCustomization => "Sütun seçici",
            GridStringId.MenuColumnRemoveColumn => "Sütunu gizle",
            _ => base.GetLocalizedString(id),
        };
    }

    /// <summary>Aile fişi ve rapor önizleme penceresinin menü, araç ipucu ve durum çubuğu metinleri.</summary>
    private sealed class OnizlemeMetinleri : PreviewLocalizer
    {
        public override string GetLocalizedString(PreviewStringId id) => id switch
        {
            PreviewStringId.PreviewForm_Caption => "Önizleme",
            PreviewStringId.MenuItem_File => "&Dosya",
            PreviewStringId.MenuItem_View => "&Görünüm",
            PreviewStringId.MenuItem_Background => "&Arka plan",
            PreviewStringId.MenuItem_PageSetup => "Sayfa ya&pısı...",
            PreviewStringId.MenuItem_Print => "&Yazdır...",
            PreviewStringId.MenuItem_PrintDirect => "&Hızlı yazdır",
            PreviewStringId.MenuItem_PrintSelection => "Yazdır...",
            PreviewStringId.MenuItem_Export => "&Dışa aktar",
            PreviewStringId.MenuItem_Send => "&E-postayla gönder",
            PreviewStringId.MenuItem_Exit => "&Kapat",
            PreviewStringId.MenuItem_PageLayout => "&Sayfa düzeni",
            PreviewStringId.MenuItem_ViewToolbar => "&Araç çubuğu",
            PreviewStringId.MenuItem_ViewStatusbar => "&Durum çubuğu",
            PreviewStringId.MenuItem_ViewContinuous => "&Kesintisiz",
            PreviewStringId.MenuItem_ViewFacing => "&Karşılıklı sayfalar",
            PreviewStringId.MenuItem_Watermark => "&Filigran...",
            PreviewStringId.MenuItem_BackgrColor => "&Renk...",
            PreviewStringId.MenuItem_ZoomPageWidth => "Sayfa genişliği",
            PreviewStringId.MenuItem_ZoomTextWidth => "Metin genişliği",
            PreviewStringId.MenuItem_ZoomWholePage => "Tüm sayfa",
            PreviewStringId.MenuItem_ZoomTwoPages => "İki sayfa",
            PreviewStringId.MenuItem_PdfDocument => "PDF dosyası",
            PreviewStringId.MenuItem_XlsxDocument => "Excel (XLSX) dosyası",
            PreviewStringId.MenuItem_XlsDocument => "Excel (XLS) dosyası",
            PreviewStringId.MenuItem_DocxDocument => "Word (DOCX) dosyası",
            PreviewStringId.MenuItem_RtfDocument => "RTF dosyası",
            PreviewStringId.MenuItem_TxtDocument => "Metin dosyası",
            PreviewStringId.MenuItem_CsvDocument => "CSV dosyası",
            PreviewStringId.MenuItem_HtmDocument => "HTML dosyası",
            PreviewStringId.MenuItem_MhtDocument => "MHT dosyası",
            PreviewStringId.MenuItem_GraphicDocument => "Resim dosyası",
            PreviewStringId.MenuItem_Copy => "Kopyala",
            PreviewStringId.SB_PageOfPages => "Sayfa {0} / {1}",
            PreviewStringId.SB_PageInfo => "{0} / {1}",
            PreviewStringId.SB_ZoomFactor => "Yakınlaştırma: ",
            PreviewStringId.SB_PageOfPagesHint => "Belgedeki sayfa numarası. Sayfaya gitmek için tıklayın.",
            PreviewStringId.TB_TTip_Customize => "Özelleştir",
            PreviewStringId.TB_TTip_Print => "Yazdır",
            PreviewStringId.TB_TTip_PrintDirect => "Hızlı yazdır",
            PreviewStringId.TB_TTip_PageSetup => "Sayfa yapısı",
            PreviewStringId.TB_TTip_Magnifier => "Büyüteç",
            PreviewStringId.TB_TTip_ZoomIn => "Yakınlaştır",
            PreviewStringId.TB_TTip_ZoomOut => "Uzaklaştır",
            PreviewStringId.TB_TTip_Zoom => "Yakınlaştırma",
            PreviewStringId.TB_TTip_Search => "Ara",
            PreviewStringId.TB_TTip_FirstPage => "İlk sayfa",
            PreviewStringId.TB_TTip_PreviousPage => "Önceki sayfa",
            PreviewStringId.TB_TTip_NextPage => "Sonraki sayfa",
            PreviewStringId.TB_TTip_LastPage => "Son sayfa",
            PreviewStringId.TB_TTip_MultiplePages => "Birden çok sayfa",
            PreviewStringId.TB_TTip_Backgr => "Arka plan",
            PreviewStringId.TB_TTip_Close => "Önizlemeyi kapat",
            PreviewStringId.TB_TTip_EditPageHF => "Üst ve alt bilgi",
            PreviewStringId.TB_TTip_HandTool => "El aracı",
            PreviewStringId.TB_TTip_Export => "Dışa aktar...",
            PreviewStringId.TB_TTip_Send => "E-postayla gönder...",
            PreviewStringId.TB_TTip_Map => "Belge haritası",
            PreviewStringId.TB_TTip_Thumbnails => "Küçük resimler",
            PreviewStringId.TB_TTip_Parameters => "Parametreler",
            PreviewStringId.TB_TTip_Watermark => "Filigran",
            PreviewStringId.TB_TTip_Scale => "Ölçek",
            PreviewStringId.TB_TTip_Open => "Belge aç",
            PreviewStringId.TB_TTip_Save => "Belgeyi kaydet",
            _ => base.GetLocalizedString(id),
        };
    }
}
