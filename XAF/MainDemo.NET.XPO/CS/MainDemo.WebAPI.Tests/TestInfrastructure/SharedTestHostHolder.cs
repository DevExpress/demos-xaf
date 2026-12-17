using DevExpress.Data.Filtering;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.Utils;
using MainDemo.Blazor.Server;
using MainDemo.Module.BusinessObjects;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace MainDemo.WebAPI.TestInfrastructure;

[CollectionDefinition("SharedTestHost")]
public class TestHostCollection : ICollectionFixture<SharedTestHostHolder>;

public class SharedTestHostHolder : WebApplicationFactory<Program> {
    protected override void ConfigureWebHost(IWebHostBuilder builder) {
        builder.UseEnvironment(Environments.Development);
        builder.ConfigureAppConfiguration((_, config) => {
            config.Sources.Clear();
            config.AddJsonFile("appsettings.json");
            config.AddEnvironmentVariables();
        });
        builder.ConfigureServices(services => {
            services.PostConfigure<SecurityOptions>(options => {
                options.Events.OnCustomizeSecurityCriteriaOperator += context => {
                    Guard.ArgumentNotNull(context.ServiceProvider, nameof(context.ServiceProvider));
                    var security = context.ServiceProvider.GetRequiredService<ISecurityStrategyBase>();
                    Guard.ArgumentNotNull(security, nameof(ISecurityStrategyBase));
                    if(context.Operator is FunctionOperator functionOperator) {
                        if(functionOperator.Operands.Count == 1 &&
                           "MyCustomCurrentUserId".Equals((functionOperator.Operands[0] as ConstantValue)?.Value?.ToString(), StringComparison.InvariantCultureIgnoreCase)) {
                            context.Result = new ConstantValue(((ApplicationUser)context.Security.User)?.Oid ?? Guid.NewGuid());
                        }
                    }
                };
            });
        });
    }
}
