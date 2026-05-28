using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.SystemModule;

namespace FeatureCenter.Module.NonPersistentObjects {
    public class NonPersistentObjectActivatorController : WindowController {
        ShowNavigationItemController showNavigationItemController;
        public NonPersistentObjectActivatorController() {
            TargetWindowType = WindowType.Main;
        }
        protected override void OnActivated() {
            base.OnActivated();
            showNavigationItemController = Frame.GetController<ShowNavigationItemController>();
            if(showNavigationItemController != null) {
                showNavigationItemController.CustomShowNavigationItem += ShowNavigationItemController_CustomShowNavigationItem;
            }
        }
        protected override void OnDeactivated() {
            if(showNavigationItemController != null) {
                showNavigationItemController.CustomShowNavigationItem -= ShowNavigationItemController_CustomShowNavigationItem;
            }
            base.OnDeactivated();
        }
        private void ShowNavigationItemController_CustomShowNavigationItem(object sender, CustomShowNavigationItemEventArgs e) {
            var args = e.ActionArguments;
            var shortcut = args.SelectedChoiceActionItem.Data as ViewShortcut;
            if(shortcut != null) {
                var model = Application.FindModelView(shortcut.ViewId);
                if(model is IModelDetailView && string.IsNullOrEmpty(shortcut.ObjectKey)) {
                    var objectType = ((IModelDetailView)model).ModelClass.TypeInfo.Type;
                    if(typeof(BaseNonPersistentClass).IsAssignableFrom(objectType)) {
                        var objectSpace = Application.CreateObjectSpace(objectType);
                        var obj = objectSpace.CreateObject(objectType);
                        var detailView = Application.CreateDetailView(objectSpace, shortcut.ViewId, true, obj);
                        detailView.ViewEditMode = DevExpress.ExpressApp.Editors.ViewEditMode.Edit;
                        args.ShowViewParameters.CreatedView = detailView;
                        args.ShowViewParameters.TargetWindow = TargetWindow.Current;
                        e.Handled = true;
                    }
                }
            }
        }
    }

    public interface IObjectMap {
        object GetObject(object obj);
        void AcceptObject(object obj);
    }

    public class GlobalObjectStorage : IObjectMap {
        private List<BaseNonPersistentClass> objects = new List<BaseNonPersistentClass>();
        public IEnumerable<BaseNonPersistentClass> Objects { get { return objects.AsReadOnly(); } }
        public void Add(BaseNonPersistentClass obj) {
            objects.Add(obj);
        }
        public BaseNonPersistentClass FindObject(int key) {
            foreach(BaseNonPersistentClass obj in objects) {
                if(obj.ID == key) {
                    return obj;
                }
            }
            return null;
        }
        public void SaveObject(BaseNonPersistentClass obj) {
            BaseNonPersistentClass found = FindObject(obj.ID);
            if(found != null) {
                objects.Remove(found);
            }
            objects.Add(obj.Clone(this));
        }
        public void DeleteObject(BaseNonPersistentClass obj) {
            BaseNonPersistentClass found = FindObject(obj.ID);
            if(found != null) {
                objects.Remove(found);
            }
        }
        object IObjectMap.GetObject(object obj) {
            BaseNonPersistentClass keyobj = obj as BaseNonPersistentClass;
            if(keyobj != null) {
                return FindObject(keyobj.ID);
            }
            else {
                return obj;
            }
        }
        void IObjectMap.AcceptObject(object obj) {
        }
    }

    public class NonPersistentObjectSpaceExtender : IObjectMap {
        private NonPersistentObjectSpace objectSpace;
        private GlobalObjectStorage globalObjects;
        private Dictionary<int, BaseNonPersistentClass> localObjects;

