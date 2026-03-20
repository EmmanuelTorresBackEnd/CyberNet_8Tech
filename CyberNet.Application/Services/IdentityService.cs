using CyberNet.Application.Interfaces;

namespace CyberNet.Application.Services
{
    public class IdentityService : IIdentityService
    {
        private bool _isAuthenticated = false;
        private string? _currentUserId;
        private string? _currentUsername;

        public bool IsAuthenticated => _isAuthenticated;
        public string? CurrentUserId => _currentUserId;
        public string? CurrentUsername => _currentUsername;

        public event Action<bool>? AuthenticationChanged;

        public Task<bool> LoginAsync(string username, string password)
        {
            // Simulação de login - em produção, validar contra API
            if (!string.IsNullOrWhiteSpace(username))
            {
                _isAuthenticated = true;
                _currentUserId = Guid.NewGuid().ToString();
                _currentUsername = username;
                AuthenticationChanged?.Invoke(true);
                return Task.FromResult(true);
            }
            
            return Task.FromResult(false);
        }

        public Task LogoutAsync()
        {
            _isAuthenticated = false;
            _currentUserId = null;
            _currentUsername = null;
            AuthenticationChanged?.Invoke(false);
            return Task.CompletedTask;
        }
    }
}
