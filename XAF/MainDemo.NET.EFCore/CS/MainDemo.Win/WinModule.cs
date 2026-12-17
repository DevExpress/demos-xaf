using System.ComponentModel;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Win.Templates;

namespace MainDemo.Win;

[ToolboxItemFilter("Xaf.Platform.Win")]
public sealed class MainDemoWinModule : ModuleBase {
    public MainDemoWinModule() {
        Description = "MainDemo Win module";
        ResourcesExportedToModel.Add(typeof(LightStyleMainRibbonFormTemplateLocalizer));
        ResourcesExportedToModel.Add(typeof(DetailRibbonFormV2TemplateLocalizer));
        ResourcesExportedToModel.Add(typeof(LookupControlTemplateLocalizer));
        ResourcesExportedToModel.Add(typeof(PopupFormTemplateLocalizer));
    }

    public override void Setup(XafApplication application) {
        base.Setup(application);
    }
}
