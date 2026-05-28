using DevExpress.ExpressApp.Office.Win;
using DevExpress.XtraRichEdit;
using DevExpress.XtraRichEdit.API.Native;

namespace OutlookInspiredDemo.Win.Controllers {
    public class CustomizeShowInDocumentController : ShowInDocumentController {
        protected override MailMergeOptions CreateMailMergeOptions(RichEditDocumentServer documentServer) {
            var options = base.CreateMailMergeOptions(documentServer);
            options.MergeMode = MergeMode.NewSection;
            return options;
        }
    }
}
