using DevExpress.ExpressApp;
using OutlookInspiredDemo.Module.BusinessObjects;
using OutlookInspiredDemo.Win.Editors.GridListEditor;

namespace OutlookInspiredDemo.Win.Features.Customers{
    public class CustomerColumnViewListEditorController:ObjectViewController<ListView,Customer>{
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

        private void ListEditorOnColumnViewControlCreating(object sender, ColumnViewControlCreatingArgs e) 
            => e.Control =View.Id== Customer.LayoutViewListView?new CustomerLayoutView():new CustomerGridView();
    }
}
