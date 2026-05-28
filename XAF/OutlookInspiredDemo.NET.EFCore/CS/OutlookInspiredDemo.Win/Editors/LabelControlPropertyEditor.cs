using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Win.Editors;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using OutlookInspiredDemo.Module.Attributes;
using EditorAliases = OutlookInspiredDemo.Module.EditorAliases;

namespace OutlookInspiredDemo.Win.Editors {
    [PropertyEditor(typeof(string), EditorAliases.LabelPropertyEditor, false)]
    public class LabelControlPropertyEditor : WinPropertyEditor {
        public LabelControlPropertyEditor(Type objectType, IModelMemberViewItem model) : base(objectType, model)
            => ControlBindingProperty = "Text";

        public override bool CanFormatPropertyValue => true;

        protected override object CreateControlCore()
            => new LabelControl {
                BorderStyle = BorderStyles.NoBorder,
                AutoSizeMode = LabelAutoSizeMode.None,
                AutoEllipsis = true,
                ShowLineShadow = false,
                Appearance ={
                    FontSizeDelta = MemberInfo.FindAttribute<FontSizeDeltaAttribute>()?.Delta??0,
                    TextOptions = { WordWrap = (MemberInfo.Size == -1||MemberInfo.MemberType==typeof(byte[]))? WordWrap.Wrap:WordWrap.Default}
                }
            };

        protected override void ReadValueCore() {
            Control.Text = PropertyValue?.ToString();
        }
    }
}
