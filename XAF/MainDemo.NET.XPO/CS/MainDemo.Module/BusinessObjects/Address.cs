using System;
using System.ComponentModel;
using DevExpress.ExpressApp.Xpo;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

namespace MainDemo.Module.BusinessObjects;

[DefaultProperty(nameof(FullAddress))]
[CalculatedPersistentAlias(nameof(FullAddress), nameof(FullAddressPersistentAlias))]
public class Address : BaseObject {
    private const string defaultFullAddressFormat = "{Country.Name}; {StateProvince}; {City}; {Street}; {ZipPostal}";
    private const string defaultfullAddressPersistentAlias = "concat(Country.Name,' ', StateProvince, ' ', City, ' ', Street, ' ', ZipPostal)";
    private static string fullAddressFormat;
    private string street;
    private string city;
    private string stateProvince;
    private string zipPostal;
    private Country country;
    static Address() {
        fullAddressFormat = defaultFullAddressFormat;
    }
    public Address(Session session) : base(session) { }

    private static string fullAddressPersistentAlias = defaultfullAddressPersistentAlias;
    public static string FullAddressPersistentAlias {
        get { return fullAddressPersistentAlias; }
    }

    public static void SetFullAddressFormat(string format, string persistentAlias) {
        fullAddressFormat = format;
        fullAddressPersistentAlias = persistentAlias;
    }

    public string Street {
        get { return street; }
        set { SetPropertyValue(nameof(Street), ref street, value); }
    }
    public string City {
        get { return city; }
        set { SetPropertyValue(nameof(City), ref city, value); }
    }
    public string StateProvince {
        get { return stateProvince; }
        set { SetPropertyValue(nameof(StateProvince), ref stateProvince, value); }
    }
    public string ZipPostal {
        get { return zipPostal; }
        set { SetPropertyValue(nameof(ZipPostal), ref zipPostal, value); }
    }
    public Country Country {
        get { return country; }
        set { SetPropertyValue(nameof(Country), ref country, value); }
    }
    public string FullAddress {
        get { return GetFullAddress(); }
    }

    protected virtual string GetFullAddress() {
        return ObjectFormatter.Format(fullAddressFormat, this, EmptyEntriesMode.RemoveDelimiterWhenEntryIsEmpty);
    }
}
