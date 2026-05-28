using DevExpress.Persistent.Validation;

namespace OutlookInspiredDemo.Module.Attributes.Validation{
    public class UrlAttribute()
        : RuleRegularExpressionAttribute("^(http(s)?://)?([\\w-]+\\.)+[\\w-]+(/[\\w- ;,./?%&=]*)?$");
}
