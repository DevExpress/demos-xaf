using Aqua.EnumerableExtensions;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Office;
using OutlookInspiredDemo.Module.BusinessObjects;
using static OutlookInspiredDemo.Module.DatabaseUpdate.Updater;

namespace OutlookInspiredDemo.Module.Features.Employees {
    public class MailMergeController : ObjectViewController<ObjectView, Employee> {
        private RichTextShowInDocumentControllerBase textShowInDocumentController;

        protected override void OnDeactivated() {
            base.OnDeactivated();
            if(textShowInDocumentController is not null) {
                textShowInDocumentController.ShowInDocumentAction.ItemsChanged -= ShowInDocumentActionOnItemsChanged;
            }
        }
        protected override void OnActivated() {
            base.OnActivated();
            textShowInDocumentController = Frame.GetController<RichTextShowInDocumentControllerBase>();
            if(textShowInDocumentController is not null) {
                textShowInDocumentController.ShowInDocumentAction.ItemsChanged += ShowInDocumentActionOnItemsChanged;
            }
        }
        private void ShowInDocumentActionOnItemsChanged(object sender, ItemsChangedEventArgs e) {
            if(e.ChangedItemsInfo.All(pair => pair.Value == ChoiceActionItemChangesType.ItemsAdd)) {
                var items = ((SingleChoiceAction)sender).Items;
                foreach(var item in items) {
                    item.ImageName = ((MailMergeDataInfo)item.Data).DisplayName switch {
                        MonthAward => "EmployeeQuickAward",
                        ProbationNotice => "EmployeeQuickProbationNotice",
                        ServiceExcellence => "EmployeeQuickExellece",
                        ThankYouNote => "ThankYouNote",
                        WelcomeToDevAV => "EmployeeQuickWelcome",
                        _ => item.ImageName
                    };
                }
            }
        }
    }
}
