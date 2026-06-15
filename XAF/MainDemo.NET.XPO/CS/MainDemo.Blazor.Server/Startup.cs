using System.Text;
using Azure.AI.OpenAI;
using Demos.Data;
using DevExpress.AIIntegration;
using DevExpress.AspNetCore.Reporting;
using DevExpress.Blazor.Reporting;
using DevExpress.Data.Utils;
using DevExpress.ExpressApp.ApplicationBuilder;
using DevExpress.ExpressApp.Blazor.ApplicationBuilder;
using DevExpress.ExpressApp.Blazor.Services;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.WebApi.Services;
using DevExpress.Persistent.Base;
using MainDemo.Blazor.Server.Services;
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
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace MainDemo.Blazor.Server;

public class Startup {
    public Startup(IConfiguration configuration) {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    // This method gets called by the runtime. Use this method to add services to the container.
    // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
    public void ConfigureServices(IServiceCollection services) {
        services.AddScoped<IDataService, CustomDataService>();

        services.AddSingleton(typeof(HubConnectionHandler<>), typeof(ProxyHubConnectionHandler<>));

        #region AI Chat Client
        services.AddSingleton<IChatClient>(services => {
            EnsureAzureOpenAISettings();
            return new AzureOpenAIClient(new(AzureOpenAIEndpoint), new System.ClientModel.ApiKeyCredential(AzureOpenAIKey))
                    .GetChatClient("gpt-4.1").AsIChatClient();
        });
        #endregion

        services.AddRazorPages();
        services.AddServerSideBlazor();
        services.AddHttpContextAccessor();
        services.AddScoped<CircuitHandler, Services.Circuits.CircuitHandlerProxy>();
        services.AddXaf(Configuration, builder => {
            builder.UseApplication<MainDemoBlazorApplication>();

            builder.AddXafWebApi(webApiBuilder => {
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

            builder.Modules
                .AddAI((options, aiConfig) => {
                    aiConfig.AddBlazorReportingAIIntegration(cfg =>
                            cfg.AddSummarization(summarizeOptions =>
                                summarizeOptions.SetSummarizationMode(SummarizationMode.Abstractive)
                                .SetTemperature(0.1f))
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
                           .AddSummarization(configure => configure.SetSummarizationMode(SummarizationMode.Abstractive))
                           .AddTranslation(translationCfg => {
                               translationCfg
                                   .EnableTranslation()
                                   .EnableInlineTranslation()
                                   .SetLanguages(options.Languages);
                           });
                    });
                })
                .AddAuditTrailXpo()
                .AddCloning(
                )
                .AddConditionalAppearance()
                .AddDashboards(options => {
                    options.DashboardDataType = typeof(DevExpress.Persistent.BaseImpl.DashboardData);
                })
                .AddFileAttachments()
                .AddOffice()
                .AddReports()
                .AddValidation()
                .AddScheduler()
                .AddNotifications()
                .AddMainDemoModule()
                .Add<MainDemoBlazorModule>();

            builder.ObjectSpaceProviders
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
            builder.Security
                .UseIntegratedMode(options => {
                    options.UseXpoPermissionsCaching();
                    // See the security configuration in the MainDemoModuleExtensions.ConfigureSecurity method.
                })
                .AddPasswordAuthentication(options => {
                    options.IsSupportChangePassword = true;
                })
                .AddAuthenticationProvider<CustomAuthenticationProvider>();

            builder.AddBuildStep(application => {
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

        var authenticationBuilder = services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options => {
                options.LoginPath = "/LoginPage";
            })
            .AddJwtBearer(options => {
                options.TokenValidationParameters = new TokenValidationParameters() {
                    ValidIssuer = Configuration["Authentication:Jwt:ValidIssuer"],
                    ValidAudience = Configuration["Authentication:Jwt:ValidAudience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["Authentication:Jwt:IssuerSigningKey"])),
                    AuthenticationType = JwtBearerDefaults.AuthenticationScheme
                };
            });


        /* authenticationBuilder.AddMicrosoftIdentityWebApp(
            msIdentityOptions => {
                Configuration.Bind("Authentication:AzureAd", msIdentityOptions);
            }, cookieScheme: null, openIdConnectScheme: "MicrosoftEntraID"); */

        services.AddAuthorizationBuilder()
            .SetDefaultPolicy(new AuthorizationPolicyBuilder(
                JwtBearerDefaults.AuthenticationScheme)
                    .RequireAuthenticatedUser()
                    .RequireXafAuthentication()
                    .Build());

        services.AddControllers().AddOData((options, serviceProvider) => {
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

        services.AddSwaggerGen(c => {
            c.EnableAnnotations();
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "MainDemo", Version = "v1" });

            c.AddSecurityDefinition("JWT", new OpenApiSecurityScheme() {
                Type = SecuritySchemeType.Http,
                Name = "Bearer",
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header
            });
            c.AddSecurityRequirement(new OpenApiSecurityRequirement()
                {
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

        services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(o => {
            //The code below specifies that the naming of properties in an object serialized to JSON must always exactly match
            //the property names within the corresponding CLR type so that the property names are displayed correctly in the Swagger UI.
            //XPO is case-sensitive and requires this setting so that the example request data displayed by Swagger is always valid.
            //Comment this code out to revert to the default behavior.
            //See the following article for more information: https://learn.microsoft.com/en-us/dotnet/api/system.text.json.jsonserializeroptions.propertynamingpolicy
            o.JsonSerializerOptions.PropertyNamingPolicy = null;
        });

        services.AddScoped<InitialApplicationStateProvider>();
        services.AddScoped<InitialApplicationStateInitializer>();

        services.Configure<ModelNodeGenerationOptions>(options => options.UseNodeFiltering = true);
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env) {
        if(env.IsDevelopment()) {
            app.UseDeveloperExceptionPage();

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
            app.UseExceptionHandler("/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }
        app.UseHttpsRedirection();
        app.UseRequestLocalization();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthentication();

        app.UseAuthorization();
        app.UseAntiforgery();
        app.UseXaf();
        app.UseDevExpressBlazorReporting();
        app.UseEndpoints(endpoints => {
            endpoints.MapXafEndpoints();
            endpoints.MapBlazorHub();
            endpoints.MapFallbackToPage("/_Host");
            endpoints.MapControllers();
        });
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
    void EnsureAzureOpenAISettings() {
        AzureOpenAIEndpoint = Configuration.GetSection("AIIntegrationSettings")["EndpointUrl"];
        AzureOpenAIKey = Configuration.GetSection("AIIntegrationSettings")["Key"];
        if(string.IsNullOrEmpty(AzureOpenAIEndpoint)) { AzureOpenAIEndpoint = SafeEnvironment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT", EnvironmentVariableTarget.User); }
        if(string.IsNullOrEmpty(AzureOpenAIKey)) { AzureOpenAIKey = SafeEnvironment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY", EnvironmentVariableTarget.User); }
    }
    static string AzureOpenAIEndpoint { get; set; }
    static string AzureOpenAIKey { get; set; }
}
