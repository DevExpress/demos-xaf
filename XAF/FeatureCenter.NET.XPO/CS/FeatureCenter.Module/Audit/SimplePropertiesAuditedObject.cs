using System;
using System.Collections.Generic;
using System.Text;
using DevExpress.Persistent.Base;
using DevExpress.Xpo;
using System.Drawing;
using DevExpress.Xpo.Metadata;
using FeatureCenter.Module.PropertyEditors;
using DevExpress.ExpressApp.Demos;

namespace FeatureCenter.Module.Audit {
    public class ReferencedAuditedObject : NamedBaseObject {
        public ReferencedAuditedObject(Session session) : base(session) {
        }
        public ReferencedAuditedObject(Session session, string name) : base(session) {
            this.Name = name;
        }
    }

	[NavigationItem(Captions.AuditGroup), System.ComponentModel.DisplayName(Captions.Audit_SimplePropertiesAudit)]
    [Hint(Hints.AuditSimpleProperties)]
    [ImageName("Audit.Demo_Simple_Properties_Audit")]
    public class SimplePropertiesAuditedObject : BaseAuditedObject {
        private int integerProperty;
        private decimal decimalProperty;
        private double doubleProperty;
        private bool booleanProperty;
        private string stringProperty;
        private DateTime dateTimeProperty;
        private SampleEnum enumProperty;
        private ReferencedAuditedObject objectProperty;
        public SimplePropertiesAuditedObject(Session session)
            : base(session) {
        }
        public int IntegerProperty {
            get { return integerProperty; }
            set { SetPropertyValue(nameof(IntegerProperty), ref integerProperty, value); }
        }
        public double DoubleProperty {
            get { return doubleProperty; }
            set { SetPropertyValue(nameof(DoubleProperty), ref doubleProperty, value); }
        }
        public decimal DecimalProperty {
            get { return decimalProperty; }
            set { SetPropertyValue(nameof(DecimalProperty), ref decimalProperty, value); }
        }
        public bool BooleanProperty {
            get { return booleanProperty; }
            set { SetPropertyValue(nameof(BooleanProperty), ref booleanProperty, value); }
        }
        public string StringProperty {
            get { return stringProperty; }
            set { SetPropertyValue(nameof(StringProperty), ref stringProperty, value); }
        }
        public DateTime DateTimeProperty {
            get { return dateTimeProperty; }
            set { SetPropertyValue(nameof(DateTimeProperty), ref dateTimeProperty, value); }
        }
        public SampleEnum EnumProperty {
            get { return enumProperty; }
            set { SetPropertyValue(nameof(EnumProperty), ref enumProperty, value); }
        }
        [ImageEditor()]
        [VisibleInListViewAttribute(true)]
        public byte[] ImageProperty {
            get { return GetPropertyValue<byte[]>(nameof(ImageProperty)); }
            set { SetPropertyValue<byte[]>(nameof(ImageProperty), value); }
        }
        public ReferencedAuditedObject ObjectProperty {
            get { return objectProperty; }
            set { SetPropertyValue(nameof(ObjectProperty), ref objectProperty, value); }
        }
    }
}
