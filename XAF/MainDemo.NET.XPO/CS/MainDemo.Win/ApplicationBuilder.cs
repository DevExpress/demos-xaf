using System.Configuration;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Principal;
using Demos.Data;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.ApplicationBuilder;
using DevExpress.ExpressApp.Design;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.Security.ClientServer;
using DevExpress.ExpressApp.Templates.ActionControls;
using DevExpress.ExpressApp.Updating;
using DevExpress.ExpressApp.Win;
using DevExpress.ExpressApp.Win.ApplicationBuilder;
using DevExpress.ExpressApp.Win.Templates;
using DevExpress.ExpressApp.Win.Templates.Bars.ActionControls;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.PermissionPolicy;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using MainDemo.Module;
using MainDemo.Module.BusinessObjects;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using DevExpress.AIIntegration;
using Microsoft.Extensions.AI;
using DevExpress.Data.Utils;
using DevExpress.XtraEditors;
using Azure.AI.OpenAI;

namespace MainDemo.Win;

public class ApplicationBuilder : IDesignTimeApplicationFactory {

    public static WinApplication BuildApplication() {
        var builder = WinApplication.CreateBuilder();
        // Register custom services for Dependency Injection. For more information, refer to the following topic: https://docs.devexpress.com/eXpressAppFramework/404430/
        // builder.Services.AddScoped<CustomService>();
        // Register 3rd-party IoC containers (like Autofac, Dryloc, etc.)
        // builder.UseServiceProviderFactory(new DryIocServiceProviderFactory());
        // builder.UseServiceProviderFactory(new AutofacServiceProviderFactory());
        #region AI Chat Client
        AIExtensionsContainerDesktop.Default.UnregisterChatClient();
        AIExtensionsContainerDesktop.Default.RegisterChatClient(
            _ => new AzureOpenAIClient(AzureOpenAIEndpoint, AzureOpenAIKey).GetChatClient("gpt-4.1").AsIChatClient());
        #endregion

        builder.UseApplication<MainDemoWinApplication>();
        // Modules
        builder.Modules
            .AddCloning(
            )
            .AddTreeListEditors()
            .AddConditionalAppearance()
            .AddDashboards(options => {
                options.DashboardDataType = typeof(DevExpress.Persistent.BaseImpl.DashboardData);
            })
            .AddFileAttachments()
            .AddNotifications()
            .AddOffice()
            .AddReports(options => {
                options.EnableInplaceReports = true;
                options.ReportDataType = typeof(DevExpress.Persistent.BaseImpl.ReportDataV2);
                options.ReportStoreMode = DevExpress.ExpressApp.ReportsV2.ReportStoreModes.XML;
            })
            .AddScheduler()
            .AddValidation()
            .AddViewVariants()
            .AddAI()
            .AddMainDemoModule()
            .Add<MainDemoWinModule>();

        builder.Services.Configure<ObjectSpaceProviderOptions>(options => {
            options.Events.OnObjectSpaceCreated += context => {

            };
        });

        // Object space providers
        builder.ObjectSpaceProviders
            .AddNonPersistent();
        // Security
        builder.Security
            .UseMiddleTierMode(options => {
                options.BaseAddress = new Uri("http://localhost:5000/");
                options.WaitForMiddleTierServerReady();
            }, securityModuleOptions => {
                securityModuleOptions.NonSecureActionsInitializing += (s, e) =>
                    e.NonSecureActions.Add("Demo About Info");
            })
            .AddWindowsAuthentication()
            /* .AddAzureAD(opt => {
                opt.ClientId = ConfigurationManager.AppSettings["azureAD_ClientId"];
                opt.TenantId = ConfigurationManager.AppSettings["azureAD_TenantId"];
                opt.Instance = ConfigurationManager.AppSettings["azureAD_Instance"];
                opt.Scopes = new[] { ConfigurationManager.AppSettings["azureAD_Scopes"] };
                opt.SchemeName = ConfigurationManager.AppSettings["middleTierServer_SchemeName"];
            }) */
            .AddPasswordAuthentication();


        // Finalize setup
        builder.AddBuildStep(application => {
            ((WinApplication)application).SplashScreen = new DevExpress.ExpressApp.Win.Utils.DXSplashScreen(
                typeof(Demos.Win.XafDemoSplashScreen),
                new DefaultOverlayFormOptions());
            application.ApplicationName = "MainDemo";
            application.Modules.FindModule<SecurityModule>().UserType = typeof(MainDemo.Module.BusinessObjects.ApplicationUser);
            application.CheckCompatibilityType = CheckCompatibilityType.DatabaseSchema;
            application.DatabaseUpdateMode = DatabaseUpdateMode.Never;
            application.LastLogonParametersRead += (s, e) => {
                // Just to read demo user name for logon.
                var logonParameters = e.LogonObject as AuthenticationStandardLogonParameters;
                if(logonParameters != null) {
                    if(string.IsNullOrEmpty(logonParameters.UserName)) {
                        logonParameters.UserName = "Sam";
                    }
                }
            };

            application.DatabaseVersionMismatch += (s, e) => {
                string message = "Application cannot connect to the specified database.";
                CompatibilityDatabaseIsOldError isOldError = e.CompatibilityError as CompatibilityDatabaseIsOldError;
                if(isOldError != null && isOldError.Module != null) {
                    message = "The client application cannot connect to the Middle Tier Application Server and its database. " +
                              "To avoid this error, ensure that both the client and the server have the same modules set. Problematic module: " + isOldError.Module.Name +
                              ". For more information, see https://docs.devexpress.com/eXpressAppFramework/113439/concepts/security-system/middle-tier-security-wcf-service#troubleshooting";
                }
                if(e.CompatibilityError == null) {
                    message = "You probably tried to update the database in Middle Tier Security mode from the client side. " +
                              "In this mode, the server application updates the database automatically. " +
                              "To disable the automatic database update, set the XafApplication.DatabaseUpdateMode property to the DatabaseUpdateMode.Never value in the client application.";
                }
                throw new InvalidOperationException(message);
            };
            application.CustomizeFormattingCulture += new EventHandler<CustomizeFormattingCultureEventArgs>(winApplication_CustomizeFormattingCulture);
            application.LastLogonParametersReading += new EventHandler<LastLogonParametersReadingEventArgs>(winApplication_LastLogonParametersReading);
            application.CustomizeTemplate += new EventHandler<CustomizeTemplateEventArgs>(WinApplication_CustomizeTemplate);
        });
        var winApplication = builder.Build();
        return winApplication;
    }

