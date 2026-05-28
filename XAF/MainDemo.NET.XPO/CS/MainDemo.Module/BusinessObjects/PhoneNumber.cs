using System;
using System.ComponentModel;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

namespace MainDemo.Module.BusinessObjects;

[DefaultProperty(nameof(Number))]
public class PhoneNumber : BaseObject {
    private Party party = null;
    private string phoneNumber;
    private string phoneType;
    public PhoneNumber(Session session) : base(session) { }
    public override string ToString() {
        return Number;
    }
    [Persistent]
    public string Number {
        get { return phoneNumber; }
        set { SetPropertyValue(nameof(Number), ref phoneNumber, value); }
    }
    [Association("Party-PhoneNumbers")]
    public Party Party {
        get { return party; }
        set { SetPropertyValue(nameof(Party), ref party, value); }
    }
    public string PhoneType {
        get { return phoneType; }
        set { SetPropertyValue(nameof(PhoneType), ref phoneType, value); }
    }
}
