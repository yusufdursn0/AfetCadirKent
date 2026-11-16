using AfetCadirKent.Entities.Ortak;
using DevExpress.Data.Filtering;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AfetCadirKent.UI.Altyapi;

/// <summary>
/// Açılır listede yazılan metni kaydın herhangi bir yerinde arar (ör. aile no'nun sonu ya da aile adı). Karşılaştırma
/// Türkçe karakter ve büyük/küçük harf farkı gözetmez; kayıtta <see cref="TurkceMetin.Normallestir"/> ile hazırlanmış bir
/// arama alanı bulunmalıdır. (AutoFilter modu yalnızca baştan eşleşir ve eşleşmeyen harfi kutuya yazdırmaz.)
/// </summary>
public static class LookUpAramasi
{
    public static void IcerenleriGoster(LookUpEdit liste, string aramaAlani)
    {
        liste.Properties.SearchMode = SearchMode.AutoSearch;
        // Süzgeç yalnızca listenin sütunlarındaki alanları görür; arama alanı gizli sütun olarak eklenir.
        liste.Properties.Columns.Add(new LookUpColumnInfo(aramaAlani) { Visible = false });
        liste.PopupFilter += (_, e) =>
        {
            if (string.IsNullOrWhiteSpace(e.SearchText))
                return;
            e.SuppressSearchCriteria = true;
            e.Criteria = new FunctionOperator(FunctionOperatorType.Contains,
                new OperandProperty(aramaAlani), new OperandValue(TurkceMetin.Normallestir(e.SearchText)));
        };
    }
}
