using System;
using System.IO;
using System.Linq;
using Markdig;
using Markdig.Renderers;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace MainDemo.Module.Controllers.AI;

// AI replies may repeat untrusted text (user input, record data, prompt injection).
// DisableHtml() writes any HTML in a message as text, so no sanitizer is needed.
// Learn more at https://docs.devexpress.com/Blazor/DevExpress.AIIntegration.Blazor.Chat.DxAIChat.MessageContentTemplate#remarks
public static class ChatMarkdownRenderer {
    static readonly MarkdownPipeline MarkdownPipeline = new MarkdownPipelineBuilder()
        .DisableHtml()
        .UseGridTables()
        .UsePipeTables()
        .Build();

    public static string ToHtml(string markdown) {
        MarkdownDocument document = Markdown.Parse(markdown ?? string.Empty, MarkdownPipeline);
        // An image would load without a click and could send data to any server in its URL; show it as a link instead.
        foreach(LinkInline image in document.Descendants<LinkInline>().Where(link => link.IsImage)) {
            image.IsImage = false;
        }
        using var writer = new StringWriter();
        var renderer = new HtmlRenderer(writer) { LinkRewriter = RewriteLink };
        MarkdownPipeline.Setup(renderer);
        renderer.Render(document);
        writer.Flush();
        return writer.ToString().Trim();
    }

    static string RewriteLink(string link) {
        if(!Uri.TryCreate(link, UriKind.Absolute, out var uri))
            return string.Empty;
        if(uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            return link;
        return string.Empty;
    }

    public static string EscapeText(string text) {
        if(string.IsNullOrEmpty(text))
            return text;
        var result = new System.Text.StringBuilder(text.Length);
        foreach(char c in text) {
            if(c == '\r' || c == '\n') {
                result.Append(' ');
                continue;
            }
            if("\\`*_[]<>|#~!".Contains(c))
                result.Append('\\');
            result.Append(c);
        }
        return result.ToString();
    }
}
