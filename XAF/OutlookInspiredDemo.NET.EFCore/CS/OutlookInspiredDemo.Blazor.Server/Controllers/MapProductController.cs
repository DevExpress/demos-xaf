namespace OutlookInspiredDemo.Blazor.Server.Controllers {
    public class MapProductController : Module.Features.Products.MapProductController {
        protected override void OnActivated() {
            base.OnActivated();
            Active["Blazor"] = false;
        }
    }
}
