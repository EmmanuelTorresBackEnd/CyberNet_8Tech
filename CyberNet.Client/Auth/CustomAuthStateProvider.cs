using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using CyberNet.Application.Interfaces;

namespace CyberNet.Client.Auth
{
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        private readonly IIdentityService _identityService;

        public CustomAuthStateProvider(IIdentityService identityService)
        {
            _identityService = identityService;
            _identityService.AuthenticationChanged += OnAuthenticationChanged;
        }

        private void OnAuthenticationChanged(bool isAuthenticated)
        {
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            if (_identityService.IsAuthenticated)
            {
                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, _identityService.CurrentUsername ?? ""),
                    new Claim(ClaimTypes.NameIdentifier, _identityService.CurrentUserId ?? "")
                };
                var identity = new ClaimsIdentity(claims, "custom");
                return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity)));
            }

            return Task.FromResult(new AuthenticationState(new ClaimsPrincipal()));
        }
    }
}
