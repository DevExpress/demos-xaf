using System.ComponentModel;
using Demos.Data;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Updating;
using DevExpress.ExpressApp.Win;
using DevExpress.ExpressApp.Win.Templates;

namespace MainDemo.Win;

[ToolboxItemFilter("Xaf.Platform.Win")]
public sealed class MainDemoWinModule : ModuleBase {
	public MainDemoWinModule() {
        Description = "MainDemo Win module";
        ResourcesExportedToModel.Add(typeof(DevExpress.ExpressApp.Win.Templates.LookupControlTemplateLocalizer));
        ResourcesExportedToModel.Add(typeof(DevExpress.ExpressApp.Win.Templates.PopupFormTemplateLocalizer));
        ResourcesExportedToModel.Add(typeof(LightStyleMainRibbonFormTemplateLocalizer));
        ResourcesExportedToModel.Add(typeof(DetailRibbonFormV2TemplateLocalizer));
        DevExpress.ExpressApp.Editors.FormattingProvider.UseMaskSettings = true;
        DevExpress.ExpressApp.Scheduler.Win.SchedulerListEditor.DailyPrintStyleCalendarHeaderVisible = false;
        DevExpress.Persistent.Base.ReportsV2.DataSourceBase.EnableAsyncLoading = false;
    }
}
