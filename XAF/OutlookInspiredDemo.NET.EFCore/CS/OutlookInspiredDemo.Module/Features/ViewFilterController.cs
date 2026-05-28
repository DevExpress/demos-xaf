using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.SystemModule;
using DevExpress.ExpressApp.Templates;
using DevExpress.Persistent.Base;
using OutlookInspiredDemo.Module.BusinessObjects;

namespace OutlookInspiredDemo.Module.Features {
    public interface IViewFilter {
    }

    public class ViewFilterController : ObjectViewController<ListView, IViewFilter> {
        public event EventHandler<CustomizeStartItemArgs> CustomizeStartItem;
        public const string FilterViewActionId = "FilterView";
        public ViewFilterController() {
            FilterAction = new SingleChoiceAction(this, FilterViewActionId, PredefinedCategory.View) {
                ImageName = "Action_Filter",
                PaintStyle = ActionItemPaintStyle.Image
            };
            FilterAction.Execute += FilterActionExecute;
        }

        public SingleChoiceAction FilterAction { get; set; }

        private void FilterActionExecute(object sender, SingleChoiceActionExecuteEventArgs e) {
            if(ManagerFilters(e))
                return;
            FilterView(View);
        }

        public void ReplaceFilterAction(SingleChoiceAction action) {
            FilterAction.Execute -= FilterActionExecute;
            FilterAction.Enabled["Replaced"] = false;
            FilterAction.Items.Clear();
            FilterAction = action;
            FilterAction.Execute += FilterActionExecute;
        }

        public void FilterView(ListView listView) {
            var criteria = FilterAction.SelectedItem.Data is ViewFilter viewFilter ? viewFilter.Criteria : null;
            if(criteria == null)
                listView.CollectionSource.Criteria.Remove(nameof(ViewFilterController));
            else
                listView.CollectionSource.Criteria[nameof(ViewFilterController)] = ObjectSpace.ParseCriteria(criteria);
        }

        private bool ManagerFilters(ActionBaseEventArgs e) {
            if(FilterAction.SelectedItem.Data as string != "Manage")
                return false;
            CreateViewFilterListView(e.ShowViewParameters);
            AddDialogController(e.ShowViewParameters);
            return true;
        }

        private void AddDialogController(ShowViewParameters showViewParameters) {
            var controller = Application.CreateController<DialogController>();
            controller.Activated += ListViewDialogControllerOnActivated;
            showViewParameters.Controllers.Add(controller);
            controller.AcceptAction.Executed += (_, _) => {
                AddFilterItems();
            };
            controller.ViewClosed += (_, _) => {
                SynchronizationContext.Current.Post(_ => {
                    FilterAction.SelectedItem = FilterAction.Items.FirstOrDefault(t => t.Data.ToString() != "Manage");
                    FilterAction.DoExecute(FilterAction.SelectedItem);
                }, null);
            };
        }

        private void ListViewDialogControllerOnActivated(object sender, EventArgs e) {
            var dialogController = ((DialogController)sender);
            dialogController.Activated -= ListViewDialogControllerOnActivated;
            dialogController.Frame.GetController<NewObjectViewController>().ObjectCreated += OnObjectCreated;
        }

        private void OnObjectCreated(object sender, ObjectCreatedEventArgs e) {
            ((NewObjectViewController)sender).ObjectCreated -= OnObjectCreated;
            ((ViewFilter)e.CreatedObject).DataType = View.ObjectTypeInfo.Type;
        }

        private void CreateViewFilterListView(ShowViewParameters showViewParameters) {
            var listView = Application.CreateListView(typeof(ViewFilter), true);
            listView.Editor.NewObjectCreated += (_, args) => ((ViewFilter)((ObjectManipulatingEventArgs)args).Object).DataType = View.ObjectTypeInfo.Type;
            listView.CollectionSource.Criteria[nameof(ViewFilterController)] =
                CriteriaOperator.FromLambda<ViewFilter>(filter => filter.DataTypeName == View.ObjectTypeInfo.Type.FullName);
            showViewParameters.TargetWindow = TargetWindow.NewModalWindow;
            showViewParameters.CreatedView = listView;
        }

