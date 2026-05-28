using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Blazor.Editors;
using DevExpress.ExpressApp.Utils;
using OutlookInspiredDemo.Blazor.Server.Components;
using OutlookInspiredDemo.Module.Attributes;
using OutlookInspiredDemo.Module.BusinessObjects;

namespace OutlookInspiredDemo.Blazor.Server.Controllers {
    public class EmployeeEvaluationsController : ObjectViewController<ListView, Evaluation> {
        protected override void OnViewControlsCreated() {
            base.OnViewControlsCreated();
            if(View.Id == Evaluation.EmployeeEvaluationsChildListView && View.Editor is DxGridListEditor editor) {
                var columnWrapper = editor.Columns.First(model => model.FieldName == nameof(Evaluation.ID));
                columnWrapper.DxGridDataColumnModel.HeaderCaptionTemplate = _ => _ => { };
                columnWrapper.DxGridDataColumnModel.CellDisplayTemplate = context => {
                    var evaluation = (Evaluation)context.DataItem;
                    var memberInfo = ((IObjectSpaceLink)context.DataItem).ObjectSpace.TypesInfo.FindTypeInfo(typeof(Evaluation)).FindMember(context.DataColumn.FieldName);
                    var fontSizeDeltaAttribute = memberInfo.FindAttribute<FontSizeDeltaAttribute>();
                    return EmployeeEvaluationColumnTemplate.Create(
                        subject: evaluation.Subject,
                        raiseImage: ImageLoader.Instance.GetEnumValueImageName(evaluation.Raise),
                        bonusImage: ImageLoader.Instance.GetEnumValueImageName(evaluation.Bonus),
                        evaluation.Description,
                        style: fontSizeDeltaAttribute?.Style(),
                        manager: evaluation.Manager.FullName);
                };
            }
        }
    }
}