    private static void WinApplication_CustomizeTemplate(object sender, CustomizeTemplateEventArgs e) {
        if(e.Context == TemplateContext.ApplicationWindow || e.Context == TemplateContext.View) {
            var ribbonForm = e.Template as RibbonForm;
            var actionControlsSite = ribbonForm as IActionControlsSite;
            if((ribbonForm != null) && (actionControlsSite != null)) {
                var filtersActionControlContainer = actionControlsSite.ActionContainers.FirstOrDefault(x => x.ActionCategory == "Filters");
                if(filtersActionControlContainer is BarLinkActionControlContainer) {
                    BarLinkActionControlContainer barFiltersActionControlContainer = (BarLinkActionControlContainer)filtersActionControlContainer;
                    BarLinkContainerItem barFiltersItem = barFiltersActionControlContainer.BarContainerItem;
                    RibbonControl ribbonControl = ribbonForm.Ribbon;
                    foreach(RibbonPage page in ribbonControl.Pages) {
                        foreach(RibbonPageGroup group in page.Groups) {
                            var barFiltersItemLink = group.ItemLinks.FirstOrDefault(x => x.Item == barFiltersItem);
                            if(barFiltersItemLink != null) {
                                group.ItemLinks.Remove(barFiltersItemLink);
                            }
                        }
                    }
                    ribbonForm.Ribbon.PageHeaderItemLinks.Add(barFiltersItem);
                }

            }
        }
        else if((e.Context == TemplateContext.LookupControl) || (e.Context == TemplateContext.LookupWindow)) {
            var lookupControlTemplate = e.Template as LookupControlTemplate;
            if(lookupControlTemplate == null && e.Template is LookupForm) {
                lookupControlTemplate = ((LookupForm)e.Template).FrameTemplate;
            }
            if(lookupControlTemplate != null) {
                lookupControlTemplate.SearchActionContainer.ContainerId = "LookupFullTextSearch";
            }
        }
    }

    private static void winApplication_CustomizeFormattingCulture(object sender, CustomizeFormattingCultureEventArgs e) {
        e.FormattingCulture = CultureInfo.GetCultureInfo("en-US");
    }

    private static void winApplication_LastLogonParametersReading(object sender, LastLogonParametersReadingEventArgs e) {
        if(string.IsNullOrEmpty(e.SettingsStorage.LoadOption("", "UserName"))) {
            e.SettingsStorage.SaveOption("", "UserName", "Sam");
        }
    }

    XafApplication IDesignTimeApplicationFactory.Create()
        => BuildApplication();

    static string GetEnvironmentVariable(string variableName, bool allowSetNewEnvironmentVariable = false) {
        string environmentVariable = SafeEnvironment.GetEnvironmentVariable(variableName, EnvironmentVariableTarget.User);
        if(string.IsNullOrEmpty(environmentVariable) && allowSetNewEnvironmentVariable) {
            environmentVariable = XtraInputBox.Show($"Please enter {variableName} variable.", variableName, string.Empty);
            if(string.IsNullOrEmpty(environmentVariable))
                Application.Exit();
            SafeEnvironment.SetEnvironmentVariable(variableName, environmentVariable, EnvironmentVariableTarget.User);
        }
        return environmentVariable;
    }
    static Uri AzureOpenAIEndpoint {
        get {
            string azureOpenAIEndpoint = GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT", IsDeveloperMode);
            if(string.IsNullOrEmpty(azureOpenAIEndpoint))
                azureOpenAIEndpoint = "https://api.devexpress.com/demo-openai";//DevExpress proxy-server
            return new Uri(azureOpenAIEndpoint);
        }
    }
    static System.ClientModel.ApiKeyCredential AzureOpenAIKey {
        get {
            string azureOpenAIKey = GetEnvironmentVariable("AZURE_OPENAI_API_KEY", IsDeveloperMode);
            if(string.IsNullOrEmpty(azureOpenAIKey))
                azureOpenAIKey = "DEMO";//Demo key
            return new System.ClientModel.ApiKeyCredential(azureOpenAIKey);
        }
    }
    static bool IsDeveloperMode {
        get {
            return string.Equals(AssemblyInfo.Version, $"{AssemblyInfo.VersionShort}.0.0", StringComparison.InvariantCultureIgnoreCase);
        }
    }
}
