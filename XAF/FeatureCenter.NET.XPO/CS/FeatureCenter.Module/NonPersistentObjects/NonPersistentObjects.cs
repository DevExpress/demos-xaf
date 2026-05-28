using System;
using System.ComponentModel;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Data;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Demos;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using FeatureCenter.Module.Reports;

namespace FeatureCenter.Module.NonPersistentObjects {

    [DomainComponent]
    [Hint(Hints.NonPersistentObjectsListHint)]
    public abstract class BaseNonPersistentClass : INotifyPropertyChanged, IObjectSpaceLink {
        protected static int idCounter = 4;
        private Int32 id;
        private IObjectSpace objectSpace;
        private String name;

        protected virtual void RaisePropertyChanged(String propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public BaseNonPersistentClass(Int32 id, String name)
            : base() {
            this.id = id;
            this.name = name;
        }
        public BaseNonPersistentClass() : this(idCounter++, "") { }
        [Key]
        [Browsable(false)]
        public Int32 ID {
            get { return id; }
        }
        public String Name {
            get { return name; }
            set {
                if(name != value) {
                    name = value;
                    RaisePropertyChanged(nameof(Name));
                }
            }
        }
        public virtual BaseNonPersistentClass Clone(IObjectMap map) {
            var clone = (BaseNonPersistentClass)Activator.CreateInstance(this.GetType(), this.ID, this.Name);
            map.AcceptObject(clone);
            return clone;
        }
        // IObjectSpaceLink
        [Browsable(false)]
        public IObjectSpace ObjectSpace {
            get { return objectSpace; }
            set { objectSpace = value; }
        }
        // INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
    }

    [DomainComponent]
    [NavigationItem(false)]
    [ImageName("NonPersistentObjects.Non-persistent_object")]
    public class SimpleNonPersistentClass : BaseNonPersistentClass {
        public SimpleNonPersistentClass(Int32 id, String name)
            : base(id, name) {
        }
        public SimpleNonPersistentClass()
            : base() {
        }
    }

    [DomainComponent]
    [NavigationItem(false)]
    [ImageName("NonPersistentObjects.Non-persistent_object_with_non-persistent_collection")]
    [Hint(Hints.NonPersistentWithCollectionHint, ViewType.DetailView)]
    public class NonPersistentClassWithNonPersistentCollection : BaseNonPersistentClass {
        private BindingList<NonPersistentClassWithPersistentProperty> nonPersistentObjectsCollection;
        public NonPersistentClassWithNonPersistentCollection(Int32 id, String name)
            : base(id, name) {
        }
        public NonPersistentClassWithNonPersistentCollection()
            : base() {
        }
        [ModelDefault("Caption", "Non-Persistent Objects Collection")]
        public BindingList<NonPersistentClassWithPersistentProperty> NonPersistentObjectsCollection {
            get {
                if(nonPersistentObjectsCollection == null) {
                    nonPersistentObjectsCollection = new BindingList<NonPersistentClassWithPersistentProperty>();
                }
                return nonPersistentObjectsCollection;
            }
        }
        public void AddNonPersistentClassWithPersistentProperty(NonPersistentClassWithPersistentProperty nonPersistentClass) {
            nonPersistentClass.ReferencedNonPersistentObject = this;
        }
        public override BaseNonPersistentClass Clone(IObjectMap map) {
            var obj = (NonPersistentClassWithNonPersistentCollection)base.Clone(map);
            if(nonPersistentObjectsCollection != null) {
                foreach(var item in nonPersistentObjectsCollection) {
                    obj.NonPersistentObjectsCollection.Add((NonPersistentClassWithPersistentProperty)map.GetObject(item));
                }
            }
            return obj;
        }
    }

    [NavigationItem(false)]
    [Hint(Hints.NonPersistentWithPersistentPropertytHint, ViewType.DetailView)]
    [ImageName("NonPersistentObjects.Non-persistent_object")]
    [DomainComponent]
    public class NonPersistentClassWithPersistentProperty : BaseNonPersistentClass {
        private NonPersistentClassWithNonPersistentCollection referencedNonPersistentObject;
        private ContactForReport persistentOwner;

        public NonPersistentClassWithPersistentProperty(Int32 id, String name)
            : base(id, name) {
        }
        public NonPersistentClassWithPersistentProperty()
            : base() {
        }
        [VisibleInListView(false)]
        [ModelDefault("Caption", "Referenced Non-Persistent Object")]
        public NonPersistentClassWithNonPersistentCollection ReferencedNonPersistentObject {
            get { return referencedNonPersistentObject; }
            set {
                if(referencedNonPersistentObject != value) {
                    if(referencedNonPersistentObject != null) {
                        referencedNonPersistentObject.NonPersistentObjectsCollection.Remove(this);
                        ObjectSpace?.SetModified(referencedNonPersistentObject);
                    }
                    referencedNonPersistentObject = value;
                    if(referencedNonPersistentObject != null) {
                        if(!referencedNonPersistentObject.NonPersistentObjectsCollection.Contains(this)) {
                            referencedNonPersistentObject.NonPersistentObjectsCollection.Add(this);
                            ObjectSpace?.SetModified(referencedNonPersistentObject);
                        }
                    }
                    RaisePropertyChanged(nameof(ReferencedNonPersistentObject));
                }
            }
        }
        public ContactForReport PersistentOwner {
            get { return persistentOwner; }
            set {
                if(persistentOwner != value) {
                    persistentOwner = value;
                    RaisePropertyChanged(nameof(PersistentOwner));
                }
            }
        }
        [ModelDefault("AllowEdit", "False")]
        public System.Collections.Generic.IList<ContactForReport> PersistentObjectsCollection {
            get {
                return ((ObjectSpace != null) && !ObjectSpace.IsDisposed) ? ObjectSpace.GetObjects<ContactForReport>(/* some critria if need */) : null;
            }
        }
        public override BaseNonPersistentClass Clone(IObjectMap map) {
            var obj = (NonPersistentClassWithPersistentProperty)base.Clone(map);
            obj.referencedNonPersistentObject = (NonPersistentClassWithNonPersistentCollection)map.GetObject(this.referencedNonPersistentObject);
            obj.persistentOwner = (ContactForReport)map.GetObject(this.persistentOwner);
            return obj;
        }
    }
}
