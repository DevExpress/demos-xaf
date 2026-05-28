using System;
using System.Collections.Generic;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.Base;
using DevExpress.Data.Filtering;
using System.ComponentModel;

namespace FeatureCenter.Module.StateMachine {

    public enum BillStatus { Active, InDispute, Overdue }

    [NavigationItem]
    [ImageName("BO_Invoice")]
    [DefaultProperty(nameof(Subject))]
    public class PaymentTask : Task {

        public override void AfterConstruction() {
            base.AfterConstruction();
            PaymentStatus = Session.FindObject<Status>(new BinaryOperator("Caption", "New"));
        }

        public PaymentTask(Session session)
            : base(session) {

        }
        public override string ToString() {
            return Subject;
        }
        public Status PaymentStatus {
            get { return GetPropertyValue<Status>(nameof(PaymentStatus)); }
            set { SetPropertyValue<Status>(nameof(PaymentStatus), value); }
        }
        public BillStatus BillStatus {
            get { return GetPropertyValue<BillStatus>(nameof(BillStatus)); }
            set { SetPropertyValue<BillStatus>(nameof(BillStatus), value); }
        }
        [Aggregated, ExpandObjectMembers(ExpandObjectMembers.Never)]
        [FileTypeFilter("AllFiles", 2, "*.*")]
        public FileData Bill {
            get { return GetPropertyValue<FileData>(nameof(Bill)); }
            set { SetPropertyValue<FileData>(nameof(Bill), value); }
        }
    }
}
