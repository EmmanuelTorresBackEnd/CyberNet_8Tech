namespace CyberNet.Application.Interfaces
{
    public interface IIdentityService
    {
        bool IsAuthenticated { get; }
        string? CurrentUserId { get; }
        string? CurrentUsername { get; }
        Task<bool> LoginAsync(string username, string password);
        Task LogoutAsync();
        event Action<bool>? AuthenticationChanged;
    }
}
