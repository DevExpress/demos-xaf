using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Templates;
using DevExpress.Persistent.Base;
using OutlookInspiredDemo.Module.BusinessObjects;
using OutlookInspiredDemo.Module.Features.Reports;
using static OutlookInspiredDemo.Module.OutlookInspiredModule;

namespace OutlookInspiredDemo.Module.Features.Customers {
    public class CustomerReportController : ObjectViewController<ListView, Customer>, IReportController {
        private void ReportActionOnExecuted(object sender, ActionBaseEventArgs e) {
            var selectedItemData = (string)ReportAction.SelectedItem.Data;
            var reportController = Frame.GetController<ShowReportController>();
            if(selectedItemData == SalesSummaryReport) {
                reportController.ShowReportPreview(ReportAction, CriteriaOperator.FromLambda<OrderItem>(item => item.Order.Customer.ID == ViewCurrentObject.ID), "Customer");
            }
            else if(selectedItemData == LocationsReport) {
                reportController.ShowReportPreview(ReportAction, CriteriaOperator.FromLambda<Customer>(customer => customer.ID == ViewCurrentObject.ID));
            }
            else if(selectedItemData == Contacts) {
                reportController.ShowReportPreview(ReportAction, CriteriaOperator.FromLambda<CustomerEmployee>(customerEmployee => customerEmployee.Customer.ID == ViewCurrentObject.ID));
            }
        }

        public const string ReportActionId = "CustomerReport";
        public SingleChoiceAction ReportAction { get; }
        public CustomerReportController() {
            ReportAction = new SingleChoiceAction(this, ReportActionId, PredefinedCategory.Reports) {
                ImageName = "BO_Report",
                SelectionDependencyType = SelectionDependencyType.RequireSingleObject,
                PaintStyle = ActionItemPaintStyle.Image,
                Items ={
                    new ChoiceActionItem("Sales",SalesSummaryReport){ImageName ="CustomerQuickSales"},
                    new ChoiceActionItem("Employees",Contacts){ImageName = "EmployeeProfile"},
                    new ChoiceActionItem("Locations",LocationsReport){ImageName = "CustomerQuickLocations"}
                },
                ItemType = SingleChoiceActionItemType.ItemIsOperation
            };
            ReportAction.Executed += ReportActionOnExecuted;
        }
    }
}
