using DevExpress.ExpressApp;
using OutlookInspiredDemo.Module.BusinessObjects;
using OutlookInspiredDemo.Win.Editors.GridListEditor;

namespace OutlookInspiredDemo.Win.Features.Employees{
    public class EmployeeColumnViewListEditorController:ObjectViewController<ListView,Employee>{
        protected override void OnActivated(){
            base.OnActivated();
            if (View.Editor is not ColumnViewListEditor listEditor) return;
            listEditor.ColumnViewControlCreating+=ListEditorOnColumnViewControlCreating;
        }

        protected override void OnDeactivated(){
            base.OnDeactivated();
            if (View.Editor is not ColumnViewListEditor listEditor) return;
            listEditor.ColumnViewControlCreating-=ListEditorOnColumnViewControlCreating;
        }

        private void ListEditorOnColumnViewControlCreating(object sender, ColumnViewControlCreatingArgs e) => e.Control = new EmployeesLayoutView();
    }
}
