using System.Reflection;
using System.Text;
using Demos.Data;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.ApplicationBuilder;
using DevExpress.ExpressApp.ConditionalAppearance;
using DevExpress.ExpressApp.Dashboards;
using DevExpress.ExpressApp.Notifications;
using DevExpress.ExpressApp.Office;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.Utils;
using DevExpress.ExpressApp.ViewVariantsModule;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using MainDemo.Module;
using MainDemo.Module.BusinessObjects;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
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
FrameworkSettings.DefaultSettingsCompatibilityMode = FrameworkSettingsCompatibilityMode.Latest;
SecurityStrategy.AutoAssociationReferencePropertyMode = ReferenceWithoutAssociationPermissionsMode.AllMembers;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddXafMiddleTier(builder.Configuration, xafBuilder => {
    xafBuilder.Modules.AddAuditTrailEFCore()
    .Add<ConditionalAppearanceModule>()
    .Add<DashboardsModule>(options => {
        options.DashboardDataType = typeof(DevExpress.Persistent.BaseImpl.EF.DashboardData);
    })
    .Add<NotificationsModule>()
    .Add<OfficeModule>()
    .AddReports(options => {
        options.EnableInplaceReports = true;
        options.ReportDataType = typeof(DevExpress.Persistent.BaseImpl.EF.ReportDataV2);
        options.ReportStoreMode = DevExpress.ExpressApp.ReportsV2.ReportStoreModes.XML;
    })
    .AddValidation(options => {
        options.AllowValidationDetailsAccess = false;
    })
    .Add<ViewVariantsModule>()
    .AddMainDemoModule();

    xafBuilder.ObjectSpaceProviders
        .AddSecuredEFCore()
        .WithAuditedDbContext(contexts => {
            string connectionString = null;
            if(builder.Configuration.GetConnectionString("ConnectionString") != null) {
                connectionString = builder.Configuration.GetConnectionString("ConnectionString");
            }
            bool isSqlServerAccessible = DemoDbEngineDetectorHelper.IsSqlServerAccessible();
            contexts.Configure<MainDemoDbContext, AuditingDbContext>(
                (application, businessObjectDbContextOptions) => {
                    if(isSqlServerAccessible) {
                        businessObjectDbContextOptions.UseConnectionString(connectionString);
                    }
                    else {
                        businessObjectDbContextOptions.UseInMemoryDatabase();
                    }
                    businessObjectDbContextOptions.ConfigureWarnings(x => x.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.MultipleCollectionIncludeWarning));
                },
                (application, auditHistoryDbContextOptions) => {
                    if(isSqlServerAccessible) {
                        auditHistoryDbContextOptions.UseConnectionString(connectionString);
                    }
                    else {
                        auditHistoryDbContextOptions.UseInMemoryDatabase();
                    }
                });
        })
        .AddNonPersistent();

    xafBuilder.Security
        .UseIntegratedMode(options => {
            // See the security configuration in the MainDemoModuleExtensions.ConfigureSecurity method.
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
        //if(System.Diagnostics.Debugger.IsAttached) {
        application.DatabaseUpdateMode = DatabaseUpdateMode.UpdateDatabaseAlways;
        //}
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
   /* .AddMicrosoftIdentityWebApi(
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
        serviceScope.ServiceProvider.GetRequiredService<DevExpress.ExpressApp.Utils.IDBUpdater>().Update(ContainsArgument(args, "forceUpdate"), ContainsArgument(args, "silent"));
        return 0;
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
static bool ContainsArgument(string[] args, string argument) {
    return args.Any(arg => arg.TrimStart('/').TrimStart('-').ToLower() == argument.ToLower());
}