        protected override void OnDeactivated() {
            base.OnDeactivated();
            ObjectSpace.Committed -= ObjectSpaceOnCommitted;
        }

        protected override void OnActivated() {
            base.OnActivated();
            ObjectSpace.Committed += ObjectSpaceOnCommitted;
        }

        protected override void OnViewControlsCreated() {
            base.OnViewControlsCreated();
            AddFilterItems();
        }

        protected override void OnViewChanging(View view) {
            base.OnViewChanging(view);
            if(view is ListView listView && listView.CollectionSource != null) {
                listView.CollectionSource.CollectionChanged -= OnCollectionChanged;
            }
        }

        protected override void OnViewChanged() {
            base.OnViewChanged();
            if(View != null && View.CollectionSource != null) {
                View.CollectionSource.CollectionChanged += OnCollectionChanged;
            }
        }

        private void OnCollectionChanged(object sender, EventArgs e) {
            AddFilterItems();
        }

        private void ObjectSpaceOnCommitted(object sender, EventArgs e) => AddFilterItems();

        private void AddFilterItems() {
            if(View == null)
                return;

            if(FilterAction.Items.Count == 0) {
                FilterAction.Items.Add(new ChoiceActionItem("Manage...", "Manage"));
                FilterAction.Items.Add(new ChoiceActionItem("All", "All"));
            }

            var criteria = View is ListView listView1 ? listView1.CollectionSource.GetTotalCriteria() : null;
            var allItemsCount = ObjectSpace.GetObjectsCount(View.ObjectTypeInfo.Type, criteria);
            var allItem = FilterAction.Items.First(t => t.Data.ToString() == "All");
            allItem.Caption = $"All ({allItemsCount})";

            var viewFilters = ObjectSpace.GetObjectsQuery<ViewFilter>().Where(filter => filter.DataTypeName == View.ObjectTypeInfo.Type.FullName).ToList();
            var newChoiceActionItems = viewFilters.Select(viewFilter => {
                var filterCriteria = ObjectSpace.ParseCriteria(viewFilter.Criteria);
                var criteriaOperator = !ReferenceEquals(criteria, null) ? new GroupOperator(GroupOperatorType.And, criteria, filterCriteria) : filterCriteria;
                var objectsCount = ObjectSpace.GetObjectsCount(viewFilter.DataType, criteriaOperator);
                return new ChoiceActionItem($"{viewFilter.Name} ({objectsCount})", viewFilter);
            }).ToList();

            foreach(var action in newChoiceActionItems) {
                if(!FilterAction.Items.Any(item => item.Data is ViewFilter vf && vf.Criteria == ((ViewFilter)action.Data).Criteria)) {
                    FilterAction.Items.Add(action);
                }
            }
            for(int i = 0; i < FilterAction.Items.Count; i++) {
                var item = FilterAction.Items[i];
                if(item.Data is ViewFilter viewFilter && !newChoiceActionItems.Any(action => ((ViewFilter)action.Data).Criteria == viewFilter.Criteria)) {
                    FilterAction.Items.Remove(item);
                    i--;
                }
            }

            if(FilterAction.SelectedItem == null) {
                var e = new CustomizeStartItemArgs(allItem);
                OnCustomizeStartItem(e);
                FilterAction.SelectedItem = e.ChoiceActionItem;
            }
        }

        protected virtual void OnCustomizeStartItem(CustomizeStartItemArgs e) {
            if(CustomizeStartItem == null)
                return;
            CustomizeStartItem(this, e);
            if(FilterAction.SelectedItem != e.ChoiceActionItem) {
                FilterAction.SelectedItem = e.ChoiceActionItem;
                FilterAction.DoExecute(FilterAction.SelectedItem);
            }
        }
    }

    public class CustomizeStartItemArgs(ChoiceActionItem choiceActionItem) : EventArgs {
        public ChoiceActionItem ChoiceActionItem { get; set; } = choiceActionItem;
    }
}
