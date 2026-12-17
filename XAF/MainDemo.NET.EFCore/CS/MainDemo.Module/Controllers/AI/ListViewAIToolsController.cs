using System.ComponentModel;
using DevExpress.AIIntegration;
using DevExpress.AIIntegration.Extensions;
using DevExpress.Data.Filtering;
using DevExpress.Data;
using DevExpress.DataAccess.ExpressionEditor;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.AI.Controllers;
using DevExpress.ExpressApp.AI.Services;
using DevExpress.ExpressApp.Editors;
using MainDemo.Module.BusinessObjects;
using Microsoft.Extensions.DependencyInjection;
using static System.Net.WebRequestMethods;
using static Microsoft.CodeAnalysis.CSharp.SyntaxTokenParser;

namespace MainDemo.Module.Controllers.AI;

public class ListViewAIToolsController : AIToolsControllerBase {
    private ListView FindListView() => Application.ActiveWindow?.View as ListView
        ?? throw new InvalidOperationException("Current View is not ListView.");
    private ColumnsListEditor FindListEditor() => FindListEditor<ColumnsListEditor>();
    protected T FindListEditor<T>() where T : class {
        var listView = FindListView();
        return listView.Editor as T ?? throw new NotSupportedException(
            $"The active List View editor '{listView.Editor?.GetType().FullName ?? "(none)"}' does not support {typeof(T).Name}.");
    }

    [AIIntegrationTool]
    [Description("Get current view ID. The result is dynamic and should not be cached.")]
    public string GetCurrentViewId() {
        return Application.ActiveWindow.View?.Id;
    }

    [AIIntegrationTool]
    [Description("Get all column field names available in the active ListView. The result is dynamic and should not be cached.")]
    public IEnumerable<string> GetAvailableColumns() {
        return FindListEditor().GetColumnNames();
    }

    [AIIntegrationTool]
    [Description("Groups the active ListView's grid by an available column. Does not work with Tree List.")]
    public string GroupByColumn(
        [Description("Column field name from GetAvailableColumns, control name, or caption.")] string columnName,
        [Description("The zero-based grouping order index. Lower index means higher priority. Optional, default is 0.")] int groupIndex = 0) {
        if(!FindListEditor().GroupByColumn(columnName, groupIndex)) {
            return $"Couldn't group by '{columnName}'.";
        }
        return $"Grouped the grid by '{columnName}' at index {groupIndex}.";
    }

    [AIIntegrationTool]
    [Description("Removes all grouping from the active ListView's grid. Does not work with Tree List.")]
    public string ClearGrouping() {
        FindListEditor().ClearGrouping();
        return "All grouping was cleared from the grid.";
    }

    [AIIntegrationTool]
    [Description("Sort the active ListView's grid or tree list in ascending or descending order.")]
    public string SortByColumn(
        [Description("Column field name from GetAvailableColumns, control name, or caption.")] string columnName,
        [Description("Sort order (Ascending or Descending).")] ColumnSortOrder sortOrder) {
        if(!FindListEditor().SortByColumn(columnName, sortOrder)) {
            return $"Couldn't sort by '{columnName}'.";
        }
        return $"Sorted by '{columnName}' in {sortOrder} order.";
    }

    [AIIntegrationTool]
    [Description("Removes non-group sorting from the active ListView's grid or tree list while preserving grouping.")]
    public string ClearSorting() {
        FindListEditor().ClearSorting();
        return "All non-group sorting was cleared.";
    }

    [AIIntegrationTool]
    [Description("Create and apply a grid filter from a natural-language prompt. Converts the prompt to a filter expression and applies it. Returns a summary of the filter applied or actionable error.")]
    public async Task<string> SetFilter(
        [Description("Natural-language description of the filter. Examples: \"Show orders from 2024\", \"price > 100 and status = 'Paid'\".")]
            string userPrompt,
        CancellationToken cancellationToken = default) {
        if(Application.ActiveWindow?.View is ListView listView) {
            if(string.IsNullOrWhiteSpace(userPrompt)) {
                return "Error: filter prompt is empty.";
            }
            CriteriaOperator criteriaOperator = await Application.ServiceProvider.GetRequiredService<IPromptToCriteriaService>().PromptToCriteriaAsync(((ColumnsListEditor)listView.Editor), userPrompt, cancellationToken: cancellationToken);
            ApplyFilter(listView, criteriaOperator.ToString());
            return "Filter applied";
        }
        return "Current view is not a ListView.";
    }

    [AIIntegrationTool]
    [Description("Clears all filters from the Grid. Returns a confirmation message.")]
    public string ClearFilter() {
        if(Application.ActiveWindow?.View is ListView listView) {
            ApplyFilter(listView, null);
            return "All filters cleared from the grid.";
        }
        return "Current view is not a ListView.";
    }

    private static void ApplyFilter(ListView listView, string filter) {
        listView.SaveModel();
        listView.Model.Filter = filter;
        listView.Model.FilterEnabled = true;
        listView.Editor.ApplyModel();
    }

    [AIIntegrationTool]
    [Description("Change current view caption. Returns a confirmation message.")]
    public string ChangeViewCaption(
        [Description("New caption for the view.")] string newCaption) {
        if(Application.ActiveWindow?.View is ListView listView) {
            listView.Model.Caption = newCaption;
            listView.SaveModel();
            return "View caption changed successfully. Refresh the page to see the changes.";
        }
        return "Current view is not a ListView.";
    }
}
