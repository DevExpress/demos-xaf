using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Validation;

namespace OutlookInspiredDemo.Module.BusinessObjects {
    [DefaultProperty(nameof(State))]
    public class TaxRate : OutlookInspiredBaseObject {

        [RuleUniqueValue("", DefaultContexts.Save)]
        public virtual StateEnum State { get; set; }

        [ModelDefault("DisplayFormat", "{0:F2}")]
        [ModelDefault("EditMask", "F2")]
        [Column(TypeName = CurrencyType)]
        public virtual decimal Rate { get; set; }
    }
}
