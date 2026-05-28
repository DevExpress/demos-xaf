using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Templates;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using OutlookInspiredDemo.Module.BusinessObjects;
using OutlookInspiredDemo.Module.Features.Reports;
using static OutlookInspiredDemo.Module.DatabaseUpdate.Updater;
using static OutlookInspiredDemo.Module.OutlookInspiredModule;

namespace OutlookInspiredDemo.Module.Features.Orders {
    public class OrdersReportController : ObjectViewController<ObjectView, Order>, IReportController {
        private void ReportActionOnExecuted(object sender, ActionBaseEventArgs e) {
            var selectedItemData = (string)ReportAction.SelectedItem.Data;
            if(selectedItemData == null)
                return;
            var reportController = Frame.GetController<ShowReportController>();
            if(selectedItemData.Contains("Revenue")) {
                var objectRecord = ((SingleChoiceActionExecuteEventArgs)e).SelectedObjects[0];
                var order = (Order)ObjectSpace.GetObject(objectRecord);
                if(order != null) {
                    reportController.ShowReportPreview(ReportAction, selectedItemData == RevenueAnalysis
                        ? CriteriaOperator.FromLambda<OrderItem>(item => item.Order.Store.Customer.ID == order.Store.Customer.ID)
                        : CriteriaOperator.Parse($"IsThisMonth([{nameof(OrderItem.Order)}.{nameof(Order.OrderDate)}])"));
                }
            }
            else {
                e.ShowViewParameters.TargetWindow = TargetWindow.NewModalWindow;
                var objectRecord = ((SingleChoiceActionExecuteEventArgs)e).SelectedObjects[0];
                var objectSpace = Application.CreateObjectSpace<Order>();
                var order = (Order)objectSpace.GetObject(objectRecord);
                if(order != null) {
                    var modelDetailView = (IModelDetailView)e.Action.Application.FindModelView(Order.InvoiceDetailView);
                    var detailView = Application.CreateDetailView(objectSpace, modelDetailView, false, order);
                    detailView.Disposing += (s, e) => objectSpace.Dispose();
                    e.ShowViewParameters.CreatedView = detailView;
                }
                else {
                    objectSpace.Dispose();
                }
            }
        }

        protected override void OnViewControllersActivated() {
            base.OnViewControllersActivated();
            var item = ReportAction.Items.First(item => (string)item.Data == MailMergeOrder);
            item.Enabled["MailMergeProtection"] = ObjectSpace.GetObjectsQuery<RichTextMailMergeData>()
                .Any(data => data.Name == (string)item.Data);
        }

        public const string ReportActionId = "OrderReport";
        public OrdersReportController() {
            ReportAction = new SingleChoiceAction(this, ReportActionId, PredefinedCategory.Reports) {
                ImageName = "BO_Report",
                SelectionDependencyType = SelectionDependencyType.RequireSingleObject,
                PaintStyle = ActionItemPaintStyle.Image,
                Items ={
                    new ChoiceActionItem("Revenue",null){ImageName ="CostAnalysis", Items ={
                        new ChoiceActionItem("Report", RevenueReport){ImageName = "CustomerProfileReport"},
                        new ChoiceActionItem("Analysis", RevenueAnalysis){ImageName = "SalesAnalysis"}
                    }},
                    new ChoiceActionItem("Report",MailMergeOrder){ImageName = "CustomerProfileReport"}
                },
                ItemType = SingleChoiceActionItemType.ItemIsOperation
            };
            ReportAction.Executed += ReportActionOnExecuted;
        }
        public SingleChoiceAction ReportAction { get; }
    }
}
