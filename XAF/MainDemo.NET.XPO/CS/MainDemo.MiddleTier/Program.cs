using System.Reflection;
using System.Text;
using Demos.Data;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.ApplicationBuilder;
using DevExpress.ExpressApp.AspNetCore;
using DevExpress.ExpressApp.AspNetCore.WebApi;
using DevExpress.ExpressApp.ConditionalAppearance;
using DevExpress.ExpressApp.Dashboards;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Notifications;
using DevExpress.ExpressApp.Office;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.Utils;
using DevExpress.ExpressApp.ViewVariantsModule;
using DevExpress.ExpressApp.Xpo;
using DevExpress.Persistent.BaseImpl.PermissionPolicy;
using MainDemo.Module;
using MainDemo.Module.BusinessObjects;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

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

foreach(string argument in args) {
    if(argument.StartsWith("-connectionString:")) {
        ConnectionString = argument.Replace("-connectionString:", "");
        args = args.Select(a => a.Replace("-connectionString:", "")).ToArray();
    }
}

FrameworkSettings.DefaultSettingsCompatibilityMode = FrameworkSettingsCompatibilityMode.Latest;
SecurityStrategy.AutoAssociationReferencePropertyMode = ReferenceWithoutAssociationPermissionsMode.AllMembers;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddXafMiddleTier(builder.Configuration, xafBuilder => {
    xafBuilder.ConfigureDataServer(options => {
        string connectionString = ConnectionString;
        if(string.IsNullOrEmpty(connectionString) && builder.Configuration.GetConnectionString("ConnectionString") != null) {
            connectionString = builder.Configuration.GetConnectionString("ConnectionString");
        }
        bool isSqlServerAccessible = DemoDbEngineDetectorHelper.IsSqlServerAccessible();
        if(isSqlServerAccessible) {
            options.UseConnectionString(connectionString);
            options.UseDataStorePool(true);
        }
        else {
            options.UseCustomDataStoreProvider(new XpoInMemoryDataStoreProvider());
        }
    });
    xafBuilder.Modules
        .AddAuditTrailXpo(options =>
            options.AuditDataItemPersistentType = typeof(DevExpress.Persistent.BaseImpl.AuditDataItemPersistent))
        .Add<ConditionalAppearanceModule>()
        .Add<DashboardsModule>(options => {
            options.DashboardDataType = typeof(DevExpress.Persistent.BaseImpl.DashboardData);
        })
        .Add<NotificationsModule>()
        .Add<OfficeModule>()
        .AddReports(options => {
            options.EnableInplaceReports = true;
            options.ReportDataType = typeof(DevExpress.Persistent.BaseImpl.ReportDataV2);
            options.ReportStoreMode = DevExpress.ExpressApp.ReportsV2.ReportStoreModes.XML;
        })
        .AddValidation(options => {
            options.AllowValidationDetailsAccess = false;
        })
        .Add<ViewVariantsModule>()
        .AddMainDemoModule();

    xafBuilder.Security
        .UseIntegratedMode(options => {
            options.UseXpoPermissionsCaching();
            // See the security configuration in the MainDemoModuleExtensions.ConfigureSecurity method.
        }, securityModuleOptions => {
            securityModuleOptions.NonSecureActionsInitializing += (s, e) =>
                e.NonSecureActions.Add("Demo About Info");
        })
        .AddPasswordAuthentication(options => {
            options.IsSupportChangePassword = true;
        })
        .AddWindowsAuthentication(options => {
            options.CreateUserAutomatically((objectSpace, user) => {
                ((ApplicationUser)user).Roles.Add(objectSpace.FirstOrDefault<PermissionPolicyRole>(role => role.Name == "Users"));
            });
        })
        .AddAuthenticationProvider<CustomAuthenticationProvider>();

    xafBuilder.AddBuildStep(application => {
        application.ApplicationName = "MainDemo";
        application.CheckCompatibilityType = DevExpress.ExpressApp.CheckCompatibilityType.DatabaseSchema;
#if DEBUG
        application.DatabaseUpdateMode = DatabaseUpdateMode.UpdateDatabaseAlways;
#endif
        application.DatabaseVersionMismatch += (s, e) => {
            e.Updater.Update();
            e.Handled = true;
        };
    });
});

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddNegotiate(NegotiateDefaults.AuthenticationScheme, "Windows", opt => { })
    .AddJwtBearer(options => {
        options.TokenValidationParameters = new TokenValidationParameters() {
            ValidateIssuerSigningKey = true,
            //ValidIssuer = Configuration["Authentication:Jwt:Issuer"],
            //ValidAudience = Configuration["Authentication:Jwt:Audience"],
#pragma warning disable CA5404 // Demo template: set your own issuer and audience (see the lines above) and enable these checks; the token signature is still validated
            ValidateIssuer = false,
            ValidateAudience = false,
#pragma warning restore CA5404
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Authentication:Jwt:IssuerSigningKey"])),
            AuthenticationType = JwtBearerDefaults.AuthenticationScheme
        };
    });
/*.AddMicrosoftIdentityWebApi(
   jwtBearerOptions => {
       jwtBearerOptions.TokenValidationParameters.NameClaimType = "preferred_username";
   },
   msIdentityOptions => {
       builder.Configuration.Bind("Authentication:AzureAd", msIdentityOptions);
   },
   jwtBearerScheme: "AzureAd"); */

builder.Services.AddAuthorizationBuilder()
    .SetDefaultPolicy(new AuthorizationPolicyBuilder(
        JwtBearerDefaults.AuthenticationScheme,
        //"AzureAd",
        NegotiateDefaults.AuthenticationScheme)
        .RequireAuthenticatedUser()
        .RequireXafAuthentication()
        .Build());

var app = builder.Build();
if(ContainsArgument(args, "updateDatabase")) {
    using(var serviceScope = app.Services.CreateScope()) {
        return serviceScope.ServiceProvider.GetRequiredService<IDBUpdater>().Update(ContainsArgument(args, "forceUpdate"), ContainsArgument(args, "silent"));
    }
}
if(!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. To change this for production scenarios, see: https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseRequestLocalization();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.UseXafMiddleTier();
app.MapControllers();
app.Run();

return 0;

public partial class Program {
    public static string ConnectionString;
    private static bool ContainsArgument(string[] args, string argument) {
        return args.Any(arg => arg.TrimStart('/').TrimStart('-').ToLower() == argument.ToLower());
    }
}
