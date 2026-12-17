using DevExpress.AIIntegration.Blazor.Chat;
using DevExpress.ExpressApp.AI.Blazor.Components.Models;
using DevExpress.ExpressApp.AI.Blazor.Controllers;
using MainDemo.Module.Controllers.AI;

namespace MainDemo.Blazor.Server.Controllers.AI;

public class CustomAIAssistantController : BlazorAIAssistantController {
    protected override DxAIChatModel CreateAIAssistant() {
        DxAIChatModel dxAIChatModel = base.CreateAIAssistant();
        dxAIChatModel.ResponseContentFormat = ResponseContentFormat.Markdown;
        dxAIChatModel.MessageContentTemplate = message => builder => {
            builder.OpenElement(0, "div");
            builder.AddAttribute(1, "class", "ai-assistant-message");
            builder.AddMarkupContent(2, ChatMarkdownRenderer.ToHtml(message.Text));
            builder.CloseElement();
        };
        return dxAIChatModel;
    }
}
