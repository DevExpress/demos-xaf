using System.ComponentModel;
using DevExpress.AIIntegration;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.AI;
using DevExpress.ExpressApp.AI.Controllers;
using DevExpress.ExpressApp.AI.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MainDemo.Module.Controllers.AI;

public class ActionsAIToolsController : AIToolsControllerBase {

    [AIIntegrationTool]
    [Description("Gets actions available in the current view. Actions can be disabled in UI. The available actions returned by the GetAvailableActions tool call are dynamic and should not be cached. Always call GetAvailableActions before invoking an action.")]
    public async Task<IEnumerable<string>> GetAvailableActions() {
        return GetSupportedActions().Select(a => DescribeAction(a, Application.ActiveWindow?.View is ListView));
    }

    [AIIntegrationTool(RequiresApproval = true)]
    [Description("Invokes an action by its exact ID from GetAvailableActions. For single choice, provide the choice's exact ID. For a parameter, provide its value.")]
    public async Task<string> InvokeAction(
        [Description("Exact action ID returned by GetAvailableActions.")] string actionId,
        [Description("Optional choice item exact ID, or parameter value.")] string actionArgument = null) {
        ActionBase action = GetSupportedActions().FirstOrDefault(candidate => candidate.Id == actionId);
        if(action == null) {
            throw new ArgumentException($"The action '{actionId}' is not available in the current view.", nameof(actionId));
        }
        await Application.ServiceProvider.GetRequiredService<IAIToolsActionExecutionService>().ExecuteActionWithConfirmation(action, actionArgument);
        return "Action is executed successfully.";
    }

    IEnumerable<ActionBase> GetSupportedActions() =>
        GetFrames()
            .SelectMany(frame => frame.Controllers.Values)
            .SelectMany(c => c.Actions)
            .Where(a => a.Active)
            .DistinctBy(a => a.Id);

    IEnumerable<Frame> GetFrames() {
        if(Application.ActiveWindow != null) {
            yield return Application.ActiveWindow;
        }
        if(Application.ActiveWindow != Application.MainWindow) {
            yield return Application.MainWindow;
        }
    }

    static IEnumerable<ChoiceActionItem> GetActiveChoiceItems(IEnumerable<ChoiceActionItem> items) {
        return items.Where(i => i.Active && i.Enabled).SelectMany(i => GetActiveChoiceItems(i.Items).Prepend(i));
    }

    static string DescribeAction(ActionBase action, bool selectionDependent) {
        string desc = $"ID: {action.Id}; Caption: {action.Caption}; Enabled: { (action is PopupWindowShowAction ? "Disabled in AI Chat" : action.Enabled.ResultValue) }";
        if(action.Model.GetValue<string>(nameof(IModelActionAISettings.AISemanticDescription)) is string aiDesc && !string.IsNullOrWhiteSpace(aiDesc)) {
            desc += $"; Description: {aiDesc}";
        }
        switch(action) {
            case SingleChoiceAction singleChoice:
                var choices = GetActiveChoiceItems(singleChoice.Items)
#pragma warning disable DX0025 // An action item ID path, not a file path
                    .Select(item => $"(ID: {item.GetIdPath()}; Caption: {item.Caption})");
#pragma warning restore DX0025
                desc += $"; Single choice: [{string.Join(", ", choices)}].";
                break;
            case ParametrizedAction parametrized:
                desc += "; takes a parameter value.";
                break;
        }
        if(selectionDependent) {
            switch(action.SelectionDependencyType) {
                case SelectionDependencyType.RequireSingleObject:
                    desc += "; need single selected object.";
                    break;
                case SelectionDependencyType.RequireMultipleObjects:
                    desc += "; need some selected objects.";
                    break;
            }
        }
        return desc;
    }
}
