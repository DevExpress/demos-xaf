using System.ComponentModel;
using DevExpress.AIIntegration;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.AI.Controllers;

namespace MainDemo.Module.Controllers.AI;

// Optionally you can merge tools and controllers into a single class for compact code OR keep them separated to follow single responsibility principle.
public class SmartPasteAIToolsController : AIToolsControllerBase {

    [AIIntegrationTool(RequiresApproval = true)]
    [Description("Fills Detail View fields from the supplied text.")]
    public string SmartPaste(
        [Description("List of fields to fill with format as <FieldName>: <Value>\\n")] string text) {

        if(string.IsNullOrWhiteSpace(text)) {
            throw new ArgumentException("Smart Paste text cannot be empty.", nameof(text));
        }
        var controller = Application.ActiveWindow?.GetController<AIExtensionsController>();
        if(controller == null || !controller.SmartPasteAction.Active || !controller.SmartPasteAction.Enabled) {
            throw new InvalidOperationException("Smart Paste is not available in the current view.");
        }
        AIExtensionsController targetController = controller;
        targetController.ApplySmartPastePrompt(text);
        return "Smart Paste started.";
    }
}
