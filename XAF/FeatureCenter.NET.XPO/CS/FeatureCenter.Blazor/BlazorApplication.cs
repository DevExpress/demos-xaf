using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Blazor;
using DevExpress.ExpressApp.Blazor.SystemModule;
using DevExpress.ExpressApp.Blazor.Templates;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.SystemModule;
using DevExpress.ExpressApp.Templates;
using DevExpress.ExpressApp.Utils;
using DevExpress.ExpressApp.Xpo;
using FeatureCenter.Blazor.Templates;
using FeatureCenter.Module;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FeatureCenter.Blazor {
    public partial class FeatureCenterBlazorApplication : BlazorApplication {
        private DevExpress.ExpressApp.SystemModule.SystemModule module1;
        private DevExpress.ExpressApp.Blazor.SystemModule.SystemBlazorModule module2;
        private FeatureCenter.Module.FeatureCenterModule module3;
        private FeatureCenter.Module.Blazor.FeatureCenterBlazorModule module4;
        //private DevExpress.ExpressApp.Reports.Web.ReportsAspNetModule module5;
        private DevExpress.ExpressApp.FileAttachments.Blazor.FileAttachmentsBlazorModule module7;
        private DevExpress.ExpressApp.Validation.ValidationModule module8;
        private DevExpress.ExpressApp.Validation.Blazor.ValidationBlazorModule module9;
        //private DevExpress.ExpressApp.Validation.Web.ValidationAspNetModule validationAspNetModule;
        private DevExpress.ExpressApp.ViewVariantsModule.ViewVariantsModule viewVariantsModule1;
        private DevExpress.ExpressApp.ConditionalAppearance.ConditionalAppearanceModule conditionalAppearanceModule;
        private DevExpress.ExpressApp.StateMachine.StateMachineModule stateMachine1;
        private DevExpress.ExpressApp.ReportsV2.ReportsModuleV2 reportsModule;
        private DevExpress.ExpressApp.ReportsV2.Blazor.ReportsBlazorModuleV2 reportsBlazorModule1;
        private DevExpress.ExpressApp.Dashboards.DashboardsModule dashboardsModule;
        private DevExpress.ExpressApp.Dashboards.Blazor.DashboardsBlazorModule dashboardsBlazorModule;
        private DevExpress.ExpressApp.Office.OfficeModule officeModule;
        private DevExpress.ExpressApp.Office.Blazor.OfficeBlazorModule officeBlazorModule;
        private DevExpress.ExpressApp.Scheduler.Blazor.SchedulerBlazorModule schedulerBlazorModule;
        private DevExpress.ExpressApp.Notifications.Blazor.NotificationsBlazorModule notificationsBlazorModule;

        private FeatureCenterXpoDataStoreProvider provider;
        private static readonly object CreateDefaultObjectSpaceProviderLockObject = new object();
#pragma warning disable CS0649
        private bool useMemoryStore;
#pragma warning restore CS0649
        private bool isCompatibilityChecked;

        public FeatureCenterBlazorApplication() {
            Guard.ArgumentNotNull(ServiceProvider, nameof(ServiceProvider));
            InitializeComponent();
        }
        protected override IFrameTemplate CreateDefaultTemplate(TemplateContext context) {
            var options = ((IModelOptionsBlazor)Model.Options);
            if(context == TemplateContext.View && IsTabbedMdi() && !PopupTemplateCreation && options.FormStyle == FormStyle.Ribbon) {
                return new CustomDetailRibbonFormTemplate(options.ShowTabImage);
            }
            return base.CreateDefaultTemplate(context);

        }
        protected override void CreateDefaultObjectSpaceProvider(CreateCustomObjectSpaceProviderEventArgs args) {
            if(provider == null) {
                lock(CreateDefaultObjectSpaceProviderLockObject) {
                    if(provider == null) {
                        try {
                            provider = new FeatureCenter.Module.FeatureCenterXpoDataStoreProvider();
                            string appConnectionString = GetConnectionString();
                            provider.Initialize(
                                string.Format(@"XpoProvider=InMemoryDataStore; Read Only=True; Data Source={0}\App_Data\nwind.xml", AppDomain.CurrentDomain.SetupInformation.ApplicationBase),
                                appConnectionString);
                        }
                        catch {
                            provider = null;
                            throw;
                        }
                    }
                }
            }
            args.ObjectSpaceProviders.Add(new XPObjectSpaceProvider(provider));
            args.ObjectSpaceProviders.Add(new NonPersistentObjectSpaceProvider(TypesInfo, null));
        }
        private String GetConnectionString() {
            String result = null;
            var configuration = ServiceProvider.GetRequiredService<IConfiguration>();
            String siteMode = configuration["SiteMode"];
            if(siteMode != null && siteMode.ToLower() == "true") {
                ConnectionString = InMemoryDataStoreProvider.ConnectionString;
            }
            else {
                result = configuration.GetConnectionString("ConnectionString");
                if(string.IsNullOrEmpty(result)) {
                    result = configuration.GetConnectionString("LocalDBConnectionString");
                }
            }
            return result;
        }
        private void FeatureCenterAspNetApplication_DatabaseVersionMismatch(object sender, DevExpress.ExpressApp.DatabaseVersionMismatchEventArgs e) {
            e.Updater.Update();
            e.Handled = true;
        }
        protected override bool IsCompatibilityChecked {
            get {
                if(useMemoryStore) {
                    return isCompatibilityChecked;
                }
                else {
                    return base.IsCompatibilityChecked;
                }
            }
            set {
                if(useMemoryStore) {
                    isCompatibilityChecked = value;
                }
                else {
                    base.IsCompatibilityChecked = value;
                }
            }
        }
        protected override void OnSetupComplete() {
            base.OnSetupComplete();
            ((IModelListView)Model.Views["DataAccessModeDemoObject_ListView"]).DataAccessMode = CollectionSourceDataAccessMode.Server;
        }
        private void InitializeComponent() {
            this.module1 = new DevExpress.ExpressApp.SystemModule.SystemModule();
            this.module2 = new DevExpress.ExpressApp.Blazor.SystemModule.SystemBlazorModule();
            this.module3 = new FeatureCenter.Module.FeatureCenterModule();
            this.module4 = new FeatureCenter.Module.Blazor.FeatureCenterBlazorModule();
            //this.module5 = new DevExpress.ExpressApp.Reports.Web.ReportsAspNetModule();
            this.module7 = new DevExpress.ExpressApp.FileAttachments.Blazor.FileAttachmentsBlazorModule();
            this.module8 = new DevExpress.ExpressApp.Validation.ValidationModule();
            this.module9 = new DevExpress.ExpressApp.Validation.Blazor.ValidationBlazorModule();
            //this.validationAspNetModule = new DevExpress.ExpressApp.Validation.Web.ValidationAspNetModule();
            this.viewVariantsModule1 = new DevExpress.ExpressApp.ViewVariantsModule.ViewVariantsModule();
            this.conditionalAppearanceModule = new DevExpress.ExpressApp.ConditionalAppearance.ConditionalAppearanceModule();
            this.stateMachine1 = new DevExpress.ExpressApp.StateMachine.StateMachineModule();
            this.reportsModule = new DevExpress.ExpressApp.ReportsV2.ReportsModuleV2();
            this.reportsBlazorModule1 = new DevExpress.ExpressApp.ReportsV2.Blazor.ReportsBlazorModuleV2();
            this.dashboardsModule = new DevExpress.ExpressApp.Dashboards.DashboardsModule();
            this.dashboardsBlazorModule = new DevExpress.ExpressApp.Dashboards.Blazor.DashboardsBlazorModule();
            this.officeModule = new DevExpress.ExpressApp.Office.OfficeModule();
            this.officeBlazorModule = new DevExpress.ExpressApp.Office.Blazor.OfficeBlazorModule();
            this.schedulerBlazorModule = new DevExpress.ExpressApp.Scheduler.Blazor.SchedulerBlazorModule();
            this.notificationsBlazorModule = new DevExpress.ExpressApp.Notifications.Blazor.NotificationsBlazorModule();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            //
            // ReportsModule
            //
            this.reportsModule.ReportDataType = typeof(DevExpress.Persistent.BaseImpl.ReportDataV2);
            this.reportsModule.ReportStoreMode = DevExpress.ExpressApp.ReportsV2.ReportStoreModes.XML;
            // 
            // OfficeModule
            // 
            this.officeModule.RichTextMailMergeDataType = typeof(DevExpress.Persistent.BaseImpl.RichTextMailMergeData);
            // 
            // DashboardsModule
            // 
            this.dashboardsModule.DashboardDataType = typeof(DevExpress.Persistent.BaseImpl.DashboardData);
            //
            // FeatureCenterAspNetApplication
            // 
            this.CheckCompatibilityType = DevExpress.ExpressApp.CheckCompatibilityType.DatabaseSchema;
            this.DatabaseUpdateMode = DatabaseUpdateMode.UpdateDatabaseAlways;
            this.ApplicationName = "FeatureCenter";
            this.Modules.Add(this.module1);
            this.Modules.Add(this.module2);
            this.Modules.Add(this.viewVariantsModule1);
            this.Modules.Add(this.module3);
            this.Modules.Add(this.module4);
            //this.Modules.Add(this.module5);
            this.Modules.Add(this.module7);
            this.Modules.Add(this.module8);
            this.Modules.Add(this.module9);
            //this.Modules.Add(this.validationAspNetModule);
            this.Modules.Add(this.conditionalAppearanceModule);
            this.Modules.Add(this.stateMachine1);
            this.Modules.Add(this.reportsModule);
            this.Modules.Add(this.reportsBlazorModule1);
            this.Modules.Add(this.dashboardsModule);
            this.Modules.Add(this.dashboardsBlazorModule);
            this.Modules.Add(this.officeModule);
            this.Modules.Add(this.officeBlazorModule);
            this.Modules.Add(this.schedulerBlazorModule);
            this.Modules.Add(this.notificationsBlazorModule);

            this.DatabaseVersionMismatch += new System.EventHandler<DevExpress.ExpressApp.DatabaseVersionMismatchEventArgs>(this.FeatureCenterAspNetApplication_DatabaseVersionMismatch);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
        }
    }
}
