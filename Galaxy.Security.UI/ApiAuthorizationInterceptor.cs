using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
namespace Galaxy.Security.UI
{
    public class ApiAuthorizationInterceptor : AuthorizationMessageHandler
    {
        public ApiAuthorizationInterceptor(IAccessTokenProvider provider, NavigationManager navigation) : base(provider, navigation)
        {
            ConfigureHandler(
                authorizedUrls: new[] { "https://localhost:7086" },
                scopes: new[] { "openid", "profile" }
            );
        }
    }
}
