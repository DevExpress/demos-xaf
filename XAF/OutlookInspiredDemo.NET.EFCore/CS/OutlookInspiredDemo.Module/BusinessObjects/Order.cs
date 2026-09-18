using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Utils;
using DevExpress.Persistent.Base;
using OutlookInspiredDemo.Module.Attributes;
using OutlookInspiredDemo.Module.Features;
using OutlookInspiredDemo.Module.Features.CloneView;
using OutlookInspiredDemo.Module.Features.Maps;
using BaseEditorAliases = DevExpress.ExpressApp.Editors.EditorAliases;

namespace OutlookInspiredDemo.Module.BusinessObjects {
    [XafDefaultProperty(nameof(InvoiceNumber))]
    [CloneView(CloneViewType.DetailView, ChildDetailView)]
    [CloneView(CloneViewType.DetailView, MapsDetailView)]
    [CloneView(CloneViewType.DetailView, InvoiceDetailView)]
    [CloneView(CloneViewType.ListView, ListViewDetail)]
    [ImageName("BO_Order")]
    [VisibleInReports(true)]
    public class Order : OutlookInspiredBaseObject, IViewFilter, IRouteMapsMarker {
        public const string MapsDetailView = "Order_DetailView_Maps";
        public const string InvoiceDetailView = "Order_Invoice_DetailView";
        public const string ChildDetailView = "Order_DetailView_Child";
        public const string ListViewDetail = "Order_ListView_Detail";

        [XafDisplayName("Invoice #")]
        [FontSizeDelta(4)]
        [MaxLength(100)]
        public virtual string InvoiceNumber { get; set; }

        public virtual Customer Customer { get; set; }
        public virtual CustomerStore Store { get; set; }
        [MaxLength(100)]
        public virtual string PONumber { get; set; }
        public virtual Employee Employee { get; set; }
        public virtual DateTime OrderDate { get; set; }
        [Column(TypeName = CurrencyType)]
        public virtual decimal SaleAmount { get; set; }
        [Column(TypeName = CurrencyType)]
        public virtual decimal ShippingAmount { get; set; }
        [Column(TypeName = CurrencyType)]
        public virtual decimal TotalAmount { get; set; }

        [Browsable(false)]
        public virtual int Year => OrderDate.Year;
        public virtual DateTime? ShipDate { get; set; }
        public virtual OrderShipMethod ShipMethod { get; set; }
        [EditorAlias(EditorAliases.DxHtmlPropertyEditor)]
        public virtual string OrderTerms { get; set; }
        [Aggregated]
        public virtual ObservableCollection<OrderItem> OrderItems { get; set; } = new();
        public virtual ShipmentCourier ShipmentCourier { get; set; }
        [EditorAlias(EditorAliases.EnumImageOnlyEditor)]
        public virtual ShipmentStatus ShipmentStatus { get; set; }

        [HideInUI(HideInUI.ListView | HideInUI.ListViewColumn | HideInUI.DetailView | HideInUI.FilterEditor)]
        [XafDisplayName(nameof(ShipmentStatus))]
        [ImageEditor(ListViewImageEditorMode = ImageEditorMode.PictureEdit,
            DetailViewImageEditorMode = ImageEditorMode.PictureEdit, ImageSizeMode = ImageSizeMode.Zoom)]
        public virtual byte[] ShipmentStatusImage => ImageLoader.Instance.GetEnumValueImageInfo(@ShipmentStatus).ImageBytes;

        [EditorAlias(BaseEditorAliases.PdfViewerPropertyEditor)]
        [HideInUI(HideInUI.DetailView)]
        [NotMapped]
        public virtual byte[] ShipmentDetail { get; set; } = [];

        [EditorAlias(BaseEditorAliases.PdfViewerPropertyEditor)]
        // [HideInUI(HideInUI.DetailView)]
        [VisibleInDetailView(false)]
        [NotMapped]
        public virtual byte[] InvoiceDocument { get; set; }
        [EditorAlias(EditorAliases.DxHtmlPropertyEditor)]
        public virtual string Comments { get; set; }
        [Column(TypeName = CurrencyType)]
        public virtual decimal RefundTotal { get; set; }
        [Column(TypeName = CurrencyType)]
        public virtual decimal PaymentTotal { get; set; }

        [HideInUI(HideInUI.ListView)]
        [PersistentAlias("[<TaxRate>][State = ^.Customer.BillingAddressState].Single(Rate) * TotalAmount")]
        public decimal Tax => EvaluateAlias<decimal>();

        [PersistentAlias(@"Iif(PaymentTotal = 0 AND RefundTotal = 0, ##Enum#OutlookInspiredDemo.Module.BusinessObjects.PaymentStatus,Unpaid#, 
            Iif(RefundTotal = TotalAmount, ##Enum#OutlookInspiredDemo.Module.BusinessObjects.PaymentStatus,RefundInFull#, 
                Iif(PaymentTotal = TotalAmount, ##Enum#OutlookInspiredDemo.Module.BusinessObjects.PaymentStatus,PaidInFull#, 
                    ##Enum#OutlookInspiredDemo.Module.BusinessObjects.PaymentStatus,Other#
                )
            )
        )")]
        public PaymentStatus PaymentStatus => EvaluateAlias<PaymentStatus>();

        [HideInUI(HideInUI.ListView | HideInUI.ListViewColumn | HideInUI.DetailView | HideInUI.FilterEditor)]
        [XafDisplayName(nameof(PaymentStatus))]
        [ImageEditor(ListViewImageEditorMode = ImageEditorMode.PictureEdit,
            DetailViewImageEditorMode = ImageEditorMode.PictureEdit, ImageSizeMode = ImageSizeMode.Zoom)]
        public byte[] PaymentStatusImage => ImageLoader.Instance.GetEnumValueImageInfo(PaymentStatus).ImageBytes;

        public double ActualWeight
            => OrderItems == null ? 0 : OrderItems.Where(item => item.Product != null)
                    .Sum(item => item.Product.Weight * item.ProductUnits);

        [EditorAlias(EditorAliases.MapHomeOfficePropertyEditor)]
        public Location Location => new() { Latitude = ((IBaseMapsMarker)this).Latitude, Longitude = ((IBaseMapsMarker)this).Longitude };
        string IBaseMapsMarker.Title => Store?.Customer.Name;

        double IBaseMapsMarker.Latitude => Store?.Latitude ?? 0;

        double IBaseMapsMarker.Longitude => Store?.Longitude ?? 0;
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum OrderShipMethod {
        Ground, Air
    }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ShipmentCourier {
        None, FedEx, UPS, DHL
    }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ShipmentStatus {
        [ImageName("ShipmentAwaiting")]
        Awaiting,
        [ImageName("ShipmentTransit")]
        Transit,
        [ImageName("ShipmentReceived")]
        Received
    }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum PaymentStatus {
        [ImageName("PaymentUnPaid")]
        Unpaid,
        [ImageName("PaymentPaid")]
        PaidInFull,
        [ImageName("PaymentRefund")]
        RefundInFull,
        Other
    }
}
