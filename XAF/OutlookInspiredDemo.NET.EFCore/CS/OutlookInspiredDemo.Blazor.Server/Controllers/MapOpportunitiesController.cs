namespace OutlookInspiredDemo.Blazor.Server.Controllers {
    public class MapOpportunitiesController : Module.Features.Quotes.MapOpportunitiesController {
        protected override void OnActivated() {
            base.OnActivated();
            Active["Blazor"] = false;
        }
    }
}
