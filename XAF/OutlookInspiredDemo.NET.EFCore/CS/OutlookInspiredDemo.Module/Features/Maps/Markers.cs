using System.Collections.ObjectModel;
using DevExpress.ExpressApp;
using DevExpress.Persistent.Base;
using OutlookInspiredDemo.Module.BusinessObjects;

namespace OutlookInspiredDemo.Module.Features.Maps{
    public interface IRouteMapsMarker:IMapsMarker{
        
    }

    public interface ISalesMapsMarker:IMapsMarker,IObjectSpaceLink{
        ObservableCollection<MapItem> Sales{ get; set; }
        ObservableCollection<MapItem> CitySales{ get; set; }
        IEnumerable<Order> Orders{ get; }
        
    }
}   
