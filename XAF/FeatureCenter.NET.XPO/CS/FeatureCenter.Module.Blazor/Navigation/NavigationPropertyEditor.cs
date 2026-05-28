using System;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Blazor.Components.Models;
using DevExpress.ExpressApp.Blazor.Editors;
using DevExpress.ExpressApp.Blazor.Templates.Navigation.ActionControls;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Model.Core;
using DevExpress.ExpressApp.SystemModule;
using DevExpress.ExpressApp.Templates.ActionControls;
using FeatureCenter.Module.Navigation;

namespace FeatureCenter.Module.Blazor.Navigation;

[PropertyEditor(typeof(SingleChoiceAction), true)]
public class NavigationPropertyEditor(Type objectType, IModelMemberViewItem model)
    : BlazorPropertyEditorBase(objectType, model), IComplexViewItem {

    private new NavigationObject CurrentObject => (NavigationObject)base.CurrentObject;

    private new ISingleChoiceActionControl Control => (ISingleChoiceActionControl)this.ComponentModel?.ComponentContentHolder;
    public override ComponentContentRendererModel ComponentModel => (ComponentContentRendererModel)base.ComponentModel;

    private new SingleChoiceAction PropertyValue => (SingleChoiceAction)base.PropertyValue;

    private XafApplication application;

    public void Setup(IObjectSpace objectSpace, XafApplication application) {
        this.application = application;
    }

    protected override IComponentModel CreateComponentModel() {
        var model = new ComponentContentRendererModel {
            ComponentContentHolder = CreateNavigationControl(),
        };

        return model;
    }

    protected override void OnControlCreated() {
        base.OnControlCreated();

        SubscribeToControlEvents();
    }

    public override void BreakLinksToControl(bool unwireEventsOnly) {
        DestroyControl();

        base.BreakLinksToControl(unwireEventsOnly);
    }

    public override void Refresh() {
        if(ComponentModel != null) {
            DestroyControl();
            ComponentModel.ComponentContentHolder = CreateNavigationControl();
            SubscribeToControlEvents();
        }

        base.Refresh();
    }

    protected override object GetControlValueCore() {
        return base.PropertyValue;
    }

    protected override void ReadValueCore() {
        Control.SetChoiceActionItems(PropertyValue?.Items);
    }

    private ShowNavigationItemActionControl CreateNavigationControl() {
        var control = new ShowNavigationItemActionControl();
        ((IRequiresNavigationOptions)control).SetNavigationOptions(CreateNavigationRoot());
        ((IServiceProviderClient)control).SetServiceProvider(application.ServiceProvider);

        return control;
    }

    private IModelRootNavigationItems CreateNavigationRoot() {
        ModelApplicationCreator creator = ((ModelNode)application.Model).CreatorInstance;

        var stubNode = (IModelRootNavigationItems)creator.CreateNode(Guid.NewGuid().ToString(), typeof(IModelRootNavigationItems));
        stubNode.NavigationStyle = CurrentObject.NavigationStyle;

        return stubNode;
    }

    private void SubscribeToControlEvents() {
        Control.Execute += Control_Execute;
    }

    private void DestroyControl() {
        var control = Control;
        if(control == null) {
            return;
        }

        control.Execute -= Control_Execute;
        ((IDisposable)control).Dispose();
    }

    private void Control_Execute(object sender, SingleChoiceActionControlExecuteEventArgs e) {
        PropertyValue?.DoExecute(e.ChoiceActionItem);
    }
}
