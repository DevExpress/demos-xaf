using System.Text;
using DevExpress.ExpressApp.Blazor.Components.Models;
using DevExpress.ExpressApp.Blazor.Editors;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using Microsoft.AspNetCore.Components;
using OutlookInspiredDemo.Module.Editors;
using EditorAliases = OutlookInspiredDemo.Module.EditorAliases;

namespace OutlookInspiredDemo.Blazor.Server.Editors {
    [PropertyEditor(typeof(byte[]), EditorAliases.DxHtmlPropertyEditor, false)]
    [PropertyEditor(typeof(string), EditorAliases.DxHtmlPropertyEditor, false)]
    public class DxHtmlPropertyEditor(Type objectType, IModelMemberViewItem model) : BlazorPropertyEditorBase(objectType, model) {
        public override DxHtmlEditorModel ComponentModel => (DxHtmlEditorModel)base.ComponentModel;
        protected override RenderFragment CreateViewComponentCore(object dataContext) {
            var markup = this.GetPropertyDisplayValue(dataContext);
            var model = new StaticTextComponentModel() { Text = markup, UseMarkupString = true };
            return model.GetComponentContent();
        }
        protected override IComponentModel CreateComponentModel() {
            var model = new DxHtmlEditorModel() { Height = "500px" };
            model.MarkupChanged = EventCallback.Factory.Create<string>(this, value => {
                model.Markup = value;
                OnControlValueChanged();
                WriteValue();
            });

            return model;
        }
        protected override void WriteValueCore() {
            var markup = ControlValue?.ToString() ?? string.Empty;
            if(IsStringProperty()) {
                PropertyValue = markup;
            }
            else {
                PropertyValue = Utf8GetBytes(markup);
            }
        }
        protected override void ReadValueCore() {
            base.ReadValueCore();
            if(IsStringProperty()) {
                ComponentModel.Markup = PropertyValue as string;
                return;
            }

            if(PropertyValue is byte[] bytes && bytes.Length > 0) {
                ComponentModel.Markup = Utf8GetString(bytes);
            }
            else {
                ComponentModel.Markup = null;
            }
        }
        protected override object GetControlValueCore() => ComponentModel.Markup;

        bool IsStringProperty() => MemberInfo.MemberType == typeof(string);
        static byte[] Utf8GetBytes(string s) => s == null ? [] : Encoding.UTF8.GetBytes(s);
        static string Utf8GetString(byte[] bytes) => bytes == null || bytes.Length == 0 ? null : Encoding.UTF8.GetString(bytes);
    }
}
