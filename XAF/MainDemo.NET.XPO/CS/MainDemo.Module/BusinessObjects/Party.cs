using System;
using System.ComponentModel;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

namespace MainDemo.Module.BusinessObjects;

[MapInheritance(MapInheritanceType.OwnTable)]
[DefaultProperty(nameof(DisplayName))]
public abstract class Party : BaseObject {
    private MediaDataObject photo;
    private Address address1;
    private Address address2;
    protected Party(Session session) : base(session) { }
    public override string ToString() {
        return DisplayName;
    }
    [Aggregated, ExpandObjectMembers(ExpandObjectMembers.Never)]
    [ImageEditor]
    public MediaDataObject Photo {
        get { return photo; }
        set { SetPropertyValue(nameof(Photo), ref photo, value); }
    }
    [Aggregated, ExpandObjectMembers(ExpandObjectMembers.Never)]
    public Address Address1 {
        get { return address1; }
        set { SetPropertyValue(nameof(Address1), ref address1, value); }
    }
    [Aggregated, ExpandObjectMembers(ExpandObjectMembers.Never)]
    public Address Address2 {
        get { return address2; }
        set { SetPropertyValue(nameof(Address2), ref address2, value); }
    }
    [ObjectValidatorIgnoreIssue(typeof(ObjectValidatorDefaultPropertyIsVirtual), typeof(ObjectValidatorDefaultPropertyIsNonPersistentNorAliased))]
    public string DisplayName {
        get { return GetDisplayName(); }
    }
    [Aggregated, Association("Party-PhoneNumbers")]
    public XPCollection<PhoneNumber> PhoneNumbers {
        get { return GetCollection<PhoneNumber>(nameof(PhoneNumbers)); }
    }

    protected abstract string GetDisplayName();
}
