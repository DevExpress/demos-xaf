using DevExpress.Persistent.Validation;

namespace OutlookInspiredDemo.Module.Attributes.Validation{
    public class ZipCodeAttribute:RuleRegularExpressionAttribute{
        public ZipCodeAttribute() : base(@"^[0-9][0-9][0-9][0-9][0-9]$") => CustomMessageTemplate = "Not a valid ZIP code.";
    }
}
