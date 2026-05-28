using System;
using System.ComponentModel;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

namespace MainDemo.Module.BusinessObjects;

[DefaultProperty(nameof(Name))]
public class Country : BaseObject {
    private string name;
    private string phoneCode;
    public Country(Session session) : base(session) { }
    public override string ToString() {
        return Name;
    }
    public string Name {
        get { return name; }
        set { SetPropertyValue(nameof(Name), ref name, value); }
    }
    public string PhoneCode {
        get { return phoneCode; }
        set { SetPropertyValue(nameof(PhoneCode), ref phoneCode, value); }
    }
}
