using DevExpress.Blazor;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.ApplicationBuilder;
using DevExpress.ExpressApp.Win;
using DevExpress.ExpressApp.Security.ClientServer;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using DevExpress.ExpressApp.Design;
using DevExpress.ExpressApp.MultiTenancy;
using DevExpress.ExpressApp.Scheduler.Win;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.Win.ApplicationBuilder;
using DevExpress.ExpressApp.Win.Utils;
using DevExpress.Persistent.BaseImpl.EF;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OutlookInspiredDemo.Module.BusinessObjects;
using OutlookInspiredDemo.Module.Features.Maps;

namespace OutlookInspiredDemo.Win;
public class ApplicationBuilder : IDesignTimeApplicationFactory {
    public static WinApplication BuildApplication(){
        var builder = WinApplication.CreateBuilder();
        builder.UseApplication<OutlookInspiredWindowsFormsApplication>();
        builder.Modules
            .AddCharts()
            .AddConditionalAppearance()
            .AddDashboards(options => {
                options.DashboardDataType = typeof(DashboardData);
                options.DesignerFormStyle = DevExpress.XtraBars.Ribbon.RibbonFormStyle.Ribbon;
            })
            .AddFileAttachments()
            .AddNotifications()
            .AddOffice(options => options.RichTextMailMergeDataType = typeof(RichTextMailMergeData))
            .AddPivotGrid()
            .AddReports(options => {
                options.EnableInplaceReports = true;
                options.ReportDataType = typeof(ReportDataV2);
                options.ReportStoreMode = DevExpress.ExpressApp.ReportsV2.ReportStoreModes.XML;
                options.ShowAdditionalNavigation = false;
            })
            .AddScheduler()
            .AddTreeListEditors()
            .AddValidation(options => options.AllowValidationDetailsAccess = false)
            .AddViewVariants()
            .Add<OutlookInspiredWinModule>();
        builder.ObjectSpaceProviders
            .AddEFCore(options => options.PreFetchReferenceProperties())
            .WithDbContext<OutlookInspiredEFCoreDbContext>((application, options) => {
                options.UseMiddleTier(application.Security);
                options.UseChangeTrackingProxies();
                options.UseObjectSpaceLinkProxies();
            }, ServiceLifetime.Transient)
            .AddNonPersistent();
        builder.Security
            .UseMiddleTierMode(options => {
                options.WaitForMiddleTierServerReady();
                options.BaseAddress = new Uri("http://localhost:5000/");
            })
            .AddPasswordAuthentication();
        builder.Get().PostConfigure<SecurityOptions>(options => {
            options.RoleType = typeof(PermissionPolicyRole);
            options.UserType = typeof(ApplicationUser);
        });

        builder.AddMultiTenancy()
            .WithHostDbContext((serviceProvider, options) => {
                options.UseMiddleTier(serviceProvider.GetRequiredService<ISecurityStrategyBase>());
                options.UseChangeTrackingProxies();
            }, true)
            .WithMultiTenancyModelDifferenceStore(mds => {
#if !RELEASE
                mds.UseTenantSpecificModel = false;
#endif
            })
            .WithSharedBusinessObjects(typeof(TaxRate))
            .WithTenantResolver<TenantByEmailResolver>();
        var services = builder.Services;
        services.AddSingleton<IMapApiKeyProvider, MapApiKeyProvider>();
        services.AddDevExpressBlazor(options => {
            options.SizeMode = SizeMode.Large;
        });
        services.AddWindowsFormsBlazorWebView();

        builder.AddBuildStep(application => {
            application.DatabaseUpdateMode = DatabaseUpdateMode.Never;
            ((WinApplication)application).SplashScreen = new DXSplashScreen(
                typeof(XafDemoSplashScreen), new DefaultOverlayFormOptions());
            application.ApplicationName = "OutlookInspiredDemo";
            SchedulerListEditor.DailyPrintStyleCalendarHeaderVisible = false;
            application.LastLogonParametersReading += (_, e) => {
                if (!string.IsNullOrWhiteSpace(e.SettingsStorage.LoadOption("", "UserName"))) return;
                e.SettingsStorage.SaveOption("", "UserName", "Admin@company1.com");
            };
        });
        return builder.Build();
    }
    
    XafApplication IDesignTimeApplicationFactory.Create() {
        MiddleTierClientSecurityBase.DesignModeUserType = typeof(ApplicationUser);
        MiddleTierClientSecurityBase.DesignModeRoleType = typeof(PermissionPolicyRole);
        return BuildApplication();
    }
}
