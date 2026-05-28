using DevExpress.Blazor;
using DevExpress.ExpressApp.Blazor.Components.Models;
using DevExpress.Persistent.Base;

namespace OutlookInspiredDemo.Blazor.Server.Editors.Maps {
    public class DxMapHomeOfficeComponentModel : ComponentModelBase {
        public override Type ComponentType => typeof(DxMapHomeOfficeComponent);
        public IMapsMarker Office {
            get => GetPropertyValue<IMapsMarker>();
            set => SetPropertyValue(value);
        }
        public IMapsMarker Center {
            get => GetPropertyValue<IMapsMarker>();
            set => SetPropertyValue(value);
        }
        public MapRouteMode MapRouteMode {
            get => GetPropertyValue<MapRouteMode>();
            set => SetPropertyValue(value);
        }
    }
}
