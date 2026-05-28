using DevExpress.ExpressApp;
using DevExpress.Persistent.Base;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using FeatureCenter.Module.Actions;
using System;
using System.ComponentModel;
using System.Drawing;

namespace FeatureCenter.Module.Northwind {
    [Persistent("Customers")]
	[DefaultProperty(nameof(Customer.CompanyName))]
    [VisibleInDashboards(true)]
    public class Customer : XPLiteObject {
		private string customerID;
		private string companyName;
		private string contactTitle;
		private string contactName;
		private string country;
		private string city;

		public Customer(Session session) : base(session) { }

		[Key(false), Browsable(false), MemberDesignTimeVisibility(false)]
		public string CustomerID {
			get { return customerID; }
			set { SetPropertyValue(nameof(CustomerID), ref customerID, value); }
		}
		public string CompanyName {
			get { return companyName; }
			set { SetPropertyValue(nameof(CompanyName), ref companyName, value); }
		}
		public string ContactTitle {
			get { return contactTitle; }
			set { SetPropertyValue(nameof(ContactTitle), ref contactTitle, value); }
		}
		public string ContactName {
			get { return contactName; }
			set { SetPropertyValue(nameof(ContactName), ref contactName, value); }
		}
		public string Country {
			get { return country; }
			set { SetPropertyValue(nameof(Country), ref country, value); }
		}
		public string City {
			get { return city; }
			set { SetPropertyValue(nameof(City), ref city, value); }
		}
		[Association("CustomerOrders")]
		public XPCollection<Order> Orders {
			get {
				return GetCollection<Order>(nameof(Orders));
			}
		}

        public override string ToString() {
            return CompanyName;
        }
	}
	[Persistent("Orders")]
	[VisibleInDashboards(true)]
	public class Order : XPLiteObject {
		private int orderID;
		private Customer customer;
        private NorthwindEmployee employee;
		private DateTime orderDate;
		private DateTime? shippedDate;
		private DateTime? requiredDate;
		private decimal freight;

		public Order(Session session) : base(session) { }

		[Key(true), Browsable(false), MemberDesignTimeVisibility(false)]
		public int OrderID {
			get { return orderID; }
			set { SetPropertyValue(nameof(OrderID), ref orderID, value); }
		}
		[Persistent("CustomerID"), Association("CustomerOrders")]
		public Customer Customer {
			get { return customer; }
			set { SetPropertyValue(nameof(Customer), ref customer, value); }
		}
		[Persistent("EmployeeID"), Association("EmployeeOrders")]
        public NorthwindEmployee Employee {
			get { return employee; }
			set { SetPropertyValue(nameof(Employee), ref employee, value); }
		}
		public DateTime OrderDate {
			get { return orderDate; }
			set { SetPropertyValue(nameof(OrderDate), ref orderDate, value); }
		}
		public DateTime? ShippedDate {
			get { return shippedDate; }
			set { SetPropertyValue(nameof(ShippedDate), ref shippedDate, value); }
		}
		public DateTime? RequiredDate {
			get { return requiredDate; }
			set { SetPropertyValue(nameof(RequiredDate), ref requiredDate, value); }
		}
		public decimal Freight {
			get { return freight; }
			set { SetPropertyValue(nameof(Freight), ref freight, value); }
		}

	}
	[Persistent("Employees")]
	[DefaultProperty(nameof(NorthwindEmployee.FullName))]
	[VisibleInDashboards(true)]
    public class NorthwindEmployee : XPLiteObject {
		private int employeeID;
		private string firstName;
		private string lastName;
        private byte[] photo;

		public NorthwindEmployee(Session session) : base(session) { }

		[Key(true), Browsable(false), MemberDesignTimeVisibility(false)]
		public int EmployeeID {
			get { return employeeID; }
			set { SetPropertyValue(nameof(EmployeeID), ref employeeID, value); }
		}
		public string FirstName {
			get { return firstName; }
			set { SetPropertyValue(nameof(FirstName), ref firstName, value); }
		}
		public string LastName {
			get { return lastName; }
			set { SetPropertyValue(nameof(LastName), ref lastName, value); }
		}
        [ImageEditor()]
        public byte[] Photo {
            get {
                return photo;
            }
            set {
                SetPropertyValue(nameof(Photo), ref photo, value);
            }
        }
		[PersistentAlias("FirstName + ' ' + LastName")]
		public string FullName {
			get { return FirstName + " " + LastName; }
		}
        [Association("EmployeeOrders")]
		public XPCollection<Order> Orders {
			get {
				return GetCollection<Order>(nameof(Orders));
			}
		}

        public override string ToString() {
            return FullName;
        }
	}

    public class DisableControllersForNorthwindObjects : DisableControllersByConditionViewController {
        protected override string DisableReason { get { return "IsNorthwindObject"; } }
        protected override bool GetIsDisabled() {
            return (View is ObjectView) && (
                ((ObjectView)View).ObjectTypeInfo.Type.IsAssignableFrom(typeof(Order))
                || ((ObjectView)View).ObjectTypeInfo.Type.IsAssignableFrom(typeof(NorthwindEmployee))
                || ((ObjectView)View).ObjectTypeInfo.Type.IsAssignableFrom(typeof(Customer))
                );
        }
    }
}
