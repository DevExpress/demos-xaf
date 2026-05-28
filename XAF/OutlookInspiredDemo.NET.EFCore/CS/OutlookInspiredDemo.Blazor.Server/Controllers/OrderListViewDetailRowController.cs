using DevExpress.Blazor;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Blazor.Components.Models;
using DevExpress.ExpressApp.Blazor.Editors;
using DevExpress.ExpressApp.Blazor.Editors.Models;
using DevExpress.ExpressApp.EFCore;
using OutlookInspiredDemo.Module.BusinessObjects;

namespace OutlookInspiredDemo.Blazor.Server.Controllers {
    public class OrderListViewDetailRowController : ViewController<ListView> {
        private List<DxGridDataColumnModel> columnModels = new() {
            new DxGridDataColumnModel { FieldName = nameof(OrderItem.Product) },
            new DxGridDataColumnModel { FieldName = nameof(OrderItem.ProductUnits) },
            new DxGridDataColumnModel { FieldName = nameof(OrderItem.ProductPrice) },
            new DxGridDataColumnModel { FieldName = nameof(OrderItem.Discount) },
            new DxGridDataColumnModel { FieldName = nameof(OrderItem.Total) }
        };
        private List<DxGridSummaryItemModel> summaryItemModels = new() {
            new DxGridSummaryItemModel() { SummaryType = GridSummaryItemType.Count, FieldName = nameof(OrderItem.ProductUnits)},
            new DxGridSummaryItemModel() { SummaryType = GridSummaryItemType.Sum, FieldName = nameof(OrderItem.Discount)},
            new DxGridSummaryItemModel() { SummaryType = GridSummaryItemType.Sum, FieldName = nameof(OrderItem.Total)}
        };

        protected override void OnViewControlsCreated() {
            base.OnViewControlsCreated();
            if(View.Id == Order.ListViewDetail && View.Editor is DxGridListEditor editor) {
                editor.GridModel.AutoCollapseDetailRow = true;
                editor.GridModel.DetailRowTemplate = value => {
                    if(value.DataItem is EFCoreServerModeViewRecord viewRecord && viewRecord.ContainsMember("ID")) {
                        var keyValue = viewRecord["ID"];
                        var data = ObjectSpace.GetObjectByKey<Order>(keyValue).OrderItems;

                        DxGridModel gridModel = new DxGridModel();
                        gridModel.Data = data;
                        gridModel.AllowSelectRowByClick = true;
                        gridModel.Columns = (b) => {
                            foreach(var column in columnModels) {
                                b.AddContent(0, column.GetComponentContent());
                            }
                        };
                        gridModel.TotalSummary = (b) => {
                            foreach(var summary in summaryItemModels) {
                                b.AddContent(0, summary.GetComponentContent());
                            }
                        };
                        return gridModel.GetComponentContent();
                    }
                    return null;
                };
            }
        }
    }
}
