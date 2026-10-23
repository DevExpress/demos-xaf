using System.Configuration;
using System.Diagnostics;
using System.IO;
using DevExpress.ExpressApp;
using DevExpress.Persistent.Base;
using DevExpress.XtraEditors;

namespace OutlookInspiredDemo.Win;

static class Program {
    [STAThread]
    public static int Main(string[] args){
        
        FrameworkSettings.DefaultSettingsCompatibilityMode = FrameworkSettingsCompatibilityMode.Latest;
#if DEBUG || EASYTEST
        DevExpress.ExpressApp.Win.EasyTest.EasyTestRemotingRegistration.Register();
#endif
        WindowsFormsSettings.LoadApplicationSettings();
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
		DevExpress.Utils.ToolTipController.DefaultController.ToolTipType = DevExpress.Utils.ToolTipType.SuperTip;
        if(Tracing.GetFileLocationFromSettings() == FileLocation.CurrentUserApplicationDataFolder) {
            Tracing.LocalUserAppDataPath = Application.LocalUserAppDataPath;
        }
        Tracing.Initialize();
        DevExpress.Data.Utils.SafeEnvironment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Development");

        Initialization.RunSecurityServer(args);

        var winApplication = ApplicationBuilder.BuildApplication();
        try {
            
            winApplication.Setup();
            winApplication.Start();
        }
        catch(Exception e) {
            winApplication.StopSplash();
            winApplication.HandleException(e);
        }
        finally {
            Initialization.KillServerProcess();
        }
        return 0;
    }
}
