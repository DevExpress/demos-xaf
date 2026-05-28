using DevExpress.Blazor;
using DevExpress.Blazor.PivotTable;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Blazor.Components.Models;
using DevExpress.ExpressApp.Blazor.Editors;
using OutlookInspiredDemo.Module.BusinessObjects;

namespace OutlookInspiredDemo.Blazor.Server.Controllers;

public class QuoteAnalysisPivotGridController : ObjectViewController<ListView, QuoteAnalysis> {
    public QuoteAnalysisPivotGridController() {
        TargetViewId = "QuoteAnalysis_ListView";
    }
    protected override void OnViewControlsCreated() {
        base.OnViewControlsCreated();
        if(View.Editor is not DxPivotGridListEditor editor) {
            return;
        }

        var totalField = editor.ColumnModels.First(x => x.Field == nameof(QuoteAnalysis.Total));
        totalField.AllowedAreas = PivotTableAllowedAreas.Data | PivotTableAllowedAreas.Filter;

        var percentageField = editor.ColumnModels.First(x => x.Field == nameof(QuoteAnalysis.Opportunity));
        percentageField.AllowedAreas = PivotTableAllowedAreas.Data | PivotTableAllowedAreas.Filter;
        percentageField.CellTemplate = context => {
            var progressBar = new DxProgressBarModel {
                Value = Convert.ToDouble(context.Value),
                MaxValue = 1,
                LabelPosition = ProgressBarLabelPosition.Right,
                Size = "100%",
            };
            return progressBar.GetComponentContent();
        };
    }
}
