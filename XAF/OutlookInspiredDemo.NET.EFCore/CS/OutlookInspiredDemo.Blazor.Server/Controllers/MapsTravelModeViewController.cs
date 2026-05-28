using DevExpress.Blazor;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Templates;
using DevExpress.Persistent.Base;
using OutlookInspiredDemo.Blazor.Server.Editors.Maps;
using OutlookInspiredDemo.Module.BusinessObjects;

namespace OutlookInspiredDemo.Blazor.Server.Controllers {
    public class MapsTravelModeViewController : ObjectViewController<DetailView, Employee> {
        private readonly SingleChoiceAction travelModeAction;

        public MapsTravelModeViewController() {
            TargetViewId = Employee.MapsDetailView;
            travelModeAction = new SingleChoiceAction(this, "TravelMode", PredefinedCategory.PopupActions);
            travelModeAction.Caption = "Travel Mode";
            travelModeAction.Items.AddRange(
            [
                new ChoiceActionItem("Driving", MapRouteMode.Driving){ ImageName = "Driving" },
                new ChoiceActionItem("Walking", MapRouteMode.Walking){ ImageName = "Walking" }
            ]);
            travelModeAction.SelectedItem = travelModeAction.Items.First();
            travelModeAction.ItemType = SingleChoiceActionItemType.ItemIsOperation;
            travelModeAction.ImageMode = ImageMode.UseItemImage;
            travelModeAction.DefaultItemMode = DefaultItemMode.LastExecutedItem;
            travelModeAction.PaintStyle = ActionItemPaintStyle.Image;
            travelModeAction.Executed += ActionOnExecuted;
        }
        private void ActionOnExecuted(object sender, ActionBaseEventArgs e)
            => View.GetItems<DxMapHomeOfficePropertyEditor>().First().ComponentModel.MapRouteMode = (MapRouteMode)travelModeAction.SelectedItem.Data;
    }
}
