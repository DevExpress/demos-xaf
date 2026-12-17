using System.Reflection;
using System.Text;
using Demos.Data;
using DevExpress.AIIntegration;
using DevExpress.AIIntegration.Chat;
using DevExpress.AspNetCore.Reporting;
using DevExpress.Blazor.Reporting;
using DevExpress.Data.Utils;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.ApplicationBuilder;
using DevExpress.ExpressApp.Blazor;
using DevExpress.ExpressApp.Blazor.ApplicationBuilder;
using DevExpress.ExpressApp.Blazor.Services;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.SystemModule;
using DevExpress.ExpressApp.Utils;
using DevExpress.ExpressApp.WebApi.Services;
using DevExpress.Persistent.Base;
using MainDemo.Blazor.Server;
using MainDemo.Blazor.Server.Components;
using MainDemo.Blazor.Server.Services;
using MainDemo.Blazor.Server.Services.Circuits;
using MainDemo.Module;
using MainDemo.Module.BusinessObjects;
using MainDemo.Module.BusinessObjects.NonPersistent;
using MainDemo.WebApi.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.AspNetCore.OData;
using Microsoft.AspNetCore.OData.Batch;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.AI;
using Microsoft.Identity.Web;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OpenAI;
using OpenAI.Chat;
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
AboutInfo.Instance.Version = "Version " + AssemblyInfo.FileVersion;
AboutInfo.Instance.Copyright = AssemblyInfo.AssemblyCopyright + " All Rights Reserved";
FrameworkSettings.DefaultSettingsCompatibilityMode = FrameworkSettingsCompatibilityMode.Latest;
SecurityStrategy.AutoAssociationReferencePropertyMode = ReferenceWithoutAssociationPermissionsMode.AllMembers;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IDataService, CustomDataService>();

builder.Services.AddSingleton(typeof(HubConnectionHandler<>), typeof(ProxyHubConnectionHandler<>));

#region AI Chat Client
// Review the following AI security and cost considerations: https://www.devexpress.com/go/XAF_AI_Integration_Security_Considerations.aspx
builder.Services.AddChatClient(services => {
    EnsureAzureOpenAISettings(builder.Configuration);
    var azureOpenAIV1Endpoint = new Uri($"{AzureOpenAIEndpoint.TrimEnd('/')}/openai/v1");
    var azureOpenAIClient = new OpenAIClient(
        new System.ClientModel.ApiKeyCredential(AzureOpenAIKey),
        new OpenAIClientOptions { Endpoint = azureOpenAIV1Endpoint }
    );
#pragma warning disable OPENAI001 // Responses API is experimental
    return azureOpenAIClient.GetResponsesClient().AsIChatClient("demo-mini");
#pragma warning restore OPENAI001
});
builder.Services.AddKeyedScoped<IChatResponseProvider>(DevExpress.ExpressApp.AI.Blazor.Controllers.BlazorAIAssistantController.ChatResponseProviderServiceKey, (provider, key) => {
    var baseClient = provider.GetRequiredService<IChatClient>();
    return baseClient.AsBuilder()
       .UseDXTools()
       .UseFunctionInvocation()
       .Build(provider).AsIChatResponseProvider();
});

