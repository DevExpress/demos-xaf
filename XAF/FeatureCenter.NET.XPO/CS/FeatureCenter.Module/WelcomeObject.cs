using System;
using System.Collections.Generic;
using System.Text;
using DevExpress.Xpo;
using System.Drawing;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.SystemModule;
using DevExpress.Persistent.Base;
using DevExpress.ExpressApp.Utils;
using DevExpress.ExpressApp.Editors;

namespace FeatureCenter.Module {
    [System.ComponentModel.DisplayName(Captions.Welcome)]
    [AutoCreatableObject(ViewEditMode = ViewEditMode.View)]
    [ImageName("Demo_Welcome")]
    public class WelcomeObject {
        private static WelcomeObject instance;
        protected WelcomeObject() : base() { }
        public static WelcomeObject Instance {
            get {
                if(instance == null) {
                    instance = new WelcomeObject();
                }
                return instance;
            }
        }
    }

    public class WelcomeDisableObjectSpaceActionsController : ViewController<DetailView> {
        private const string InactiveForWelcomeObject = "Inactive for WelcomeObject";
        public WelcomeDisableObjectSpaceActionsController() { }
        private void SetActive<TController>(bool value) where TController : Controller {
            TController controller = Frame.GetController<TController>();
            if(controller != null) {
                controller.Active[InactiveForWelcomeObject] = value;
            }
        }
        protected override void OnActivated() {
            base.OnActivated();
            bool enabled = (View.ObjectTypeInfo.Type != typeof(WelcomeObject));
            SetActive<RefreshController>(enabled);
            SetActive<RecordsNavigationController>(enabled);
            SetActive<ModificationsController>(enabled);
        }
        private void RemoveActive<TController>() where TController : Controller {
            TController controller = Frame.GetController<TController>();
            if(controller != null) {
                controller.Active.RemoveItem(InactiveForWelcomeObject);
            }
        }
        protected override void OnDeactivated() {
            RemoveActive<RefreshController>();
            RemoveActive<RecordsNavigationController>();
            RemoveActive<ModificationsController>();
            base.OnDeactivated();
        }
    }
}
