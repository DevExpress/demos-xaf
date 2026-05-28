using System;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Updating;
using DevExpress.ExpressApp.Utils;
using FeatureCenter.Module.Blazor.ListEditors;

namespace FeatureCenter.Module.Blazor {
    [ToolboxItemFilter("Xaf.Platform.Blazor")]
    public partial class FeatureCenterBlazorModule : ModuleBase {
        public FeatureCenterBlazorModule() {
            InitializeComponent();
            DataAccessModeHelper.RegisterEditorSupportedModes(typeof(BlazorCustomListEditor), new[] { CollectionSourceDataAccessMode.Client });
        }
        public override IEnumerable<ModuleUpdater> GetModuleUpdaters(IObjectSpace objectSpace, Version versionFromDB) {
            return ModuleUpdater.EmptyModuleUpdaters;
        }
        public override void Setup(XafApplication application) {
            base.Setup(application);
            // Manage various aspects of the application UI and behavior at the module level.
        }
    }
}
