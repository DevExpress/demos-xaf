using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Templates;
using DevExpress.Persistent.Base;
using OutlookInspiredDemo.Module.BusinessObjects;

namespace OutlookInspiredDemo.Module.Features.Orders {
    public class PayController : ObjectViewController<ObjectView, Order> {
        private void EditInvoiceActionOnExecuted(object sender, ActionBaseEventArgs e) {
            var order = ViewCurrentObject;
            order.PaymentTotal = order.TotalAmount;
            ObjectSpace.CommitChanges();
        }

        public PayController() {
            var payOrderAction = new SimpleAction(this, "PayOrder", PredefinedCategory.Edit) {
                ImageName = "Payment",
                SelectionDependencyType = SelectionDependencyType.RequireSingleObject,
                PaintStyle = ActionItemPaintStyle.Image,
                TargetObjectsCriteria = CriteriaOperator.FromLambda<Order>(order => order.PaymentStatus == PaymentStatus.Unpaid).ToString(),
                ToolTip = "Mark as paid"
            };
            payOrderAction.Executed += EditInvoiceActionOnExecuted;
        }
    }
}
