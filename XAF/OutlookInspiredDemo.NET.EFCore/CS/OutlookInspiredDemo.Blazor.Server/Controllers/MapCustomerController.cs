namespace OutlookInspiredDemo.Blazor.Server.Controllers {
    public class MapCustomerController : Module.Features.Customers.MapCustomerController {
        protected override void OnActivated() {
            base.OnActivated();
            Active["Blazor"] = false;
        }
    }
}
