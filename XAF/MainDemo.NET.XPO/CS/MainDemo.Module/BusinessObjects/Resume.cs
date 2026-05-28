using DevExpress.ExpressApp.Editors;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;

namespace MainDemo.Module.BusinessObjects;

[FileAttachment(nameof(File))]
[DefaultClassOptions, ImageName("BO_Resume")]
public class Resume : BaseObject {
    private Employee employee;
    private FileData file;
    public Resume(Session session)
        : base(session) {
    }
    [Aggregated, ExpandObjectMembers(ExpandObjectMembers.Never)]
    [FileTypeFilter("pdf-only", "PDF file", "*.pdf")]
    public FileData File {
        get {
            return file;
        }
        set {
            SetPropertyValue(nameof(File), ref file, value);
        }
    }
    [RuleRequiredField]
    public Employee Employee {
        get {
            return employee;
        }
        set {
            SetPropertyValue(nameof(Employee), ref employee, value);
        }
    }
    [Aggregated, Association("Resume-PortfolioFileData")]
    public XPCollection<PortfolioFileData> Portfolio {
        get {
            return GetCollection<PortfolioFileData>(nameof(Portfolio));
        }
    }
    [EditorAlias(EditorAliases.PdfViewerPropertyEditor)]
    public FileData ResumeView => File;
}
