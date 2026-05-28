using DevExpress.ExpressApp.Blazor.Components.Models;
using DevExpress.ExpressApp.Blazor.Editors;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using OutlookInspiredDemo.Module;
using OutlookInspiredDemo.Module.BusinessObjects;
using EditorAliases = OutlookInspiredDemo.Module.EditorAliases;

namespace OutlookInspiredDemo.Blazor.Server.Editors.Maps {
    [PropertyEditor(typeof(IMapsMarker), EditorAliases.MapHomeOfficePropertyEditor, false)]
    public class DxMapHomeOfficePropertyEditor(Type objectType, IModelMemberViewItem model) : BlazorPropertyEditorBase(objectType, model) {
        protected override IComponentModel CreateComponentModel() => new DxMapHomeOfficeComponentModel();
        public override DxMapHomeOfficeComponentModel ComponentModel => (DxMapHomeOfficeComponentModel)base.ComponentModel;
        protected override void ReadValueCore() {
            base.ReadValueCore();
            var modelHomeOffice = ((IModelOptionsHomeOffice)Model.Application.Options).HomeOffice;

            ComponentModel.Office = new MapsMarker("Home Office", modelHomeOffice.Latitude, modelHomeOffice.Longitude);
            ComponentModel.Center = (IMapsMarker)CurrentObject;
        }
    }
}
