using System.ComponentModel;
using System.Reflection.Metadata.Ecma335;
using DevExpress.AIIntegration;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.AI.Controllers;
using DevExpress.ExpressApp.AI.Services;
using DevExpress.ExpressApp.Model.Core;
using DevExpress.ExpressApp.SystemModule;
using Microsoft.Extensions.DependencyInjection;

namespace MainDemo.Module.Controllers.AI;

public class NavigationAIToolsController : AIToolsControllerBase {
    static object CreateNavigationItemDto(ChoiceActionItem item) {
        return new {
            Id = item.Id,
            IdPath = item.GetIdPath(),
            Caption = item.Caption,
            CaptionPath = item.GetCaptionPath(),
            Description = item.ToolTip,
            Items = CreateNavigationItemDtos(item.Items)
        };
    }
    static IEnumerable<object> CreateNavigationItemDtos(ChoiceActionItemCollection items) {
        return items.Where(item => item.Active && item.Enabled).Select(CreateNavigationItemDto);
    }
    static ChoiceActionItem FindNavigationItem(ShowNavigationItemController controller, string navigationItemId) {
        return controller.ShowNavigationItemAction.FindItemByIdPath(navigationItemId)
            ?? throw new ArgumentException($"Couldn't find the navigation item '{navigationItemId}'.", nameof(navigationItemId));
    }
    [AIIntegrationTool]
    [Description("Gets available navigation items as a hierarchy. Each item contains its ID, caption, description, and child items. The result is dynamic and should not be cached.")]
    public IEnumerable<object> GetAvailableNavigationItems() {
        ShowNavigationItemController controller = Frame.GetController<ShowNavigationItemController>();
        return CreateNavigationItemDtos(controller.ShowNavigationItemAction.Items);
    }

    [AIIntegrationTool]
    [Description("Navigates to an item by the exact ID path returned by GetAvailableNavigationItems.")]
    public async Task<string> NavigateTo(
        [Description("Exact navigation item ID path returned by GetAvailableNavigationItems.")] string navigationItemId) {
        ShowNavigationItemController controller = Frame.GetController<ShowNavigationItemController>();
        SingleChoiceAction navigationAction = controller.ShowNavigationItemAction;
        await Application.ServiceProvider.GetRequiredService<IAIToolsActionExecutionService>().ExecuteActionWithConfirmation(navigationAction, navigationItemId);
        return $"Navigated to {navigationItemId}";
    }
    [AIIntegrationTool(RequiresApproval = true)]
    [Description("Rename caption of navigation item.")]
    public void RenameNavigationItem(
        [Description("Exact navigation item ID path returned by GetAvailableNavigationItems.")] string navigationItemId,
        [Description("New caption for navigation item.")] string newCaption) {
        ChoiceActionItem navigationItem = FindNavigationItem(Frame.GetController<ShowNavigationItemController>(), navigationItemId);
        navigationItem.Caption = newCaption;
    }

    [AIIntegrationTool(RequiresApproval = true)]
    [Description("Reorder navigation item (change index). Returns a confirmation message.")]
    public string ReorderNavigationItemsInGroup(
        [Description("Exact navigation item ID path returned by GetAvailableNavigationItems.")] string navigationItemId,
        [Description("New index for navigation item. Index starts with 0.")] int newIndex) {
        ShowNavigationItemController controller = Frame.GetController<ShowNavigationItemController>();
        IModelNavigationItem navigationItem = (IModelNavigationItem)FindNavigationItem(controller, navigationItemId).Model;

        List<IModelNavigationItem> orderedItems = ((IModelNavigationItems)navigationItem.Parent)
            .Where(item => (item.Index > -1 || item.Index == null) && item.Id != navigationItem.Id)
            .ToList();
        orderedItems.Insert(newIndex, navigationItem);
        for(int index = 0; index < orderedItems.Count; index++) {
            orderedItems[index].Index = index;
        }
        controller.RecreateNavigationItems();
        return "Navigation item moved successfully.";
    }

    [AIIntegrationTool(RequiresApproval = true)]
    [Description("Move navigation item to a different group. Returns a confirmation message.")]
    public string MoveNavigationItemToGroup(
        [Description("Exact navigation item ID path returned by GetAvailableNavigationItems.")] string navigationItemId,
        [Description("New group for navigation item, extracted from paths from GetAvailableNavigationItems result.")] string newGroup) {
        ShowNavigationItemController controller = Frame.GetController<ShowNavigationItemController>();
        IModelApplicationNavigationItems model = (IModelApplicationNavigationItems)controller.Application.Model;
        IModelNavigationItem navigationItemNode = (IModelNavigationItem)FindNavigationItem(controller, navigationItemId).Model;
        IModelNavigationItem group = model.NavigationItems.Items[newGroup]
            ?? throw new ArgumentException($"Couldn't find the navigation group '{newGroup}'.", nameof(newGroup));
        IModelNavigationItem clonedNavigationItem = (IModelNavigationItem)((ModelNode)group.Items)
            .AddClonedNode((ModelNode)navigationItemNode, navigationItemNode.Id);
        clonedNavigationItem.Caption = navigationItemNode.Caption;
        clonedNavigationItem.ImageName = navigationItemNode.ImageName;
        clonedNavigationItem.Shortcut = navigationItemNode.Shortcut;
        clonedNavigationItem.ToolTip = navigationItemNode.ToolTip;
        navigationItemNode.Remove();
        controller.RecreateNavigationItems();
        return "Navigation item moved successfully.";
    }
}
