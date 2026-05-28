using System.Collections;
using DevExpress.Data;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.SystemModule;
using DevExpress.ExpressApp.Utils;
using DevExpress.ExpressApp.Win.Core;
using DevExpress.XtraGrid.Views.Base;

namespace OutlookInspiredDemo.Win.Editors.GridListEditor {
    [ListEditor(typeof(object), false)]
    public class ColumnViewListEditor : ListEditor, IComplexListEditor, IControlOrderProvider {
        private ColumnViewListEditorControlProvider controlProvider;
        private CollectionSourceBase collectionSource;
        private XafApplication application;

        public ColumnViewListEditor(IModelListView model) : base(model) { }

        public event EventHandler<ColumnViewControlCreatingArgs> ColumnViewControlCreating;
        protected override object CreateControlsCore() {
            var e = new ColumnViewControlCreatingArgs();
            OnColumnViewControlCreating(e);
            if(e.Control == null) {
                throw new InvalidOperationException("Control is not specified.");
            }
            ProtectDetailViews(e.Control.ColumnView);
            controlProvider = new(this, e.Control.ColumnView, collectionSource, OnProcessSelectedItem);
            return e.Control;
        }

        public new IColumnViewUserControl Control => (IColumnViewUserControl)base.Control;

        protected override void AssignDataSourceToControl(object dataSource) {
            if(Control == null)
                return;
            var columnView = Control.ColumnView;
            columnView.SelectionChanged += ColumnViewOnSelectionChanged;
            columnView.DataSourceChanged += ColumnViewOnDataSourceChanged;
            columnView.GridControl.DataSource = dataSource;
        }

        public override void BreakLinksToControls() {
            base.BreakLinksToControls();
            if(Control == null)
                return;
            Control.ColumnView.SelectionChanged -= ColumnViewOnSelectionChanged;
            Control.ColumnView.DataSourceChanged -= ColumnViewOnDataSourceChanged;
        }

        void ProtectDetailViews(ColumnView columnView) {
            var gridLevelNodes = columnView.GridControl.LevelTree.Nodes.ToArray()
                .Where(node => {
                    var listElementType = application.TypesInfo.FindTypeInfo(collectionSource.ObjectTypeInfo.Type)
                        .FindMember(node.RelationName).ListElementType;
                    return !((IRequestSecurity)application.Security).IsGranted(new PermissionRequest(listElementType,
                        SecurityOperations.Read));
                });
            foreach(var gridLevelNode in gridLevelNodes) {
                Control?.ColumnView.GridControl.LevelTree.Nodes.Remove(gridLevelNode);
            }
        }

        private void ColumnViewOnSelectionChanged(object sender, SelectionChangedEventArgs e) {
            OnFocusedObjectChanging();
            FocusedObject = GetSelectedObjects().Cast<object>().FirstOrDefault();
            OnFocusedObjectChanged();
            OnSelectionChanged();
        }

        private void ColumnViewOnDataSourceChanged(object sender, EventArgs e) => OnDataSourceChanged();

        public override void Refresh() => collectionSource.ResetCollection();

        public override IList GetSelectedObjects() {
            if(Control == null)
                return new List<object>();
            var rows = Control.ColumnView.GetSelectedRows();
            var selectedObjects = (rows.Length > 0) ? rows.Select(i => Control.ColumnView.GetRow(i)).ToArray()
                : new[] { Control.ColumnView.FocusedRowHandle }
                    .Select(i => Control.ColumnView.GetRow(i));
            return selectedObjects.ToArray();
        }

        public override SelectionType SelectionType => SelectionType.Full;

        public void Setup(CollectionSourceBase collectionSource, XafApplication application) {
            this.collectionSource = collectionSource;
            this.application = application;
        }

        protected virtual void OnColumnViewControlCreating(ColumnViewControlCreatingArgs e) {
            ColumnViewControlCreating?.Invoke(this, e);
        }

        public object GetObjectByIndex(int index) => controlProvider.GetObjectByIndex(index);

        public int GetIndexByObject(object obj) => controlProvider.GetIndexByObject(obj);


        public IList GetOrderedObjects() => controlProvider.GetOrderedObjects();

        protected internal Boolean IsObjectRecordMode {
            get {
                return (collectionSource != null) && (DataAccessModeHelper.IsObjectRecordMode(collectionSource.DataAccessMode));
            }
        }
        private Int32? rowHandleForPendingSelection;
        private void SelectRow(Object _) {
            var view = Control.ColumnView;
            if(!view.IsAsyncInProgress && rowHandleForPendingSelection.HasValue) {
                XtraGridUtils.SelectRowByHandle(view, rowHandleForPendingSelection.Value);
                rowHandleForPendingSelection = null;
            }
        }
        public override object FocusedObject {
            get { return base.FocusedObject; }
            set {
                var view = Control?.ColumnView;
                if(!IsObjectRecordMode) {
                    if((value != null) && (value != DBNull.Value) && (view != null) && (DataSource != null)) {
                        Int32 dataSourceIndex = List.IndexOf(value);
                        if(dataSourceIndex >= 0 && Object.ReferenceEquals(value, List[dataSourceIndex])) {
                            XtraGridUtils.SelectRowByHandle(view, view.GetRowHandle(dataSourceIndex), true, true);
                        }
                    }
                }
                else if(IsObjectRecordMode && (view != null) && (value is ObjectRecord)) {
                    ObjectRecord objectRecord = (ObjectRecord)value;
                    if(objectRecord.RowHandle.HasValue) {
                        rowHandleForPendingSelection = objectRecord.RowHandle.Value;
                        Control.ColumnView.EnsureRowLoaded(rowHandleForPendingSelection.Value, SelectRow);
                    }
                }
            }
        }
    }

    public class ColumnViewControlCreatingArgs {
        public IColumnViewUserControl Control { get; set; }
    }

    public interface IColumnViewUserControl {
        ColumnView ColumnView { get; }
    }
}
