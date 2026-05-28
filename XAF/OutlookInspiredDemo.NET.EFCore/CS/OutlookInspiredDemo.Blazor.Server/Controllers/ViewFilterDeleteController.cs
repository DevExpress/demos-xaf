using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.SystemModule;
using DevExpress.ExpressApp.Utils;
using DevExpress.Persistent.Base;

namespace OutlookInspiredDemo.Blazor.Server.Controllers {
    public class ViewFilterDeleteController : ObjectViewController<ListView, Module.BusinessObjects.ViewFilter> {
        private readonly SimpleAction deleteViewFilterAction;
        private SimpleAction deleteAction;

        public ViewFilterDeleteController() {
            deleteViewFilterAction = new SimpleAction(this, "DeleteViewFilter", PredefinedCategory.ObjectsCreation) {
                Caption = "Delete",
                SelectionDependencyType = SelectionDependencyType.RequireMultipleObjects,
                ImageName = "Delete"
            };
            deleteViewFilterAction.Executed += (_, _) => deleteAction.DoExecute();
        }

        protected override void OnDeactivated() {
            base.OnDeactivated();
            deleteAction.Active.ResultValueChanged -= ActiveOnResultValueChanged;
            deleteAction.Enabled.ResultValueChanged -= EnabledOnResultValueChanged;
        }

        protected override void OnActivated() {
            base.OnActivated();
            deleteAction = Frame.GetController<DeleteObjectsViewController>().DeleteAction;
            deleteAction.Active.ResultValueChanged += ActiveOnResultValueChanged;
            deleteAction.Enabled.ResultValueChanged += EnabledOnResultValueChanged;
        }

        private void EnabledOnResultValueChanged(object sender, BoolValueChangedEventArgs e) => deleteViewFilterAction.Enabled[nameof(ViewFilterDeleteController)] = e.NewValue;

        private void ActiveOnResultValueChanged(object sender, BoolValueChangedEventArgs e) => deleteViewFilterAction.Active[nameof(ViewFilterDeleteController)] = e.NewValue;
    }
}
