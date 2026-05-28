using System.Collections;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.Utils;
using MainDemo.Module.BusinessObjects;
using TaskStatus = MainDemo.Module.BusinessObjects.TaskStatus;

namespace MainDemo.Module.Controllers;

public class TaskActionsController : ObjectViewController<ObjectView, DemoTask> {
    private ChoiceActionItem setPriorityItem;
    private ChoiceActionItem setStatusItem;
    private SingleChoiceAction SetTaskAction;

    public TaskActionsController() {
        SetTaskAction = new SingleChoiceAction(this, "SetTaskAction", DevExpress.Persistent.Base.PredefinedCategory.Edit) {
            Caption = "Set Task",
            SelectionDependencyType = SelectionDependencyType.RequireMultipleObjects,
            ImageName = "Task",
            ItemType = SingleChoiceActionItemType.ItemIsOperation
        };
        SetTaskAction.Execute += SetTaskAction_Execute;

        setPriorityItem = new ChoiceActionItem(CaptionHelper.GetMemberCaption(typeof(DemoTask), "Priority"), null);
        SetTaskAction.Items.Add(setPriorityItem);
        FillItemWithEnumValues(setPriorityItem, typeof(Priority));
        setStatusItem = new ChoiceActionItem(CaptionHelper.GetMemberCaption(typeof(DemoTask), "Status"), null);
        SetTaskAction.Items.Add(setStatusItem);
        FillItemWithEnumValues(setStatusItem, typeof(TaskStatus));
    }

    private void UpdateSetTaskActionState() {
        bool isGranted = true;

        IRequestSecurity security = (IRequestSecurity)Application.Security;
        foreach(object selectedObject in View.SelectedObjects) {
            bool isPriorityGranted = security.IsGranted(new PermissionRequest(ObjectSpace, typeof(DemoTask), SecurityOperations.Write, selectedObject, nameof(DemoTask.Priority)));
            bool isStatusGranted = security.IsGranted(new PermissionRequest(ObjectSpace, typeof(DemoTask), SecurityOperations.Write, selectedObject, nameof(DemoTask.Status)));
            if(!isPriorityGranted || !isStatusGranted) {
                isGranted = false;
            }
        }
        SetTaskAction.Enabled.SetItemValue("SecurityAllowance", isGranted);
    }

    private void FillItemWithEnumValues(ChoiceActionItem parentItem, Type enumType) {
        EnumDescriptor ed = new EnumDescriptor(enumType);
        foreach(object current in Enum.GetValues(enumType)) {
            ChoiceActionItem item = new ChoiceActionItem(ed.GetCaption(current), current);
            item.ImageName = ImageLoader.Instance.GetEnumValueImageName(current);
            parentItem.Items.Add(item);
        }
    }

    protected override void OnActivated() {
        base.OnActivated();
        View.SelectionChanged += View_SelectionChanged;
        UpdateSetTaskActionState();
    }

    private void View_SelectionChanged(object sender, EventArgs e) {
        UpdateSetTaskActionState();
    }

    private DemoTask GetObject(object obj, IObjectSpace objectSpace, IObjectSpace newObjectSpace, ref int newObjectsCount) {
        if(objectSpace.IsNewObject(obj)) {
            newObjectsCount++;
            return (DemoTask)obj;
        }
        return (DemoTask)newObjectSpace.GetObject(obj);
    }

    private void SetTaskAction_Execute(object sender, SingleChoiceActionExecuteEventArgs args) {
        IObjectSpace objectSpace;
        bool objectSpaceCreated = false;
        if(View is ListView) {
            objectSpace = Application.CreateObjectSpace(typeof(DemoTask));
            objectSpaceCreated = true;
        }
        else {
            objectSpace = View.ObjectSpace;
        }
        try {
            int newObjectsCount = 0;
            ArrayList objectsToProcess = new ArrayList(args.SelectedObjects);
            if(args.SelectedChoiceActionItem.ParentItem == setPriorityItem) {
                foreach(object obj in objectsToProcess) {
                    DemoTask objInNewObjectSpace = GetObject(obj, View.ObjectSpace, objectSpace, ref newObjectsCount);
                    objInNewObjectSpace.Priority = (Priority)args.SelectedChoiceActionItem.Data;
                }
            }
            else if(args.SelectedChoiceActionItem.ParentItem == setStatusItem) {
                foreach(object obj in objectsToProcess) {
                    DemoTask objInNewObjectSpace = GetObject(obj, View.ObjectSpace, objectSpace, ref newObjectsCount);
                    objInNewObjectSpace.Status = (TaskStatus)args.SelectedChoiceActionItem.Data;
                }
            }
            if(View is DetailView && ((DetailView)View).ViewEditMode == ViewEditMode.View) {
                objectSpace.CommitChanges();
            }
            if((View is ListView) && (newObjectsCount != objectsToProcess.Count)) {
                objectSpace.CommitChanges();
                View.ObjectSpace.Refresh();
            }
        }
        finally {
            if(objectSpaceCreated) {
                objectSpace.Dispose();
            }
        }
    }
}
