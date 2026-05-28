using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Blazor.Components.Models;
using DevExpress.ExpressApp.Blazor.Editors.ActionControls;
using DevExpress.ExpressApp.Blazor.SystemModule;
using DevExpress.ExpressApp.Blazor.Templates;
using DevExpress.ExpressApp.Blazor.Templates.ContextMenu.ActionControls;
using DevExpress.ExpressApp.Blazor.Templates.Ribbon;
using DevExpress.ExpressApp.Demos;
using DevExpress.ExpressApp.Templates.ActionControls;
using DevExpress.Persistent.Base;
using Microsoft.AspNetCore.Components;

namespace FeatureCenter.Blazor.Templates;

public class CustomDetailRibbonFormTemplate : DetailFormTemplateBase, ITemplateRibbonProvider, IHintTemplate {
    public DxRibbonAdapter Ribbon { get; }

    public CustomDetailRibbonFormTemplate(bool showTabImage) : base(showTabImage) {
        Ribbon = new DxRibbonAdapter(new DxRibbonModel());

        ListEditorActionColumnAdapter.AddActionContainer(nameof(PredefinedCategory.ListView));
        ListEditorActionColumnAdapter.AddActionContainer(nameof(PredefinedCategory.Edit));
        ListEditorActionColumnAdapter.AddActionContainer(nameof(PredefinedCategory.RecordEdit));

        DxContextMenuAdapter.AddActionContainer(nameof(PredefinedCategory.ObjectsCreation));
        DxContextMenuAdapter.AddActionContainer(nameof(PredefinedCategory.Save));
        DxContextMenuAdapter.AddActionContainer(nameof(PredefinedCategory.SaveOptions), isDropDown: true, defaultActionId: "SaveAndNew", autoChangeDefaultAction: true);
        DxContextMenuAdapter.AddActionContainer(nameof(PredefinedCategory.Edit));
        DxContextMenuAdapter.AddActionContainer(nameof(PredefinedCategory.RecordEdit));
        DxContextMenuAdapter.AddActionContainer(nameof(PredefinedCategory.UndoRedo));
        DxContextMenuAdapter.AddActionContainer(nameof(PredefinedCategory.Print));
        DxContextMenuAdapter.AddActionContainer(nameof(PredefinedCategory.View));
        DxContextMenuAdapter.AddActionContainer(nameof(PredefinedCategory.Export));
        DxContextMenuAdapter.AddActionContainer(nameof(PredefinedCategory.Reports));
        DxContextMenuAdapter.AddActionContainer(nameof(PredefinedCategory.OpenObject));
        DxContextMenuAdapter.AddActionContainer(nameof(PredefinedCategory.Menu));

        TabContextMenuAdapter.AddActionContainer(TabbedMdiContextMenuController.TabbedMdiContextMenuCategory);
    }
    protected override IEnumerable<IActionControlContainer> GetActionControlContainers() => Ribbon.ActionContainers
            .Union(ListEditorActionColumnAdapter.ActionContainers)
            .Union(DxContextMenuAdapter.ActionContainers)
            .Union(TabContextMenuAdapter.ActionContainers);
    protected override RenderFragment CreateComponent() => CustomDetailRibbonFormTemplateComponent.Create(this);
    protected override void BeginUpdate() {
        base.BeginUpdate();
        ((ISupportUpdate)Ribbon).BeginUpdate();
    }
    protected override void EndUpdate() {
        ((ISupportUpdate)Ribbon).EndUpdate();
        base.EndUpdate();
    }

    private string hint;
    public EventHandler HintChanged;
    public string Hint {
        get => hint;
        set {
            hint = value;
            HintChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
