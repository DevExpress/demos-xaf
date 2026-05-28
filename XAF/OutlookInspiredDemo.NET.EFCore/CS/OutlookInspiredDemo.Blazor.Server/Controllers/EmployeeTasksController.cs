using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Blazor.Editors;
using OutlookInspiredDemo.Blazor.Server.Components;
using OutlookInspiredDemo.Module.BusinessObjects;

namespace OutlookInspiredDemo.Blazor.Server.Controllers {
    public class EmployeeTasksController : ObjectViewController<ListView, EmployeeTask> {
        protected override void OnViewControlsCreated() {
            base.OnViewControlsCreated();
            if(View.Id == EmployeeTask.AssignedTasksChildListView && View.Editor is DxGridListEditor editor) {
                var columnWrapper = editor.Columns.First(c => c.FieldName == nameof(EmployeeTask.Subject));
                columnWrapper.DxGridDataColumnModel.HeaderCaptionTemplate = _ => _ => { };
                columnWrapper.DxGridDataColumnModel.CellDisplayTemplate = value => {
                    var employeeTask = (EmployeeTask)value.DataItem;
                    return EmployeeTasksColumnTemplate.Create(
                        employeeTask.Subject,
                        employeeTask.Completion,
                        employeeTask.DueDate.GetValueOrDefault().ToString("MMMM dd, yyyy"));
                };
            }
        }
    }
}
