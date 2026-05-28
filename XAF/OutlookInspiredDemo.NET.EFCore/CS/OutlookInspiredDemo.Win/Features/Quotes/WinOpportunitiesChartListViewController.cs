using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Chart.Win;
using DevExpress.XtraCharts;
using OutlookInspiredDemo.Module.BusinessObjects;

namespace OutlookInspiredDemo.Win.Features.Quotes {
    public class WinOpportunitiesChartListViewController : ObjectViewController<ListView, Opportunity> {
        private void OnCustomDrawSeriesPoint(object sender, CustomDrawSeriesPointEventArgs e) {
            if(e.SeriesPoint.Tag is Opportunity opportunity) {
                e.SeriesDrawOptions.Color = ColorTranslator.FromHtml(opportunity.Stage.Color());
            }
        }

        protected override void OnActivated() {
            base.OnActivated();
            Active[$"not {nameof(ChartListEditor)}"] = View.Editor is ChartListEditor;
        }
        protected override void OnViewControlsCreated() {
            base.OnViewControlsCreated();
            ((ChartControl)View.Editor.Control).CustomDrawSeriesPoint += OnCustomDrawSeriesPoint;
        }
        protected override void OnViewControlsDestroying() {
            base.OnViewControlsDestroying();
            ((ChartControl)View.Editor.Control).CustomDrawSeriesPoint -= OnCustomDrawSeriesPoint;
        }
    }
}
