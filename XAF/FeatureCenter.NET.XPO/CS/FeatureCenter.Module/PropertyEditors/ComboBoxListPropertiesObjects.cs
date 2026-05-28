using System.ComponentModel;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

namespace FeatureCenter.Module.PropertyEditors;

[NavigationItem(Captions.PropertyEditorsGroup)]
[ImageName("ItemTypeChecked")]
public class ComboBoxListProperties(Session session) : BaseObject(session) {
    public const string ComboBoxListPropertiesAssociationName = $"{nameof(ComboBoxListProperties)}_{nameof(ComboBoxListLookupItem)}";

    public string Name {
        get => GetPropertyValue<string>();
        set => SetPropertyValue(nameof(Name), value);
    }

    [Association(ComboBoxListPropertiesAssociationName)]
    [EditorAlias(EditorAliases.ComboBoxListPropertyEditor)]
    public XPCollection<ComboBoxListLookupItem> SelectedItems {
        get => GetCollection<ComboBoxListLookupItem>();
    }
}

[ModelDefault("Caption", "Selected Items")]
[ImageName("ItemTypeChecked")]
public class ComboBoxListLookupItem(Session session) : BaseObject(session) {
    [Association(ComboBoxListProperties.ComboBoxListPropertiesAssociationName)]
    [Browsable(false)]
    public XPCollection<ComboBoxListProperties> UsedBy {
        get => GetCollection<ComboBoxListProperties>();
    }

    public string Name {
        get => GetPropertyValue<string>();
        set => SetPropertyValue(nameof(Name), value);
    }
}
