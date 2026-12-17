using System.Reflection;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.AspNetCore.DesignTime;
using DevExpress.ExpressApp.Design;
using DevExpress.ExpressApp.Utils;
using OutlookInspiredDemo.Module.BusinessObjects;
using System.Text;
using DevExpress.ExpressApp.ApplicationBuilder;
using DevExpress.ExpressApp.MultiTenancy;
using DevExpress.ExpressApp.Security;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OutlookInspiredDemo.Module;

DevExpress.Utils.DeserializationSettings.RegisterTrustedClass(typeof(MapItem));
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
DevExpress.ExpressApp.Security.SecurityStrategy.AutoAssociationReferencePropertyMode = DevExpress.ExpressApp.Security.ReferenceWithoutAssociationPermissionsMode.AllMembers;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddXafMiddleTier(builder.Configuration, xafBuilder => {

    xafBuilder.Modules
        .AddReports(options => options.ReportDataType = typeof(DevExpress.Persistent.BaseImpl.EF.ReportDataV2))
        .Add<OutlookInspiredModule>();


    xafBuilder.AddMultiTenancy()
        .WithTenantDatabaseUpdater()
        .WithHostDbContext((serviceProvider, options) => {
            string connectionString = builder.Configuration.GetConnectionString("ConnectionString");
#if EASYTEST
            connectionString = builder.Configuration.GetConnectionString("EasyTestConnectionString");
#endif
            options.UseConnectionString(connectionString);
        })
        .WithSharedBusinessObjects(typeof(TaxRate))
        .WithTenantResolver<TenantByEmailResolver>();


    xafBuilder.ObjectSpaceProviders
        .AddSecuredEFCore(options => {
        })
        .WithDbContext<OutlookInspiredDemo.Module.BusinessObjects.OutlookInspiredEFCoreDbContext>((serviceProvider, options) => {
            string connectionString = serviceProvider.GetRequiredService<IConnectionStringProvider>().GetConnectionString();
            options.UseConnectionString(connectionString);
            options.UseSqlServer(o => o.UseCompatibilityLevel(120));
        })
        .AddNonPersistent();

    xafBuilder.Security
        .UseIntegratedMode(options => {
            options.Lockout.Enabled = true;
            options.RoleType = typeof(PermissionPolicyRole);
            options.UserTokenType = typeof(UserToken);
            // ApplicationUser descends from PermissionPolicyUser and supports the OAuth authentication. For more information, refer to the following topic: https://docs.devexpress.com/eXpressAppFramework/402197
            // If your application uses PermissionPolicyUser or a custom user type, set the UserType property as follows:
            options.UserType = typeof(OutlookInspiredDemo.Module.BusinessObjects.ApplicationUser);
            // ApplicationUserLoginInfo is only necessary for applications that use the ApplicationUser user type.
            // If you use PermissionPolicyUser or a custom user type, comment out the following line:
            options.UserLoginInfoType = typeof(OutlookInspiredDemo.Module.BusinessObjects.ApplicationUserLoginInfo);
            options.Events.OnSecurityStrategyCreated += securityStrategy => {
                ((SecurityStrategy)securityStrategy).PermissionsReloadMode = PermissionsReloadMode.CacheOnFirstAccess;
            };
        })
        .AddPasswordAuthentication(options => {
            options.IsSupportChangePassword = true;
        });

    xafBuilder.AddBuildStep(application => {
        application.ApplicationName = "SetupApplication.OutlookInspiredDemo";
        application.CheckCompatibilityType = DevExpress.ExpressApp.CheckCompatibilityType.DatabaseSchema;
        if(application.CheckCompatibilityType == CheckCompatibilityType.DatabaseSchema) {
            application.DatabaseUpdateMode = DatabaseUpdateMode.UpdateDatabaseAlways;
            application.DatabaseVersionMismatch += (s, e) => {
                e.Updater.Update();
                e.Handled = true;
            };
        }
    });
});

builder.Services.AddAuthentication()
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

builder.Services.AddAuthorizationBuilder()
    .SetDefaultPolicy(new AuthorizationPolicyBuilder(
        JwtBearerDefaults.AuthenticationScheme)
        .RequireAuthenticatedUser()
        .RequireXafAuthentication()
        .Build());
var app = builder.Build();
if(ContainsArgument(args, "updateDatabase")) {
    using(var serviceScope = app.Services.CreateScope()) {
        return serviceScope.ServiceProvider.GetRequiredService<IDBUpdater>().Update(ContainsArgument(args, "forceUpdate"), ContainsArgument(args, "silent"));
    }
}
if(app.Environment.IsDevelopment()) {
    app.UseDeveloperExceptionPage();
}
else {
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
