using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Blazor.Utils;
using DevExpress.ExpressApp.Office.Blazor.Controllers;
using DevExpress.ExpressApp.Office.Blazor.Editors;

namespace OutlookInspiredDemo.Blazor.Server.Controllers {
    public class CustomizeMergedDocumentController : ObjectViewController<DetailView, BlazorRichTextMailMergeObject> {
        protected override void OnActivated() {
            base.OnActivated();
            View.CustomizeViewItemControl<RichTextPropertyEditor>(this, richTextEditor => {
                richTextEditor.ComponentModel.CssClass += " xaf-richedit-mergemail";
            });
        }
    }
}
