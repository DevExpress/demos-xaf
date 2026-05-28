using DevExpress.ExpressApp.SystemModule;
using FeatureCenter.Module.ConcurrentModifications;

namespace FeatureCenter.Module.Blazor.ConcurrentModifications;

public class BlazorConcurrentModificationsController : ConcurrentModificationsController {
    private string previousSaveImage;

    protected override void OnActivated() {
        base.OnActivated();

        previousSaveImage = Frame.GetController<ModificationsController>().SaveAction.ImageName;
        Frame.GetController<ModificationsController>().SaveAction.ImageName = "Action_Save_Alt";
    }

    protected override void OnDeactivated() {
        Frame.GetController<ModificationsController>().SaveAction.ImageName = previousSaveImage;

        base.OnDeactivated();
    }
}
