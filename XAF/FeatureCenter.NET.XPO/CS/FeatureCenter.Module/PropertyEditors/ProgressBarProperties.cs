using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Editors;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

namespace FeatureCenter.Module.PropertyEditors;

[NavigationItem(Captions.PropertyEditorsGroup)]
[DefaultListViewOptions(allowEdit: true, NewItemRowPosition.Top)]
[ImageName("InProgress")]
public class ProgressBarProperties(Session session) : BaseObject(session) {
    public string Name {
        get => GetPropertyValue<string>();
        set => SetPropertyValue(nameof(Name), value);
    }

    [EditorAlias(EditorAliases.ProgressBarPropertyEditor)]
    public int IntegerValue {
        get => GetPropertyValue<int>();
        set => SetPropertyValue(nameof(IntegerValue), value);
    }

    [EditorAlias(EditorAliases.ProgressBarPropertyEditor)]
    public double DoubleValue {
        get => GetPropertyValue<double>();
        set => SetPropertyValue(nameof(DoubleValue), value);
    }

    [EditorAlias(EditorAliases.ProgressBarPropertyEditor)]
    public decimal DecimalValue {
        get => GetPropertyValue<decimal>();
        set => SetPropertyValue(nameof(DecimalValue), value);
    }
}
