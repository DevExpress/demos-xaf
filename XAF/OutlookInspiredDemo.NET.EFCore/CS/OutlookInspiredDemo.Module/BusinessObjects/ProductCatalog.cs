using System.ComponentModel;

namespace OutlookInspiredDemo.Module.BusinessObjects{
    public class ProductCatalog :OutlookInspiredBaseObject{
        public virtual Product Product { get; set; }
        [Browsable(false)]
        public virtual Guid? ProductId { get; set; }
        public  virtual byte[] PDF { get; set; }
    }
}
