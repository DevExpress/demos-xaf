using System.ComponentModel;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Demos;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;

namespace FeatureCenter.Module.Actions {
    [AutoCreatableObject]
    [ImageName(ActionsDemoStrings.ActionsInDetailViewImageName)]
    [System.ComponentModel.DisplayName(ActionsDemoStrings.ActionsInDetailViews)]
    [Hint(Hints.ActionsInDetailViewHint, ViewType.DetailView)]
    [DomainComponent]
    public class DetailViewActionsObjectRoot {
        private DetailViewActionsObject detailViewActionsObject = new DetailViewActionsObject();
        [EditorAlias(EditorAliases.DetailPropertyEditor)]
        public DetailViewActionsObject DetailViewActionsObject {
            get { return detailViewActionsObject; }
        }
    }
    [DomainComponent]
    public class DetailViewActionsObject : INotifyPropertyChanged {
        public DetailViewActionsObject() {
            name = "Object1";
        }
        private string name;
        private string log;
        public string Name {
            get { return name; }
            set { name = value; }
        }
        [VisibleInListView(false), VisibleInLookupListView(false), FieldSize(FieldSizeAttribute.Unlimited)]
        [ModelDefault("AllowEdit", "False")]
        public string Log {
            get { return log; }
            set {
                if(log != value) {
                    log = value;
                    OnPropertyChanged(nameof(Log));
                }
            }
        }
        #region INotifyPropertyChanged Members
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName) {
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
    }
}
