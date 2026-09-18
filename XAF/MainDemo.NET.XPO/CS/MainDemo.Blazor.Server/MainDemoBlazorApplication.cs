using DevExpress.Data.Utils;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Blazor;
using DevExpress.ExpressApp.Blazor.SystemModule;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.Utils;
using MainDemo.Blazor.Server.Controllers;

namespace MainDemo.Blazor.Server;

public class MainDemoBlazorApplication : BlazorApplication {
    class EmptySettingsStorage : SettingsStorage {
        public override string LoadOption(string optionPath, string optionName) => null;
        public override void SaveOption(string optionPath, string optionName, string optionValue) { }
    }
    private bool isCompatibilityChecked;

    protected override void OnSetupStarted() {
        base.OnSetupStarted();
#if DEBUG
        if(System.Diagnostics.Debugger.IsAttached && CheckCompatibilityType == CheckCompatibilityType.DatabaseSchema && !UseMemoryStore) {
            DatabaseUpdateMode = DatabaseUpdateMode.UpdateDatabaseAlways;
        }
#endif
    }

    protected override List<Controller> CreateLogonWindowControllers() {
        var controllers = base.CreateLogonWindowControllers();
        controllers.Add(new LogonTitleController());
        return controllers;
    }

    protected override bool IsCompatibilityChecked {
        get {
            if(UseMemoryStore) {
                return isCompatibilityChecked;
            }
            else {
                return base.IsCompatibilityChecked;
            }
        }
        set {
            if(UseMemoryStore) {
                isCompatibilityChecked = value;
            }
            else {
                base.IsCompatibilityChecked = value;
            }
        }
    }
    protected override SettingsStorage CreateLogonParameterStoreCore() {
        return new EmptySettingsStorage();
    }
    private bool UseMemoryStore {
        get {
            return false;
        }
    }
}
