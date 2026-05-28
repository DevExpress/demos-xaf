using System.ComponentModel;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

namespace FeatureCenter.Module.PropertyEditors;

[NavigationItem(Captions.PropertyEditorsGroup)]
[ImageName("Action_Inline_Edit")]
public class TagBoxListProperties(Session session) : BaseObject(session) {
    public const string TagBoxListPropertiesAssociationName = $"{nameof(TagBoxListProperties)}_{nameof(TagBoxListLookupItem)}";

    public string Name {
        get => GetPropertyValue<string>();
        set => SetPropertyValue(nameof(Name), value);
    }

    [Association(TagBoxListPropertiesAssociationName)]
    [EditorAlias(EditorAliases.TagBoxListPropertyEditor)]
    public XPCollection<TagBoxListLookupItem> SelectedItems {
        get => GetCollection<TagBoxListLookupItem>();
    }
}

[ModelDefault("Caption", "Selected Items")]
[ImageName("Action_Inline_Edit")]
public class TagBoxListLookupItem(Session session) : BaseObject(session) {
    [Association(TagBoxListProperties.TagBoxListPropertiesAssociationName)]
    [Browsable(false)]
    public XPCollection<TagBoxListProperties> UsedBy {
        get => GetCollection<TagBoxListProperties>();
    }

    public string Name {
        get => GetPropertyValue<string>();
        set => SetPropertyValue(nameof(Name), value);
    }
}
