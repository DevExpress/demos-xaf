using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Blazor.Editors;

namespace OutlookInspiredDemo.Blazor.Server.Controllers {
    public class DxGridListEditorRowClickController : ViewController<ListView> {
        protected override void OnViewControlsCreated() {
            base.OnViewControlsCreated();
            if (View.Editor is not DxGridListEditor editor) return;
            editor.RowClickMode = RowClickMode.SelectOnSingleProcessOnDouble;
        }
    }
}
