using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Win.SystemModule;

namespace OutlookInspiredDemo.Win.Controllers {
    public class DisableSkinsController : WindowController {
        protected override void OnFrameAssigned() {
            base.OnFrameAssigned();
            Frame.GetController<ConfigureSkinController>().Active[nameof(DisableSkinsController)] = false;
        }
    }
}
