using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DevExpress.ExpressApp.ConditionalAppearance;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.XtraRichEdit;
using OutlookInspiredDemo.Module.Attributes;
using OutlookInspiredDemo.Module.Features;
using OutlookInspiredDemo.Module.Features.CloneView;
using OutlookInspiredDemo.Module.Features.Maps;
using BaseEditorAliases = DevExpress.ExpressApp.Editors.EditorAliases;

namespace OutlookInspiredDemo.Module.BusinessObjects {
    [ImageName("BO_Product")]
    [CloneView(CloneViewType.DetailView, BrochureDetailView)]
    [CloneView(CloneViewType.ListView, LayoutViewListView)]
    [CloneView(CloneViewType.DetailView, MapsDetailView)]
    [Appearance("UnAvailable", AppearanceItemType.ViewItem, "!" + nameof(Available), TargetItems = "*", FontStyle = DevExpress.Drawing.DXFontStyle.Strikeout)]
    [XafDefaultProperty(nameof(Name))]
    public class Product : OutlookInspiredBaseObject, IViewFilter, ISalesMapsMarker, ILayoutViewItem {
        public const string LayoutViewListView = "ProductLayoutView_ListView";
        public const string BrochureDetailView = "Product_Brochure_DetailView";
        public const string MapsDetailView = "Product_DetailView_Maps";

        [FontSizeDelta(8)]
        [MaxLength(100)]
        public virtual string Name { get; set; }
        [EditorAlias(EditorAliases.DxHtmlPropertyEditor)]
        public virtual string Description { get; set; }

        public virtual DateTime ProductionStart { get; set; }
        public virtual bool Available { get; set; }
        [ImageEditor(ListViewImageEditorMode = ImageEditorMode.PictureEdit,
            DetailViewImageEditorMode = ImageEditorMode.PictureEdit, ImageSizeMode = ImageSizeMode.Zoom)]
        public virtual byte[] Image { get; set; }
        public virtual Employee Support { get; set; }
        public virtual Employee Engineer { get; set; }
        [Browsable(false)]
        public virtual Guid? EngineerId { get; set; }
        [XafDisplayName("Inventory")]
        public virtual int? CurrentInventory { get; set; }
        public virtual int Backorder { get; set; }
        public virtual int Manufacturing { get; set; }

        [NotMapped]
        public ObservableCollection<MapItem> Sales { get; set; } = new();

        [NotMapped]
        [HideInUI(HideInUI.DetailView)]
        public virtual ObservableCollection<MapItem> CitySales { get; set; } = new();
        [HideInUI(HideInUI.FilterEditor)]
        public virtual Picture PrimaryImage { get; set; }
        [Column(TypeName = CurrencyType)]
        public virtual decimal Cost { get; set; }
        [Column(TypeName = CurrencyType)]
        public virtual decimal SalePrice { get; set; }
        [Column(TypeName = CurrencyType)]
        public virtual decimal RetailPrice { get; set; }
        public virtual double Weight { get; set; }
        public virtual double ConsumerRating { get; set; }
        public virtual ProductCategory Category { get; set; }

        [InverseProperty(nameof(ProductCatalog.Product))]
        [Aggregated]
        public virtual ObservableCollection<ProductCatalog> Catalogs { get; set; } = new();

        [Aggregated]
        public virtual ObservableCollection<ProductImage> Images { get; set; } = new();

        [Aggregated]
        public virtual ObservableCollection<QuoteItem> QuoteItems { get; set; } = new();
        [EditorAlias(BaseEditorAliases.PdfViewerPropertyEditor)]
        public byte[] Brochure => Catalogs.Select(catalog => catalog.PDF).FirstOrDefault();
        string IBaseMapsMarker.Title => Name;
        double IBaseMapsMarker.Latitude => throw new NotImplementedException();
        double IBaseMapsMarker.Longitude => throw new NotImplementedException();
        [InverseProperty(nameof(OrderItem.Product))]
        [Aggregated]

        public virtual ObservableCollection<OrderItem> OrderItems { get; set; } = new();

        IEnumerable<Order> ISalesMapsMarker.Orders => OrderItems.Select(item => item.Order).Distinct();

        #region ILayoutViewItem
        string ILayoutViewItem.CardHeader => Name;
        string ILayoutViewItem.CardFooter => null;
        byte[] ILayoutViewItem.CardImage => PrimaryImage?.Data;
        IReadOnlyDictionary<string, string> ILayoutViewItem.CardInfoItems => new Dictionary<string, string> {
            { "COST", Cost.ToString("C") },
            { "SALE PRICE", SalePrice.ToString("C") }
        };
        #endregion
    }

    public enum ProductCategory {
        [ImageName(nameof(Automation))]
        Automation,
        [ImageName(nameof(Monitors))]
        Monitors,
        [ImageName(nameof(Projectors))]
        Projectors,
        [ImageName(nameof(Televisions))]
        Televisions,
        [ImageName(nameof(VideoPlayers))]
        VideoPlayers
    }
}
