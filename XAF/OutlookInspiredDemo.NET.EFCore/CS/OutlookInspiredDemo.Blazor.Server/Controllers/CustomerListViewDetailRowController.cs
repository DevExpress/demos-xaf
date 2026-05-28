using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Blazor.Editors;
using OutlookInspiredDemo.Blazor.Server.Components;
using OutlookInspiredDemo.Module.BusinessObjects;

namespace OutlookInspiredDemo.Blazor.Server.Features.Customers {
    public class CustomerListViewDetailRowController : ViewController<ListView> {
        protected override void OnViewControlsCreated() {
            base.OnViewControlsCreated();
            if(View.Id == $"{nameof(Customer)}_ListView" && View.Editor is DxGridListEditor editor) {
                editor.GridModel.AutoCollapseDetailRow = true;
                editor.GridModel.DetailRowTemplate = context => {
                    var customer = (Customer)context.DataItem;
                    return CustomerDetailRow.Create(customer);
                };
            }
        }
    }
}
