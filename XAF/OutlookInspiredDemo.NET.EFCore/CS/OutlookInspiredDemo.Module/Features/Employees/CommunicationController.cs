using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Templates;
using OutlookInspiredDemo.Module.BusinessObjects;

namespace OutlookInspiredDemo.Module.Features.Employees {
    public class CommunicationController : ObjectViewController<ObjectView, Employee> {
        public CommunicationController() {
            var homePhoneAction = new SimpleAction(this,
                id: nameof(Employee.HomePhone),
                category: nameof(Employee.HomePhone),
                execute: (_, _) => {
                    if(ViewCurrentObject != null)
                        Application.ShowViewStrategy.ShowMessage($"Call {ViewCurrentObject.HomePhone}");
                }) {
                ImageName = "icon-home-phone-16",
                PaintStyle = ActionItemPaintStyle.Image
            };

            var emailAction = new SimpleAction(this,
                id: nameof(Employee.Email),
                category: nameof(Employee.Email),
                execute: (_, _) => {
                    if(ViewCurrentObject != null)
                        Application.ShowViewStrategy.ShowMessage($"Email {ViewCurrentObject.Email}");
                }) {
                ImageName = "icon-email-16",
                PaintStyle = ActionItemPaintStyle.Image
            };
        }
    }
}
