using DevExpress.Persistent.Validation;

namespace OutlookInspiredDemo.Module.Attributes.Validation{
    public class EmailAddressAttribute()
        : RuleRegularExpressionAttribute(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
}