builder.Services.AddDevExpressAI();
#endregion

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CircuitHandler, CircuitHandlerProxy>();
builder.Services.AddXaf(builder.Configuration, xafBuilder => {
    xafBuilder.UseApplication<MainDemoBlazorApplication>();
    xafBuilder.AddXafWebApi(webApiBuilder => {
        webApiBuilder.AddXpoServices();
        webApiBuilder.ConfigureOptions(options => {
            options.BusinessObject<ApplicationUser>();
            options.BusinessObject<Department>();
            options.BusinessObject<Employee>();
            options.BusinessObject<Location>();
            options.BusinessObject<Paycheck>();
            options.BusinessObject<PortfolioFileData>();
            options.BusinessObject<Position>();
            options.BusinessObject<Resume>();
            options.BusinessObject<DemoTask>();
            options.BusinessObject<CustomNonPersistentObject>();
            options.ConfigureBusinessObjectActionEndpoints(options => {
                options.EnableActionEndpoints = true;
            });
        });
    });
    xafBuilder.Modules
        .AddReports()
        .AddAuditTrailXpo()
        .AddCloning(
        )
        .AddConditionalAppearance()
        .AddDashboards(options => {
            options.DashboardDataType = typeof(DevExpress.Persistent.BaseImpl.DashboardData);
        })
        .AddFileAttachments()
        .AddOffice()
        .AddValidation()
        .AddScheduler()
        .AddNotifications()
        .AddAI((options, aiConfig) => {
            options.AddAIChat();
            aiConfig.AddBlazorReportingAIIntegration(cfg => cfg.AddSummarization(summarizeOptions =>
                summarizeOptions.SetSummarizationMode(SummarizationMode.Abstractive))
                    .AddTranslation(translateOptions =>
                        translateOptions.SetLanguages(options.Languages)
                            .EnableTranslation()
                            .EnableInlineTranslation())
                 );
            aiConfig.AddWebReportingAIIntegration(reportingCfg => {
                reportingCfg
                   .AddPromptToReportConverter()
                   .AddPromptToExpressionConverter()
                   .AddLocalization()
                   .AddTestDataSource()
                   .AddSummarization(configure => configure.SetSummarizationMode(SummarizationMode.Abstractive))
                   .AddTranslation(translationCfg => {
                       translationCfg
                           .EnableTranslation()
                           .EnableInlineTranslation()
                           .SetLanguages(options.Languages);
                   });
            });
        })
        .AddMainDemoModule()
        .Add<MainDemoBlazorModule>();

    xafBuilder.ObjectSpaceProviders
        .AddSecuredXpo((serviceProvider, options) => {
            bool isSqlServerAccessible = DemoDbEngineDetectorHelper.IsSqlServerAccessible();
            if(isSqlServerAccessible) {
                options.ConnectionString = GetConnectionString(serviceProvider);
                var useMemoryStore = false;
                options.EnablePoolingInConnectionString = !useMemoryStore;
            }
            else {
                options.UseCustomDataStoreProvider(new XpoInMemoryDataStoreProvider());
            }
            options.ThreadSafe = true;
            options.UseSharedDataStoreProvider = true;
        })
        .AddNonPersistent();
    xafBuilder.Security
        .UseIntegratedMode(options => {
            options.UseXpoPermissionsCaching();
            // See the security configuration in the MainDemoModuleExtensions.ConfigureSecurity method.
        })
        .AddPasswordAuthentication(options => {
            options.IsSupportChangePassword = true;
        })
        .AddAuthenticationProvider<CustomAuthenticationProvider>();

    xafBuilder.AddBuildStep(application => {
        application.ApplicationName = "MainDemo";
        application.CheckCompatibilityType = DevExpress.ExpressApp.CheckCompatibilityType.DatabaseSchema;
        application.DatabaseVersionMismatch += (s, e) => {
            e.Updater.Update();
            e.Handled = true;
        };
        application.LastLogonParametersRead += (s, e) => {
            if(e.LogonObject is AuthenticationStandardLogonParameters logonParameters && string.IsNullOrEmpty(logonParameters.UserName)) {
                logonParameters.UserName = "Sam";
            }
        };
    });
});
builder.Services.AddOptions<ThemeOptions>().Configure<IXafLayoutDirectionService>((options, layoutDirection) => {
    if(layoutDirection.IsRightToLeft) {
        options.Groups.RemoveAll(group => !group.IsFluent);
    }
});

var authenticationBuilder = builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => {
        options.LoginPath = "/LoginPage";
    })
    .AddJwtBearer(options => {
        options.TokenValidationParameters = new TokenValidationParameters() {
            ValidIssuer = builder.Configuration["Authentication:Jwt:ValidIssuer"],
            ValidAudience = builder.Configuration["Authentication:Jwt:ValidAudience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Authentication:Jwt:IssuerSigningKey"])),
            AuthenticationType = JwtBearerDefaults.AuthenticationScheme
        };
    });
/* authenticationBuilder.AddMicrosoftIdentityWebApp(
    msIdentityOptions => {
        builder.Configuration.Bind("Authentication:AzureAd", msIdentityOptions);
    }, cookieScheme: null, openIdConnectScheme: "MicrosoftEntraID"); */

builder.Services.AddAuthorizationBuilder()
    .SetDefaultPolicy(new AuthorizationPolicyBuilder(
        JwtBearerDefaults.AuthenticationScheme)
            .RequireAuthenticatedUser()
            .RequireXafAuthentication()
            .Build());

