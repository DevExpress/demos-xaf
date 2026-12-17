using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using DevExpress.AIIntegration;
using DevExpress.AIIntegration.Extensions;
using DevExpress.Data.Filtering;
using DevExpress.DataAccess.ExpressionEditor;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.AI.Controllers;
using DevExpress.ExpressApp.AI.Services;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.Utils;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using MainDemo.Module.BusinessObjects;
using Microsoft.Extensions.DependencyInjection;

namespace MainDemo.Module.Controllers.AI;

public class DataQueryAIToolsController : AIToolsControllerBase {
    private string GetTypeCaption(Type type) {
        if(type != null) {
            return Application.Model.BOModel.FindClass(type)?.Caption ?? CaptionHelper.ConvertCompoundName(type.Name);
        }
        return CaptionHelper.NoneValue;
    }
    private string GetRolesMarkdown(IEnumerable<PermissionPolicyRole> roles) {
        StringBuilder text = new StringBuilder();
        foreach(var role in roles) {
            text.AppendLine($"**Type permissions for role: {ChatMarkdownRenderer.EscapeText(role.Name)}**");
            text.AppendLine();
            if(role.IsAdministrative) {
                text.AppendLine("All allowed by default");
                text.AppendLine();
                continue;
            }
            text.AppendLine("| Type | Read | Write |");
            text.AppendLine("|---|---|---|");
            foreach(var permission in role.TypePermissions) {
                text.AppendLine($"| {ChatMarkdownRenderer.EscapeText(GetTypeCaption(permission.TargetType))} | {permission.ReadState?.ToString() ?? "-"} | {permission.WriteState?.ToString() ?? "-"} |");
            }
            text.AppendLine();
        }
        return text.ToString();
    }

    [AIIntegrationTool]
    [Description("Get security roles with permissions available in application. Result is Markdown. Show it to the user unchanged.")]
    public async Task<string> GetRoles(
        [Description("Natural-language description of the filter, e.g. Name is 'Users'. Empty if all roles should be returned.")]
            string filter,
        CancellationToken cancellationToken = default) {

        CriteriaOperator criteriaOperator = await Application.ServiceProvider.GetRequiredService<IPromptToCriteriaService>().PromptToCriteriaAsync(Application.TypesInfo.FindTypeInfo(typeof(PermissionPolicyRole)), filter, cancellationToken: cancellationToken);
        using var objectSpace = Application.CreateObjectSpace(typeof(PermissionPolicyRole));
        var roles = objectSpace.GetObjects<PermissionPolicyRole>(criteriaOperator);
        objectSpace.SetTopReturnedObjectsCount(roles, 10);

        return GetRolesMarkdown(roles);
    }

    [AIIntegrationTool]
    [Description("Get currently logged user ID")]
    public object GetCurrentUserId() {
        return Application.ServiceProvider.GetRequiredService<ISecurityStrategyBase>().UserId;
    }

    [AIIntegrationTool]
    [Description("Get user permissions. Result is Markdown. Show it to the user unchanged.")]
    public string GetUserPermissions(
        [Description("ID of the user to get permissions for (e.g. based on GetCurrentUserId result)")]
            Guid userId) {
        using var objectSpace = Application.CreateObjectSpace(typeof(ApplicationUser));
        ApplicationUser user = objectSpace.GetObjectByKey<ApplicationUser>(userId)
            ?? throw new ArgumentException($"Couldn't find the user '{userId}'.", nameof(userId));
        return GetRolesMarkdown(user.Roles);
    }
}
