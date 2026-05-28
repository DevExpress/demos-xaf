using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Templates;
using DevExpress.Persistent.Base;
using OutlookInspiredDemo.Module.Features;

namespace OutlookInspiredDemo.Blazor.Server.Controllers {
    public class OpportunitiesDashboardViewController : ViewController<DashboardView> {
        public const string FilterViewActionId = "FilterOpportunitiesDashboardView";
        public const string OpportunitiesListViewId = "Opportunities";
        public const string QuoteAnalysisListViewId = "QuoteAnalysis_ListView";
        public SingleChoiceAction FilterAction { get; }
        public OpportunitiesDashboardViewController() {
            FilterAction = new SingleChoiceAction(this, FilterViewActionId, PredefinedCategory.View) {
                ImageName = "Action_Filter",
                PaintStyle = ActionItemPaintStyle.Image
            };
        }
        protected override void OnActivated() {
            base.OnActivated();
            if(View.Id == OpportunitiesListViewId) {
                View.CustomizeViewItemControl<DashboardViewItem>(this, (viewItem) => {
                    var viewFilterController = viewItem.Frame.GetController<ViewFilterController>();
                    viewFilterController.ReplaceFilterAction(FilterAction);
                }, QuoteAnalysisListViewId);
            }
        }
    }
}
