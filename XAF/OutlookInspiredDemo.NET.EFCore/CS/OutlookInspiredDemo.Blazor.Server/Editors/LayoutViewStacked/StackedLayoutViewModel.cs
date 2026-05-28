using DevExpress.ExpressApp.Blazor.Components.Models;
using OutlookInspiredDemo.Module.BusinessObjects;

namespace OutlookInspiredDemo.Blazor.Server.Editors.LayoutViewStacked {

    public class StackedLayoutViewModel : ComponentModelBase {
        public IEnumerable<IStackedLayoutView> Data {
            get => GetPropertyValue<IEnumerable<IStackedLayoutView>>();
            set => SetPropertyValue(value);
        }
        public override Type ComponentType => typeof(StackedLayoutView);
    }
}
