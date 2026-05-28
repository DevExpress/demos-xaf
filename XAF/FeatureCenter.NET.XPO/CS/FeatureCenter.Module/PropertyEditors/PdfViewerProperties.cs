using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

namespace FeatureCenter.Module.PropertyEditors;

[NavigationItem(Captions.PropertyEditorsGroup)]
[ModelDefault("Caption", "PDF Viewer Properties")]
[ImageName("Action_Export_ToPDF")]
public class PdfViewerProperties(Session session) : BaseObject(session) {
    public string Name {
        get => GetPropertyValue<string>();
        set => SetPropertyValue(nameof(Name), value);
    }

    [FileTypeFilter("pdf-only", "PDF file", "*.pdf")]
    public FileData File {
        get => GetPropertyValue<FileData>();
        set => SetPropertyValue(nameof(File), value);
    }

    [EditorAlias(EditorAliases.PdfViewerPropertyEditor)]
    public FileData FileDataViewer => File;

    [EditorAlias(EditorAliases.PdfViewerPropertyEditor)]
    public byte[] ByteArrayViewer => File.Content;

    public override void AfterConstruction() {
        base.AfterConstruction();
        File = new FileData(Session);
    }
}
