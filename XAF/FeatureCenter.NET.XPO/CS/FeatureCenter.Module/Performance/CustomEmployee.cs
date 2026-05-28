using DevExpress.ExpressApp;
using DevExpress.Xpo;
using FeatureCenter.Module.StateMachine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using DevExpress.Persistent.Base;

namespace FeatureCenter.Module.Performance {
    public class CustomEmployee : Employee {
        public CustomEmployee(Session session)
            : base(session) {
        }
        protected override void OnLoaded() {
            if(IsSleepOnLoad) {
                Thread.Sleep(2000);
            }
            base.OnLoaded();
        }
        private void timer_Tick(object sender, EventArgs e) {
        }
        public static bool IsSleepOnLoad {
            get;
            set;
        }
    }
}
