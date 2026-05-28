using DevExpress.ExpressApp.Blazor.Components.Models;
using Microsoft.AspNetCore.Components;
using OutlookInspiredDemo.Module.BusinessObjects;

namespace OutlookInspiredDemo.Blazor.Server.Editors.LayoutView {

    public class LayoutViewModel : ComponentModelBase {
        public IEnumerable<ILayoutViewItem> Data {
            get => GetPropertyValue<IEnumerable<ILayoutViewItem>>();
            set => SetPropertyValue(value);
        }
        public EventCallback<object> SelectionChanged {
            get => GetPropertyValue<EventCallback<object>>();
            set => SetPropertyValue(value);
        }
        public EventCallback ProcessSelectedObject {
            get => GetPropertyValue<EventCallback>();
            set => SetPropertyValue(value);
        }
        public override Type ComponentType => typeof(LayoutView);
    }
}
