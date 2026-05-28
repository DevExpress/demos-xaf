using System;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

namespace MainDemo.Module.BusinessObjects;

public class PhoneType : BaseObject {
    public PhoneType(Session session) : base(session) { }
    private string typeName;
    public string TypeName {
        get { return typeName; }
        set { SetPropertyValue(nameof(TypeName), ref typeName, value); }
    }
}
