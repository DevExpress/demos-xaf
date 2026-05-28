using DevExpress.ExpressApp.Office.Blazor.Controllers;
using DevExpress.XtraRichEdit;
using DevExpress.XtraRichEdit.API.Native;

namespace OutlookInspiredDemo.Blazor.Server.Controllers {
    public class CustomizeShowInDocumentController : BlazorShowInDocumentController {
        protected override MailMergeOptions CreateMailMergeOptions(RichEditDocumentServer documentServer) {
            var options = base.CreateMailMergeOptions(documentServer);
            options.MergeMode = MergeMode.NewSection;
            return options;
        }
    }
}
