using System.Text;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Win.Editors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraRichEdit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebView.WindowsForms;
using EditorAliases = OutlookInspiredDemo.Module.EditorAliases;

namespace OutlookInspiredDemo.Win.Editors.DxHtmlEditor {
    public interface IBlazorWebViewKeyDown {
        event EventHandler<KeyboardEventArgs> KeyDown;
    }

    [PropertyEditor(typeof(byte[]), EditorAliases.DxHtmlPropertyEditor, false)]
    [PropertyEditor(typeof(string), EditorAliases.DxHtmlPropertyEditor, false)]
    public class DxHtmlPropertyEditor(Type objectType, IModelMemberViewItem info) : WinPropertyEditor(objectType, info), IBlazorWebViewKeyDown, IInplaceEditSupport {
        private MarkupState markupState = new MarkupState();
        private void MarkupChanged(string markup) {
            markupState.Markup = markup;
            OnControlValueChanged();
            WriteValueCore();
        }
        protected override object CreateControlCore() {
            var blazorWebView = new BlazorWebView {
                Dock = DockStyle.Fill,
                HostPage = "wwwroot\\index.html",
                Services = ServiceProvider,
            };
            blazorWebView.RootComponents.Add<DxHtmlPropertyEditorComponent>("#app", new Dictionary<string, object>{
                { nameof(DxHtmlPropertyEditorComponent.MarkupState), markupState },
                { nameof(DxHtmlPropertyEditorComponent.MarkupChanged), EventCallback.Factory.Create<string>(this, MarkupChanged)},
                { nameof(DxHtmlPropertyEditorComponent.OnKeyDown),  EventCallback.Factory.Create<KeyboardEventArgs>(this, OnKeyDown) }
            });
            return blazorWebView;
        }
        protected override void ReadValueCore() {
            // Read PropertyValue into editor markup depending on the member type
            if(IsStringProperty()) {
                markupState.Markup = PropertyValue as string ?? string.Empty;
            }
            else if(PropertyValue is byte[] bytes && bytes.Length > 0) {
                markupState.Markup = Utf8GetString(bytes) ?? string.Empty;
            }
            else {
                markupState.Markup = string.Empty;
            }
        }
        protected override void WriteValueCore() {
            var currentMarkup = $"{ControlValue}";
            if(IsStringProperty()) {
                PropertyValue = currentMarkup;
            }
            else {
                PropertyValue = Utf8GetBytes(currentMarkup);
            }
        }
        protected override object GetControlValueCore() => markupState.Markup;
        protected virtual void OnKeyDown(KeyboardEventArgs e) => KeyDown?.Invoke(this, e);

        private bool IsStringProperty() => MemberInfo?.MemberType == typeof(string);
        private static byte[] Utf8GetBytes(string s) => s == null ? [] : Encoding.UTF8.GetBytes(s);
        private static string Utf8GetString(byte[] bytes) => bytes == null || bytes.Length == 0 ? null : Encoding.UTF8.GetString(bytes);

        public new BlazorWebView Control => (BlazorWebView)base.Control;
        public event EventHandler<KeyboardEventArgs> KeyDown;
        RepositoryItem IInplaceEditSupport.CreateRepositoryItem() {
            RepositoryItemRichTextEdit repositoryItem = new RepositoryItemRichTextEdit {
                Encoding = Encoding.UTF8,
                DocumentFormat = DocumentFormat.Html
            };
            return repositoryItem;
        }
    }

    public class MarkupState {
        public event Action StateChanged;
        private string markup;
        public string Markup {
            get => markup;
            set {
                markup = value;
                StateChanged?.Invoke();
            }
        }
    }
}
