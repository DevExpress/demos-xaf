using System.ComponentModel;
using System.Text;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.Validation;


namespace OutlookInspiredDemo.Module.BusinessObjects {
    [ImageName("AttachFile")]
    public class TaskAttachedFile : OutlookInspiredBaseObject {

        public virtual EmployeeTask EmployeeTask { get; set; }
        [ExpandObjectMembers(ExpandObjectMembers.Never), RuleRequiredField()]
        [FileTypeFilter("pdf-only", "PDF file", "*.pdf")]
        public virtual FileData File { get; set; }
        [Browsable(false)]
        public virtual Guid? EmployeeTaskId { get; set; }

        [EditorAlias(DevExpress.ExpressApp.Editors.EditorAliases.PdfViewerPropertyEditor)]
        public virtual FileData Preview => File;
    }
}