        object IObjectMap.GetObject(object obj) {
            return objectSpace.GetObject(obj);
        }
        void IObjectMap.AcceptObject(object obj) {
            BaseNonPersistentClass keyobj = obj as BaseNonPersistentClass;
            if(keyobj != null) {
                localObjects.Add(keyobj.ID, keyobj);
            }
        }
        private BaseNonPersistentClass GetObject(BaseNonPersistentClass obj) {
            if(!objectSpace.IsNewObject(obj)) {
                return GetObjectByKey(obj.ID);
            }
            else {
                return obj;
            }
        }
        private BaseNonPersistentClass GetObjectByKey(int key) {
            BaseNonPersistentClass obj;
            if(!localObjects.TryGetValue(key, out obj)) {
                obj = LoadObject(key);
            }
            return obj;
        }
        private BaseNonPersistentClass LoadObject(int key) {
            BaseNonPersistentClass obj = globalObjects.FindObject(key);
            if(obj != null) {
                BaseNonPersistentClass clone = (BaseNonPersistentClass)obj.Clone(this);
                clone.ObjectSpace = objectSpace;
                return clone;
            }
            return null;
        }
        private void ObjectSpace_ObjectsGetting(Object sender, ObjectsGettingEventArgs e) {
            if(typeof(BaseNonPersistentClass).IsAssignableFrom(e.ObjectType)) {
                BindingList<BaseNonPersistentClass> objects = new BindingList<BaseNonPersistentClass>();
                objects.AllowNew = true;
                objects.AllowEdit = true;
                objects.AllowRemove = true;
                foreach(BaseNonPersistentClass obj in globalObjects.Objects) {
                    if(e.ObjectType.IsAssignableFrom(obj.GetType())) {
                        objects.Add(GetObject(obj));
                    }
                }
                e.Objects = objects;
            }
        }
        private void ObjectSpace_ObjectByKeyGetting(Object sender, ObjectByKeyGettingEventArgs e) {
            if(typeof(BaseNonPersistentClass).IsAssignableFrom(e.ObjectType) && e.Key is Int32) {
                e.Object = GetObjectByKey((Int32)e.Key);
            }
        }
        private void ObjectSpace_ObjectGetting(object sender, ObjectGettingEventArgs e) {
            BaseNonPersistentClass obj = e.SourceObject as BaseNonPersistentClass;
            if(obj != null) {
                e.TargetObject = GetObject(obj);
            }
        }
        private void ObjectSpace_Committing(Object sender, CancelEventArgs e) {
            NonPersistentObjectSpace objectSpace = (NonPersistentObjectSpace)sender;
            foreach(Object obj in objectSpace.ModifiedObjects) {
                BaseNonPersistentClass baseobj = obj as BaseNonPersistentClass;
                if(baseobj != null) {
                    if(objectSpace.IsDeletedObject(baseobj)) {
                        globalObjects.DeleteObject(baseobj);
                    }
                    else {
                        globalObjects.SaveObject(baseobj);
                    }
                }
            }
        }
        private void ObjectSpace_Reloaded(object sender, EventArgs e) {
            localObjects.Clear();
        }
        private void ObjectSpace_Disposed(object sender, EventArgs e) {
            NonPersistentObjectSpace objectSpace = sender as NonPersistentObjectSpace;
            objectSpace.ObjectsGetting -= ObjectSpace_ObjectsGetting;
            objectSpace.ObjectByKeyGetting -= ObjectSpace_ObjectByKeyGetting;
            objectSpace.ObjectGetting -= ObjectSpace_ObjectGetting;
            objectSpace.Committing -= ObjectSpace_Committing;
            objectSpace.Reloaded -= ObjectSpace_Reloaded;
        }
        public NonPersistentObjectSpaceExtender(NonPersistentObjectSpace objectSpace, GlobalObjectStorage globalObjects) {
            this.objectSpace = objectSpace;
            this.globalObjects = globalObjects;
            this.localObjects = new Dictionary<int, BaseNonPersistentClass>();
            if(objectSpace != null) {
                objectSpace.Committing += ObjectSpace_Committing;
                objectSpace.ObjectsGetting += ObjectSpace_ObjectsGetting;
                objectSpace.ObjectByKeyGetting += ObjectSpace_ObjectByKeyGetting;
                objectSpace.ObjectGetting += ObjectSpace_ObjectGetting;
                objectSpace.Reloaded += ObjectSpace_Reloaded;
                objectSpace.Disposed += ObjectSpace_Disposed;
            }
        }
    }
}
