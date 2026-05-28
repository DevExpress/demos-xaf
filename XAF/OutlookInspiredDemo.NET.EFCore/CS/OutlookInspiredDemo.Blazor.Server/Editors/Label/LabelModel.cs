using DevExpress.ExpressApp.Blazor.Components.Models;

namespace OutlookInspiredDemo.Blazor.Server.Editors.Label {

    public class LabelModel : ComponentModelBase {
        public string Text {
            get => GetPropertyValue<string>();
            set => SetPropertyValue(value);
        }

        public string Style {
            get => GetPropertyValue<string>();
            set => SetPropertyValue(value);
        }
        public override Type ComponentType => typeof(Label);
    }
}
