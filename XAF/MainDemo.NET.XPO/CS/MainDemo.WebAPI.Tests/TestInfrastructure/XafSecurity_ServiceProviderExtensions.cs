using System.Security.Claims;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.Security.Authentication.Internal;
using MainDemo.Module.BusinessObjects;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace MainDemo.WebAPI.TestInfrastructure {
    public static class XafSecurity_ServiceProviderExtensions {
        public static void Authenticate(this IServiceProvider serviceProvider, string userName) {
            using var nonSecuredOS = serviceProvider.GetRequiredService<INonSecuredObjectSpaceFactory>().CreateNonSecuredObjectSpace<ApplicationUser>();
            var serviceUser = nonSecuredOS.FirstOrDefault<ApplicationUser>(user => user.UserName == userName);
            ArgumentNullException.ThrowIfNull(serviceUser);

            string userKey = nonSecuredOS.GetKeyValueAsString(serviceUser);
            var xafIdentityCreator = serviceProvider.GetRequiredService<IStandardAuthenticationIdentityCreator>();
            var principal = new ClaimsPrincipal(xafIdentityCreator.CreateIdentity(userKey, ((ISecurityUser)serviceUser).UserName, null));
            ((IPrincipalProviderInitializer)serviceProvider.GetRequiredService<IPrincipalProvider>()).SetUser(principal);

            var securityStrategy = serviceProvider.GetRequiredService<ISecurityStrategyBase>();
            serviceProvider.GetRequiredService<ISecurityProvider>().GetSecurity();

            Assert.True(securityStrategy.IsAuthenticated);
            Assert.Equal(securityStrategy.UserName, userName);
        }
    }
}
