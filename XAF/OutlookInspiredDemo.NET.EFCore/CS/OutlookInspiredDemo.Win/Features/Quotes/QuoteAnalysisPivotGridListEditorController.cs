using DevExpress.ExpressApp;
using DevExpress.ExpressApp.PivotGrid.Win;
using DevExpress.XtraPivotGrid;
using OutlookInspiredDemo.Module.BusinessObjects;

namespace OutlookInspiredDemo.Win.Features.Quotes{
    public class WinQuoteAnalysisPivotGridListEditorController : ObjectViewController<ListView, QuoteAnalysis> {
        protected override void OnActivated() {
            base.OnActivated();
            View.CollectionSource.CriteriaApplied += CollectionSourceOnCriteriaApplied;
        }

        protected override void OnViewControlsCreated() {
            base.OnViewControlsCreated();
            PivotGridControl.DataSourceChanged += DataSourceChanged;
        }

        protected override void OnDeactivated() {
            base.OnDeactivated();
            View.CollectionSource.CriteriaApplied -= CollectionSourceOnCriteriaApplied;
            PivotGridControl.DataSourceChanged -= DataSourceChanged;
        }

        private void CollectionSourceOnCriteriaApplied(object sender, EventArgs e) {
            ObjectSpace.Refresh();
            ((PivotGridListEditor)View.Editor).ChartControl.RefreshData();
        }

        private void DataSourceChanged(object sender, EventArgs e) {
            foreach(PivotGridField field in PivotGridControl.Fields) {
                field.BestFit();
            }
        }

        PivotGridControl PivotGridControl => ((PivotGridListEditor)View?.Editor)?.PivotGridControl;
    }
}
