using DevExpress.Blazor;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Scheduler.Blazor.Editors;
using OutlookInspiredDemo.Module.BusinessObjects;

namespace OutlookInspiredDemo.Blazor.Server.Controllers {
    public class SchedulerGroupTypeController : ObjectViewController<ListView, Evaluation> {
        protected override void OnViewControlsCreated() {
            base.OnViewControlsCreated();
            if(View.Editor is SchedulerListEditor editor) {
                editor.SchedulerModel.GroupType = SchedulerGroupType.None;
            }
        }
    }
}
