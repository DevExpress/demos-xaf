using System.ComponentModel;
using DevExpress.Persistent.BaseImpl.EF;
using OutlookInspiredDemo.Module.Attributes.Appearance;

namespace OutlookInspiredDemo.Module.BusinessObjects{
    [DeactivateAction("ShowInDocument", Context = "Any;Employee_ListView;")]
    [DeactivateAction("Save", "SaveAndClose", "SaveAndNew", "ShowAllContexts", "NextObject", "PreviousObject",
        Context = Customer.GridViewDetailView + ";" + Customer.LayoutViewDetailView)]
    [DeactivateAction("OpenObject",
        Context = Customer.MapsDetailView + ";" + Employee.MapsDetailView + ";" + Product.MapsDetailView + ";" +
                                              Order.MapsDetailView + ";")]
    public abstract class OutlookInspiredBaseObject : BaseObject {
        protected const string CurrencyType = "decimal(18, 2)";
        [Browsable(false)]
        public virtual long IdInt64 { get; set; }
    }
}
