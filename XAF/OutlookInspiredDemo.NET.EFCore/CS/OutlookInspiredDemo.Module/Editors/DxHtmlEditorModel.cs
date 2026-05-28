using DevExpress.Blazor;
using DevExpress.Blazor.Office;
using DevExpress.ExpressApp.Blazor.Components.Models;
using Microsoft.AspNetCore.Components;

namespace OutlookInspiredDemo.Module.Editors {
    public class DxHtmlEditorModel : DxComponentModelBase {
        public override Type ComponentType => typeof(DxHtmlEditor);
        public string Markup {
            get => GetPropertyValue<string>();
            set => SetPropertyValue(value);
        }
        public string Height {
            get => GetPropertyValue<string>();
            set => SetPropertyValue(value);
        }
        public EventCallback<string> MarkupChanged {
            get => GetPropertyValue<EventCallback<string>>();
            set => SetPropertyValue(value);
        }
        public EventCallback<IToolbar> CustomizeToolbar {
            get => GetPropertyValue<EventCallback<IToolbar>>();
            set => SetPropertyValue(value);
        }
    }
}
