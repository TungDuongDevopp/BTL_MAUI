using NganSach.Core.DTOs.Auth;

namespace NganSach.Core.Interfaces.Usecases
{
    public interface IAuthService
    {
        Task<AuthResponse?> LoginAsync(string username, string password);
    }

}