builder.Services.AddControllers().AddOData((options, serviceProvider) => {
    options
        .EnableQueryFeatures(100)
        .AddRouteComponents("api/odata", new EdmModelBuilder(serviceProvider).GetEdmModel(), Microsoft.OData.ODataVersion.V401, _routeServices => {
            _routeServices.ConfigureXafWebApiServices();

#if DEBUG
            // Batch edit ->
            _routeServices.AddSingleton<ODataBatchHandler, DefaultODataBatchHandler>();
            // <- Batch edit
#endif
        });
});

builder.Services.AddSwaggerGen(c => {
    c.EnableAnnotations();
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "MainDemo", Version = "v1" });

    c.AddSecurityDefinition("JWT", new OpenApiSecurityScheme() {
        Type = SecuritySchemeType.Http,
        Name = "Bearer",
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement() {
        {
            new OpenApiSecurityScheme() {
                Reference = new OpenApiReference() {
                    Type = ReferenceType.SecurityScheme,
                    Id = "JWT"
                }
            },
            new string[0]
        },
    });
});

// Arabic texts in this demo are translated from English using AI. Language switchers show a note about it.
builder.Services.Configure<LocalizationOptions>(options => options.LanguageSwitcherNote = () => CaptionHelper.GetLocalizedText("LanguageSwitcher", "Note"));
builder.Services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(o => {
    //The code below specifies that the naming of properties in an object serialized to JSON must always exactly match
    //the property names within the corresponding CLR type so that the property names are displayed correctly in the Swagger UI.
    //XPO is case-sensitive and requires this setting so that the example request data displayed by Swagger is always valid.
    //Comment this code out to revert to the default behavior.
    //See the following article for more information: https://learn.microsoft.com/en-us/dotnet/api/system.text.json.jsonserializeroptions.propertynamingpolicy
    o.JsonSerializerOptions.PropertyNamingPolicy = null;
});

builder.Services.AddScoped<InitialApplicationStateProvider>();
builder.Services.AddScoped<InitialApplicationStateInitializer>();

WebApplication app = builder.Build();
if(ContainsArgument(args, "updateDatabase")) {
    using(var serviceScope = app.Services.CreateScope()) {
        var services = serviceScope.ServiceProvider;
        return services.GetRequiredService<IDBUpdater>().Update(ContainsArgument(args, "forceUpdate"), ContainsArgument(args, "silent"));

    }
}
if(app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI(c => {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "MainDemo WebApi v1");
    });

#if DEBUG
    // Batch edit ->
    app.UseODataBatching();
    app.UseODataQueryRequest();
    // <- Batch edit
#endif
}
else {
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseWhen(context => !context.Request.Path.StartsWithSegments("/api"), appBuilder => appBuilder.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true));
app.UseHttpsRedirection();
app.UseRequestLocalization();
app.UseRouting();
app.UseAuthentication();

app.UseAuthorization();
app.UseAntiforgery();
app.UseXaf();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(BlazorApplication).Assembly);
app.UseDevExpressBlazorReporting();
app.MapXafEndpoints();
app.MapControllers();
app.Run();
return 0;
public partial class Program {
    static bool ContainsArgument(string[] args, string argument)
        => args.Any(arg => arg.TrimStart('/').TrimStart('-').ToLower() == argument.ToLower());
    static void EnsureAzureOpenAISettings(IConfiguration configuration) {
        AzureOpenAIEndpoint = configuration.GetSection("AIIntegrationSettings")["EndpointUrl"];
        AzureOpenAIKey = configuration.GetSection("AIIntegrationSettings")["Key"];
        if(string.IsNullOrEmpty(AzureOpenAIEndpoint)) { AzureOpenAIEndpoint = SafeEnvironment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT", EnvironmentVariableTarget.User); }
        if(string.IsNullOrEmpty(AzureOpenAIKey)) { AzureOpenAIKey = SafeEnvironment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY", EnvironmentVariableTarget.User); }
    }
    public static string GetConnectionString(IServiceProvider serviceProvider) {
        IConfiguration configuration = serviceProvider.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>();
        string connectionString = null;
        if(configuration.GetConnectionString("ConnectionString") != null) {
            connectionString = configuration.GetConnectionString("ConnectionString");
        }
#if EASYTEST
        if(configuration.GetConnectionString("EasyTestConnectionString") != null) {
            connectionString = configuration.GetConnectionString("EasyTestConnectionString");
        }
#endif
        return connectionString;
    }

    static string AzureOpenAIEndpoint { get; set; }
    static string AzureOpenAIKey { get; set; }
}
