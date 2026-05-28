using System.Collections;
using System.ComponentModel;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Blazor;
using DevExpress.ExpressApp.Blazor.Components;
using DevExpress.ExpressApp.Blazor.Components.Models;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using Microsoft.AspNetCore.Components;
using OutlookInspiredDemo.Module.BusinessObjects;

namespace OutlookInspiredDemo.Blazor.Server.Editors.LayoutView {
    [ListEditor(typeof(ILayoutViewItem), false)]
    public class LayoutViewListEditor(IModelListView model) : ListEditor(model), IComponentContentHolder, IComplexListEditor {
        private RenderFragment componentContent;
        private readonly IList selectedObjects = new List<object>();
        private CollectionSourceBase collectionSource;

        protected override object CreateControlsCore()
            => new LayoutViewModel {
                SelectionChanged = EventCallback.Factory.Create<object>(this, OnSelectedChanged),
                ProcessSelectedObject = EventCallback.Factory.Create(this, OnProcessSelectedItem)
            };
        private void OnSelectedChanged(object obj) {
            selectedObjects.Clear();
            selectedObjects.Add(obj);
            OnFocusedObjectChanging();
            FocusedObject = selectedObjects.Cast<object>().FirstOrDefault();
            OnFocusedObjectChanged();
            OnSelectionChanged();
        }
        public new LayoutViewModel Control => (LayoutViewModel)base.Control;
        protected override void AssignDataSourceToControl(object dataSource) {
            if(Control == null || dataSource == null)
                return;
            if(dataSource is IBindingList bindingList) {
                bindingList.ListChanged -= BindingList_ListChanged;
            }
            var items = ((IEnumerable)dataSource).Cast<object>().OfType<ILayoutViewItem>();
            Control.Data = items;
            if(dataSource is IBindingList newBindingList) {
                newBindingList.ListChanged += BindingList_ListChanged;
            }
        }

        private void BindingList_ListChanged(object sender, ListChangedEventArgs e) => Refresh();
        public override void Refresh() => collectionSource.ResetCollection();
        public void Setup(CollectionSourceBase collectionSource, XafApplication application) => this.collectionSource = collectionSource;
        public override IList GetSelectedObjects() => selectedObjects;
        public override SelectionType SelectionType => SelectionType.Full;

        RenderFragment IComponentContentHolder.ComponentContent => componentContent ??= ComponentModelObserver.Create(Control, Control.GetComponentContent());
    }
}
