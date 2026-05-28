using Demos.Data;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.ReportsV2;
using DevExpress.ExpressApp.SystemModule;
using DevExpress.ExpressApp.Updating;
using DevExpress.ExpressApp.Validation;
using DevExpress.ExpressApp.Xpo;
using DevExpress.Persistent.Base.General;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.Validation;
using MainDemo.Module.BusinessObjects;
using MainDemo.Module.CodeRules;
using MainDemo.Module.Reports;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MainDemo.Module;

public sealed class MainDemoModule : ModuleBase {
    public MainDemoModule() {
        this.Description = "MainDemo module";
        this.AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.BaseObject));
        this.AdditionalExportedTypes.Add(typeof(Module.BusinessObjects.Task));
        this.AdditionalExportedTypes.Add(typeof(Module.BusinessObjects.PhoneNumber));
        this.AdditionalExportedTypes.Add(typeof(Module.BusinessObjects.PhoneType));
        this.AdditionalExportedTypes.Add(typeof(Module.BusinessObjects.Party));
        this.AdditionalExportedTypes.Add(typeof(Module.BusinessObjects.Person));
        this.AdditionalExportedTypes.Add(typeof(Module.BusinessObjects.Note));
        this.AdditionalExportedTypes.Add(typeof(DevExpress.Xpo.XPCustomObject));
        this.AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.Event));
        this.AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.Resource));
        this.AdditionalExportedTypes.Add(typeof(DevExpress.Xpo.XPBaseObject));
        this.AdditionalExportedTypes.Add(typeof(Module.BusinessObjects.Country));
        this.AdditionalExportedTypes.Add(typeof(DevExpress.Xpo.PersistentBase));
        this.AdditionalExportedTypes.Add(typeof(Module.BusinessObjects.Address));
        this.AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.FileAttachmentBase));
        this.AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.AuditDataItemPersistent));
        this.AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.AuditedObjectWeakReference));
        this.AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.FileData));
        this.AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.PermissionPolicy.PermissionPolicyRole));
        this.AdditionalExportedTypes.Add(typeof(Module.BusinessObjects.ApplicationUser));
        this.AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.ModelDifference));
        this.AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.ModelDifferenceAspect));
        this.AdditionalExportedTypes.Add(typeof(DevExpress.Persistent.BaseImpl.PermissionPolicy.UserToken));
        this.RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.ViewVariantsModule.ViewVariantsModule));
        this.RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.Validation.ValidationModule));
        this.RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.SystemModule.SystemModule));
        this.RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.Security.SecurityModule));
        this.RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.ConditionalAppearance.ConditionalAppearanceModule));
        this.RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.Dashboards.DashboardsModule));
        this.RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.ReportsV2.ReportsModuleV2));
        this.RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.CloneObject.CloneObjectModule));
        this.RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.Office.OfficeModule));
        this.RequiredModuleTypes.Add(typeof(DevExpress.ExpressApp.TreeListEditors.TreeListEditorsModuleBase));
    }
    public override void Setup(XafApplication application) {
        base.Setup(application);
    }
    public override void Setup(ApplicationModulesManager moduleManager) {
        base.Setup(moduleManager);
        ValidationRulesRegistrator.RegisterRule(moduleManager, typeof(RuleMemberPermissionsCriteria), typeof(IRuleBaseProperties));
        ValidationRulesRegistrator.RegisterRule(moduleManager, typeof(RuleObjectPermissionsCriteria), typeof(IRuleBaseProperties));
    }
    public override void CustomizeTypesInfo(ITypesInfo typesInfo) {
        base.CustomizeTypesInfo(typesInfo);
        CalculatedPersistentAliasHelper.CustomizeTypesInfo(typesInfo);
    }
    public override IEnumerable<ModuleUpdater> GetModuleUpdaters(IObjectSpace objectSpace, Version versionFromDB) {
        ModuleUpdater updater = new DatabaseUpdate.Updater(objectSpace, versionFromDB);
        PredefinedReportsUpdater predefinedReportsUpdater = new PredefinedReportsUpdater(Application, objectSpace, versionFromDB);
        predefinedReportsUpdater.AddPredefinedReport<EmployeeListReport>("Employee List Report", typeof(Employee), true);
        return new ModuleUpdater[] { updater, predefinedReportsUpdater };
    }
    static MainDemoModule() {
        /*Note that you can specify the required format in a configuration file:
        <appSettings>
           <add key="FullAddressFormat" value="{Country.Name} {City} {Street}">
           <add key="FullAddressPersistentAlias" value="Country.Name+City+Street">
           ...
        </appSettings>

        ... and set the specified format here in code:
        Address.SetFullAddressFormat(ConfigurationManager.AppSettings["FullAddressFormat"], ConfigurationManager.AppSettings["FullAddressPersistentAlias"]);
        */
        Address.SetFullAddressFormat("{Street}, {City}, {StateProvince} {ZipPostal}, {Country.Name}", "concat(Street, ' ', City, ' ', StateProvince, ' ', ZipPostal, ' ', Country.Name)");
        ResetViewSettingsController.DefaultAllowRecreateView = false;
    }
    public override IList<PopupWindowShowAction> GetStartupActions() {
        if(!IsSiteMode && !DemoDbEngineDetectorHelper.IsSqlServerAccessible()) {
            IList<PopupWindowShowAction> startupActions = base.GetStartupActions();
            PopupWindowShowAction showUseSQLAlternativeInfoAction = new PopupWindowShowAction();
            IObjectSpace objectSpace = Application.CreateObjectSpace(typeof(UseSQLAlternativeInfo));
            UseSQLAlternativeInfo useSqlAlternativeInfo = objectSpace.GetObject<UseSQLAlternativeInfo>(UseSQLAlternativeInfoSingleton.Instance.Info);
            showUseSQLAlternativeInfoAction.CustomizePopupWindowParams += delegate (Object sender, CustomizePopupWindowParamsEventArgs e) {
                e.View = Application.CreateDetailView(objectSpace, useSqlAlternativeInfo, true);
                e.DialogController.CancelAction.Active["Required"] = false;
                e.IsSizeable = false;
            };
            startupActions.Add(showUseSQLAlternativeInfoAction);
            return startupActions;
        }
        else {
            return base.GetStartupActions();
        }
    }
    public static bool GetIsSiteMode(IServiceProvider serviceProvider) {
        string siteMode;
        var config = serviceProvider.GetService<IConfiguration>();
        if(config != null) {
            siteMode = config["SiteMode"];
        }
        else {
            siteMode = System.Configuration.ConfigurationManager.AppSettings["SiteMode"];
        }
        return (siteMode != null) && (siteMode.ToLower() == "true");
    }
    private static bool? isSiteMode;
    public bool IsSiteMode {
        get {
            if(isSiteMode == null) {
                isSiteMode = GetIsSiteMode(Application.ServiceProvider);
            }
            return isSiteMode.Value;
        }
    }
}
