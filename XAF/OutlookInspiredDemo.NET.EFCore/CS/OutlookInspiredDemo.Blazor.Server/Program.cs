using System.Reflection;
using Aqua.EnumerableExtensions;
using DevExpress.CodeParser;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.ApplicationBuilder;
using DevExpress.ExpressApp.Blazor;
using DevExpress.ExpressApp.Blazor.ApplicationBuilder;
using DevExpress.ExpressApp.Blazor.Services;
using DevExpress.ExpressApp.MultiTenancy;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.Utils;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.EntityFrameworkCore;
using OutlookInspiredDemo.Blazor.Server;
using OutlookInspiredDemo.Blazor.Server.Components;
using OutlookInspiredDemo.Blazor.Server.Services;
using OutlookInspiredDemo.Blazor.Server.Services.Internal;
using OutlookInspiredDemo.Module;
using OutlookInspiredDemo.Module.BusinessObjects;
using OutlookInspiredDemo.Module.Features.Maps;
using IDBUpdater = DevExpress.ExpressApp.Utils.IDBUpdater;

if(ContainsArgument(args, "help") || ContainsArgument(args, "h")) {
    Console.WriteLine("Updates the database when its version does not match the application's version.");
    Console.WriteLine();
    Console.WriteLine($"    {Assembly.GetExecutingAssembly().GetName().Name}.exe --updateDatabase [--forceUpdate --silent]");
    Console.WriteLine();
    Console.WriteLine("--forceUpdate - Marks that the database must be updated whether its version matches the application's version or not.");
    Console.WriteLine("--silent - Marks that database update proceeds automatically and does not require any interaction with the user.");
    Console.WriteLine();
    Console.WriteLine($"Exit codes: 0 - {DBUpdaterStatus.UpdateCompleted}");
    Console.WriteLine($"            1 - {DBUpdaterStatus.UpdateError}");
    Console.WriteLine($"            2 - {DBUpdaterStatus.UpdateNotNeeded}");
    return 0;
}
FrameworkSettings.DefaultSettingsCompatibilityMode = FrameworkSettingsCompatibilityMode.Latest;
BlazorMdiShowViewStrategy.MaxTabLimit = 13;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(typeof(Microsoft.AspNetCore.SignalR.HubConnectionHandler<>), typeof(ProxyHubConnectionHandler<>));
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CircuitHandler, CircuitHandlerProxy>();
builder.Services.AddXaf(builder.Configuration, xafBuilder => {
    xafBuilder.UseApplication<OutlookInspiredBlazorApplication>();
    xafBuilder.AddXafWebApi(_ => { });
    xafBuilder.Services.AddDevExpressServerSideBlazorPdfViewer();
    xafBuilder.Modules
        .AddConditionalAppearance()
        .AddFileAttachments()
        .AddOffice(options => options.RichTextMailMergeDataType = typeof(RichTextMailMergeData))
        .AddReports(options => {
            options.EnableInplaceReports = false;
            options.ReportDataType = typeof(ReportDataV2);
            options.ReportStoreMode = DevExpress.ExpressApp.ReportsV2.ReportStoreModes.XML;
        })
        .AddScheduler()
        .AddValidation()
        .AddViewVariants()
        .Add<OutlookInspiredModule>()
        .Add<OutlookInspiredBlazorModule>();
    xafBuilder.ObjectSpaceProviders
        .AddSecuredEFCore(options => {
            options.PreFetchReferenceProperties();
        })
        .WithDbContext<OutlookInspiredEFCoreDbContext>((serviceProvider, options) => {
            var connectionString = serviceProvider.GetRequiredService<IConnectionStringProvider>().GetConnectionString();
            options.UseConnectionString(connectionString);
            options.UseSqlServer(o => o.UseCompatibilityLevel(120));
        })
        .AddNonPersistent();
    xafBuilder.Security
        .UseIntegratedMode(options => {
            options.RoleType = typeof(PermissionPolicyRole);
            options.UserType = typeof(ApplicationUser);
            options.UserLoginInfoType = typeof(ApplicationUserLoginInfo);
            options.Events.OnSecurityStrategyCreated += securityStrategy => ((SecurityStrategy)securityStrategy).PermissionsReloadMode = PermissionsReloadMode.CacheOnFirstAccess;
        })
        .AddPasswordAuthentication(options => {
            options.IsSupportChangePassword = true;
        });
    xafBuilder.AddMultiTenancy()
        .WithHostDbContext((serviceProvider, options) => {
#if EASYTEST
            string connectionString = builder.Configuration.GetConnectionString("EasyTestConnectionString");
#else
            string connectionString = builder.Configuration.GetConnectionString("ConnectionString");
#endif
            options.UseConnectionString(connectionString);
        })
        .WithMultiTenancyModelDifferenceStore(e => {
#if !RELEASE
            e.UseTenantSpecificModel = false;
#endif
        })
        .WithSharedBusinessObjects(typeof(TaxRate))
        .WithTenantResolver<TenantByEmailResolver>();
    xafBuilder.AddBuildStep(application => {
        application.ApplicationName = "OutlookInspiredDemo";
        application.CheckCompatibilityType = DevExpress.ExpressApp.CheckCompatibilityType.DatabaseSchema;
        application.DatabaseVersionMismatch += (_, e) => {
            e.Updater.Update();
            e.Handled = true;
        };
        application.LastLogonParametersRead += (_, e) => {
            if(e.LogonObject is not AuthenticationStandardLogonParameters logonParameters || !logonParameters.UserName.IsNullOrEmpty())
                return;
            logonParameters.UserName = "Admin@company1.com";
        };
    });
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options => options.LoginPath = "/LoginPage");
builder.Services.AddSingleton<IMapApiKeyProvider, MapApiKeyProvider>();

var app = builder.Build();
if(ContainsArgument(args, "updateDatabase")) {
    using var serviceScope = app.Services.CreateScope();
    return serviceScope.ServiceProvider.GetRequiredService<IDBUpdater>()
        .Update(ContainsArgument(args, "forceUpdate"), ContainsArgument(args, "silent"));
}

if(!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseWhen(context => !context.Request.Path.StartsWithSegments("/api"), appBuilder => appBuilder.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true));

app.UseRequestLocalization();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseXaf();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(BlazorApplication).Assembly);
app.MapControllers();
app.MapXafEndpoints();

app.Run();
return 0;

static bool ContainsArgument(string[] args, string argument)
    => args.Any(arg => arg.TrimStart('/').TrimStart('-').ToLower() == argument.ToLower());
