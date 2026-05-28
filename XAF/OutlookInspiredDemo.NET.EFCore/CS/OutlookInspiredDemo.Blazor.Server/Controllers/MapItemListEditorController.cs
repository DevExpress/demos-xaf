using DevExpress.ExpressApp;
using OutlookInspiredDemo.Blazor.Server.Editors.Maps;
using OutlookInspiredDemo.Module.BusinessObjects;
using MapItem = OutlookInspiredDemo.Module.BusinessObjects.MapItem;

namespace OutlookInspiredDemo.Blazor.Server.Controllers {
    public class MapItemListEditorController : ObjectViewController<ListView, MapItem> {
        protected override void OnActivated() {
            base.OnActivated();
            if(View.Editor is MapItemListEditor mapItemListEditor) {
                mapItemListEditor.CustomizeLayers += MapItemListEditorOnCustomizeLayers;
            }
        }
        protected override void OnDeactivated() {
            if(View.Editor is MapItemListEditor mapItemListEditor) {
                mapItemListEditor.CustomizeLayers -= MapItemListEditorOnCustomizeLayers;
            }
            base.OnDeactivated();
        }

        private void MapItemListEditorOnCustomizeLayers(object sender, CustomizeLayersArgs e) {
            bool isCustomer = ((PropertyCollectionSource)View.CollectionSource).MasterObject is Customer;

            var mapItemListEditor = (MapItemListEditor)sender;
            var mapItems = e.MapItems.Cast<MapItem>()
                .GroupBy(item => new { item.City, itemName = isCustomer ? item.ProductName : item.CustomerName })
                .Select(items => new MapItem {
                    City = items.Key.City,
                    Total = items.Sum(item => item.Total),
                    Latitude = items.First().Latitude,
                    Longitude = items.First().Longitude,
                    ProductName = isCustomer ? items.Key.itemName : null,
                    CustomerName = !isCustomer ? items.Key.itemName : null
                }).Cast<IMapItem>().ToArray();

            var dataSource = MapItemListEditor.CreateFeatureCollection(mapItems, items => items.Select(item => item.Total).ToList());
            var pieLayer = new PieLayer {
                DataSource = dataSource,
                Palette = mapItemListEditor.CreatePalette(dataSource.Features.Select(feature => feature.Properties.City)).Values.ToArray()
            };
            var predefinedLayer = new PredefinedLayer() { DataSource = "usa" };
            e.Layers.AddRange([predefinedLayer, pieLayer]);
            mapItemListEditor.Control.Bounds = MapItem.GetBounds(mapItems);
            mapItemListEditor.Control.Height = "500px";
        }

    }
}
