using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Office;
using DevExpress.ExpressApp.Templates;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using OutlookInspiredDemo.Module.BusinessObjects;
using static OutlookInspiredDemo.Module.DatabaseUpdate.Updater;

namespace OutlookInspiredDemo.Module.Features.Orders {
    public class FollowUpController : ObjectViewController<ObjectView, Order> {
        private readonly SimpleAction refundAction;

        private void EditInvoiceActionOnExecuted(object sender, ActionBaseEventArgs e) {
            ShowInDocument();
        }
        private void ShowInDocument() {
            var showInDocumentAction = Frame.GetController<RichTextShowInDocumentControllerBase>().ShowInDocumentAction;
            showInDocumentAction.Active.RemoveItem("ByAppearance");
            showInDocumentAction.SelectedItem = showInDocumentAction.Items.First(item => ((MailMergeDataInfo)item.Data).DisplayName == FollowUp);
            showInDocumentAction.DoExecute(showInDocumentAction.SelectedItem);
            showInDocumentAction.Active["ByAppearance"] = false;
        }

        protected override void OnActivated() {
            base.OnActivated();
            refundAction.Enabled[nameof(FollowUpController)] = ObjectSpace.GetObjectsQuery<RichTextMailMergeData>().Any(data => data.Name == FollowUp);
        }

        public FollowUpController() {
            refundAction = new SimpleAction(this, FollowUp, PredefinedCategory.Edit) {
                ImageName = "ThankYouNote",
                SelectionDependencyType = SelectionDependencyType.RequireSingleObject,
                PaintStyle = ActionItemPaintStyle.Image,
            };
            refundAction.Executed += EditInvoiceActionOnExecuted;
        }
    }
}
