using System.ComponentModel;
using DevExpress.AIIntegration;
using DevExpress.AIIntegration.Extensions;
using DevExpress.Data.Filtering;
using DevExpress.DataAccess.ExpressionEditor;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.AI;
using DevExpress.ExpressApp.AI.Controllers;
using DevExpress.ExpressApp.AI.Services;
using DevExpress.ExpressApp.DC;
using MainDemo.Module.BusinessObjects;
using Microsoft.Extensions.DependencyInjection;

namespace MainDemo.Module.Controllers.AI;

public class CreateTaskDto {
    public string Subject { get; set; }
    public string Description { get; set; }
    public BusinessObjects.TaskStatus? Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public Priority? Priority { get; set; }
    public int? EstimatedWorkHours { get; set; }
}

public class DemoTaskAIToolsController : AIToolsControllerBase {
    [AIIntegrationTool]
    [Description("Creates a new Task from structured input. LLM should deserialize the user request into the CreateTaskDto DTO with properly typed fields: Subject, Status, StartDate, etc.")]
    public string CreateTask(
        [Description("Task input with properly typed fields: Subject, Status, StartDate, etc.")]
            CreateTaskDto input) {
        ArgumentNullException.ThrowIfNull(input);
        if(string.IsNullOrEmpty(input.Subject)) {
            throw new ArgumentException("Subject cannot be empty.");
        }

        var objectSpace = Application.CreateObjectSpace(typeof(DemoTask));
        var task = objectSpace.CreateObject<DemoTask>();

        task.Subject = input.Subject;
        task.Description = input.Description;
        task.Status = input.Status.HasValue ? input.Status.Value : BusinessObjects.TaskStatus.NotStarted;
        task.StartDate = input.StartDate.HasValue ? input.StartDate.Value : null;
        task.DueDate = input.DueDate.HasValue ? input.DueDate.Value : null;
        task.Priority = input.Priority.HasValue ? input.Priority.Value : Priority.Normal;
        task.EstimatedWorkHours = input.EstimatedWorkHours.HasValue ? input.EstimatedWorkHours.Value : 0;

        var detailView = Application.CreateDetailView(objectSpace, task, true);
        Application.ShowViewStrategy.ShowViewFromCommonView(detailView);
        return $"Task '{task.Subject}' is ready for review. Save the detail view to confirm the creation.";
    }


    [AIIntegrationTool(RequiresApproval = true)]
    [Description("Marks all DemoTask objects that match the specified filter as completed by invoking their MarkCompleted action. The result is a confirmation message.")]
    public async Task<string> MarkTasksCompleted(
    [Description("Natural-language filter for tasks to complete, for example: tasks assigned to John or tasks due before today.")] string filter,
    CancellationToken cancellationToken = default) {
        
        CriteriaOperator criteriaOperator = await Application.ServiceProvider.GetRequiredService<IPromptToCriteriaService>().PromptToCriteriaAsync(Application.TypesInfo.FindTypeInfo(typeof(DemoTask)), filter, cancellationToken: cancellationToken);
        var objectSpace = Application.CreateObjectSpace(typeof(DemoTask));
        try {
            List<DemoTask> tasks = objectSpace.GetObjects<DemoTask>(criteriaOperator).ToList();
            if(tasks.Count == 0) {
                return "No tasks match the specified filter.";
            }

            foreach(DemoTask task in tasks) {
                task.MarkCompleted();
            }
            objectSpace.CommitChanges();
            return $"{tasks.Count} task(s) marked as completed. Refresh the view to see the changes.";
        }
        finally {
            objectSpace.Dispose();
        }
    }

}
