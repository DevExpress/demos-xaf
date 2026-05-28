using System.Drawing;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Blazor.Editors;
using DevExpress.ExpressApp.Editors;
using OutlookInspiredDemo.Blazor.Server.Charts;
using OutlookInspiredDemo.Blazor.Server.Editors.Maps;
using OutlookInspiredDemo.Module.BusinessObjects;
using OutlookInspiredDemo.Module.Features.Maps;

namespace OutlookInspiredDemo.Blazor.Server.Controllers;

public class SalesMapItemDxChartListEditorController : ObjectViewController<DetailView, ISalesMapsMarker> {
    private DxChartListEditor chartListEditor;
    private bool IsCustomer => View.ObjectTypeInfo.Type == typeof(Customer);

    protected override void OnActivated() {
        base.OnActivated();
        View.CustomizeViewItemControl<ListPropertyEditor>(this, listPropertyEditor => {
            if(listPropertyEditor.ListView.Editor is DxChartListEditor mapItemDxChartListEditor) {
                chartListEditor = mapItemDxChartListEditor;
                chartListEditor.ControlsCreated += ChartListEditorOnControlsCreated;
            }
        });
    }
    protected override void OnDeactivated() {
        if(chartListEditor is not null) {
            chartListEditor.ControlsCreated -= ChartListEditorOnControlsCreated;
        }
        base.OnDeactivated();
    }

    private void ChartListEditorOnControlsCreated(object sender, EventArgs args) {
        chartListEditor.ChartModel.CustomizeSeriesPoint = e
            => e.PointAppearance.Color = ColorTranslator.FromHtml(e.Point.DataItems.Cast<MapItem>().First().Color);
        chartListEditor.SettingType = IsCustomer ? typeof(SalesProductChart) : typeof(SalesCustomerChart);

        var mapItemListEditor = View.GetItems<ListPropertyEditor>().Select(editor => editor.ListView?.Editor).OfType<MapItemListEditor>().First();
        mapItemListEditor.SelectionChanged += MapItemListEditorOnSelectionChanged;
        var mapItems = ((ProxyCollection)mapItemListEditor.DataSource).Cast<MapItem>().ToArray();
        mapItemListEditor.ApplyColors(mapItems, item => IsCustomer ? item.ProductName : item.CustomerName);
        chartListEditor.DataSource = mapItems;
    }
    private void MapItemListEditorOnSelectionChanged(object sender, EventArgs e) {
        var city = ((MapItemListEditor)sender).GetSelectedObjects().Cast<IMapItem>().FirstOrDefault()?.City;
        if(city == null) { return; }
        var mapItemListEditor = View.GetItems<ListPropertyEditor>().Select(editor => editor.ListView?.Editor).OfType<MapItemListEditor>().First();
        var dataSource = MapItems(mapItemListEditor).Where(item => item.City == city).ToArray();
        mapItemListEditor.ApplyColors(dataSource, item => IsCustomer ? item.ProductName : item.CustomerName);
        chartListEditor.DataSource = dataSource;
    }
    private static MapItem[] MapItems(MapItemListEditor mapItemListEditor) => ((ProxyCollection)mapItemListEditor.DataSource).Cast<MapItem>().ToArray();
}
