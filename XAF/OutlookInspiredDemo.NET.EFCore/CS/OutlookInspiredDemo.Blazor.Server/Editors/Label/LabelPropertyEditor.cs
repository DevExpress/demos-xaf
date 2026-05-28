using DevExpress.ExpressApp.Blazor.Editors;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using OutlookInspiredDemo.Module.Attributes;
using EditorAliases = OutlookInspiredDemo.Module.EditorAliases;

namespace OutlookInspiredDemo.Blazor.Server.Editors.Label {
    [PropertyEditor(typeof(string), EditorAliases.LabelPropertyEditor, false)]
    public class LabelPropertyEditor(Type objectType, IModelMemberViewItem model)
        : BlazorPropertyEditorBase(objectType, model) {
        public override LabelModel ComponentModel => (LabelModel)base.ComponentModel;
        protected override LabelModel CreateComponentModel()
            => new() { Style = MemberInfo.FindAttribute<FontSizeDeltaAttribute>()?.Style() };

        protected override void ReadValueCore() {
            base.ReadValueCore();
            ComponentModel.Text = PropertyValue?.ToString();
        }
        protected override object GetControlValueCore() => ComponentModel.Text;
    }
}
