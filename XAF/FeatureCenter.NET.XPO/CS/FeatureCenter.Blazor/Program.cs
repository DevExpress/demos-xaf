using DevExpress.Blazor.Reporting;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Blazor;
using DevExpress.ExpressApp.Blazor.Services;
using DevExpress.ExpressApp.Dashboards.Blazor;
using DevExpress.ExpressApp.Notifications.Blazor;
using DevExpress.ExpressApp.Office.Blazor;
using DevExpress.ExpressApp.ReportsV2.Blazor;
using DevExpress.ExpressApp.Scheduler.Blazor;
using FeatureCenter.Blazor;
using FeatureCenter.Blazor.Components;
using FeatureCenter.Blazor.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

FrameworkSettings.DefaultSettingsCompatibilityMode = FrameworkSettingsCompatibilityMode.Latest;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.AddXaf<FeatureCenterBlazorApplication>(builder.Configuration);
builder.Services.AddScoped<CircuitHandler, CircuitHandlerProxy>();
builder.Services.AddXafDashboards();
builder.Services.AddXafOffice();
builder.Services.AddXafReporting();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();

builder.Services.AddScoped<InitialApplicationStateProvider>();
builder.Services.AddScoped<InitialApplicationStateInitializer>();
builder.Services.AddScheduler();
builder.Services.AddNotifications();

var app = builder.Build();
if(!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseWhen(context => !context.Request.Path.StartsWithSegments("/api"), appBuilder => appBuilder.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true));

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAntiforgery();
app.UseXaf();
app.UseDevExpressBlazorReporting();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(BlazorApplication).Assembly);
app.MapXafDashboards();
app.MapControllers();
app.Run();

return 0;
