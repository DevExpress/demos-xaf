using System.ComponentModel.DataAnnotations;
using DevExpress.Persistent.Base;

namespace OutlookInspiredDemo.Module.BusinessObjects {
    [ImageName("ProductQuickComparisons")]
    public class CustomerCommunication : OutlookInspiredBaseObject {
        public virtual Employee Employee { get; set; }
        public virtual CustomerEmployee CustomerEmployee { get; set; }
        public virtual DateTime Date { get; set; }
        [MaxLength(100)]
        public virtual string Type { get; set; }
        [EditorAlias(EditorAliases.DxHtmlPropertyEditor)]
        public virtual string Purpose { get; set; }
    }
}
