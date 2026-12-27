using BE_DotNet8.DTOs.Auth;

namespace BE_DotNet8.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default);

        Task<UserProfileDto?> GetProfileAsync(int userId, CancellationToken ct = default);
    }
}
