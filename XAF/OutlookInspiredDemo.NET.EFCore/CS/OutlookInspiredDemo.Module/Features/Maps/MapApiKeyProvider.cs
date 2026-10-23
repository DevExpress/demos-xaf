namespace OutlookInspiredDemo.Module.Features.Maps {
    public class MapApiKeyProvider : IMapApiKeyProvider {
        public string Key => "";
    }
    public interface IMapApiKeyProvider {
        public string Key { get; }
    }

}
