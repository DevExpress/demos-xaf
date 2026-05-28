using System.Drawing;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Templates;
using DevExpress.Persistent.Base;
using OutlookInspiredDemo.Module.BusinessObjects;

namespace OutlookInspiredDemo.Module.Features.Employees {
    class MapEmployeeController : ObjectViewController<ListView, Employee> {
        public const string MapItActionId = "MapEmployee";
        public PopupWindowShowAction MapEmployeeAction { get; }

        public MapEmployeeController() {
            MapEmployeeAction = new PopupWindowShowAction(this, MapItActionId, PredefinedCategory.View) {
                ImageName = "MapIt",
                PaintStyle = ActionItemPaintStyle.Image,
                SelectionDependencyType = SelectionDependencyType.RequireSingleObject
            };
            MapEmployeeAction.CustomizePopupWindowParams += MapEmployeeActionOnCustomizePopupWindowParams;
        }
        private void MapEmployeeActionOnCustomizePopupWindowParams(object sender, CustomizePopupWindowParamsEventArgs e) {
            var objectSpace = Application.CreateObjectSpace(typeof(Employee));
            var createdView = Application.CreateDetailView(objectSpace, Employee.MapsDetailView, false, objectSpace.GetObject(View.CurrentObject));
            e.View = createdView;
            e.Size = new Size(1024, 700);
        }
    }
}
