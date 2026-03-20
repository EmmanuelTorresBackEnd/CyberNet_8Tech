using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Authorization;
using CyberNet.Application.Interfaces;

namespace CyberNet.Client.Auth
{
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        private readonly IIdentityService _identityService;

        public CustomAuthStateProvider(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, "OPERATOR"),
                new Claim(ClaimTypes.Role, "User")
            }, "CustomAuth");

            var user = new ClaimsPrincipal(identity);
            return Task.FromResult(new AuthenticationState(user));
        }
    }
}
