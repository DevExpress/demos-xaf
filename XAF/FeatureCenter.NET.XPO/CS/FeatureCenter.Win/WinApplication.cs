using System;
using System.Configuration;

using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Win;
using DevExpress.ExpressApp.Xpo;
using DevExpress.Internal;
using FeatureCenter.Module;
using FeatureCenter.Module.ListEditors;
using DevExpress.ExpressApp.ReportsV2.Win;
using DevExpress.Xpo.DB.Helpers;
using DevExpress.Persistent.Base;

namespace FeatureCenter.Win {
	public partial class FeatureCenterWindowsFormsApplication : WinApplication {

        #region Default XAF configuration options (https://www.devexpress.com/kb=T501418)
		static FeatureCenterWindowsFormsApplication() {
        }
        #endregion

		public FeatureCenterWindowsFormsApplication() {
			InitializeComponent();
            this.notificationsModule.NotificationsRefreshInterval = TimeSpan.FromMinutes(1);
            ValueManager.GetValueManager<bool>("IsXmlDataSetProvider").Value = IsXmlDataSetProviderUsed;
		}
		// You can also localize or customize built-in XAF status messages by overriding the XafApplication.UpdateStatus method (test the Context parameter with the DevExpress.ExpressApp.Localization.ApplicationStatusMesssageId enumeration value).
		public override void UpdateStatus(string context, string title, string message, params object[] additionalParams) {
			bool localizableDemoFlag = false;
			if (localizableDemoFlag) {
				if (context == DevExpress.ExpressApp.Localization.ApplicationStatusMessageId.ApplicationSetupStarted.ToString()) {
					title = "My localized title";
					message = "My localized message";
				}
			}
			base.UpdateStatus(context, title, message, additionalParams);
		}
		protected override void CreateDefaultObjectSpaceProvider(CreateCustomObjectSpaceProviderEventArgs args) {
            IXpoDataStoreProvider dataStoreProvider = new FeatureCenterXpoDataStoreProvider();
            ((FeatureCenterXpoDataStoreProvider)dataStoreProvider).Initialize(
                String.Format(@"XpoProvider=InMemoryDataStore; Read Only=True; Data Source={0}nwind.xml", AppDomain.CurrentDomain.SetupInformation.ApplicationBase),
                GetConnectionString());
            //
            args.ObjectSpaceProviders.Add(new XPObjectSpaceProvider(dataStoreProvider, true));
			args.ObjectSpaceProviders.Add(new NonPersistentObjectSpaceProvider(TypesInfo, null));
		}
		private static String GetConnectionString() {
			String result = null;
			ConnectionStringSettings connectionStringSettings = ConfigurationManager.ConnectionStrings["ConnectionString"];
			if (connectionStringSettings != null) {
				result = connectionStringSettings.ConnectionString;
			}
			else {
				connectionStringSettings = ConfigurationManager.ConnectionStrings["LocalDBConnectionString"];
				if (connectionStringSettings != null) {
					result = DbEngineDetector.PatchConnectionString(connectionStringSettings.ConnectionString);
				}
			}

			return result;
		}

        private static bool IsXmlDataSetProviderUsed {
            get {
                string connectionString = GetConnectionString();
                if(connectionString != null) {
                    if(!connectionString.Contains("XpoProvider")) {
                        return false;
                    }
                    var parser = new ConnectionStringParser(connectionString);
                    string provider = parser.GetPartByName("XpoProvider");
                    return (provider == "XmlDataSet");
                }
                return false;
            }
        }

		private void FeatureCenterWindowsFormsApplication_DatabaseVersionMismatch(object sender, DevExpress.ExpressApp.DatabaseVersionMismatchEventArgs e) {
			e.Updater.Update();
			e.Handled = true;
		}
	}
}
