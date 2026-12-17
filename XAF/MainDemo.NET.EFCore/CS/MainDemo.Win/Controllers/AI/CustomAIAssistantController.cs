using DevExpress.AIIntegration.Blazor.Chat;
using DevExpress.AIIntegration.Blazor.Chat.WebView;
using DevExpress.AIIntegration.WinForms.Chat;
using DevExpress.ExpressApp.AI.Win.Controllers;
using MainDemo.Module.Controllers.AI;
using Microsoft.AspNetCore.Components;

namespace MainDemo.Win.Controllers.AI;

public class CustomAIAssistantController : WinAIAssistantController {
    protected override AIChatControl CreateAIAssistant() {
        AIChatControl aiChatControl = base.CreateAIAssistant();
        aiChatControl.ContentFormat = ResponseContentFormat.Markdown;
        aiChatControl.MarkdownConvert += AIChatControl_MarkdownConvert;
        return aiChatControl;
    }
    private void AIChatControl_MarkdownConvert(object sender, AIChatControlMarkdownConvertEventArgs e) {
        e.HtmlText = (MarkupString)ChatMarkdownRenderer.ToHtml(e.MarkdownText);
    }
}
