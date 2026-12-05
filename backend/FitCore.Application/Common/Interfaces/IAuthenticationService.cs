using FitCore.Application.Features.Authentication.Dtos;

namespace FitCore.Application.Common.Interfaces
{
    public interface IAuthenticationService
    {
        Task<AuthResponse> LoginAsync(string email, string password, CancellationToken cancellationToken);
        Task<AuthResponse> RegisterAsync(
                string firstName,
                string lastName,
                string email,
                string password,
                string role,
                Guid gymId,
                Guid branchId,
                CancellationToken cancellationToken);
        Task<AuthResponse> RefreshAsync(string refreshToken, CancellationToken cancellationToken);
        Task RevokeAsync(string refreshToken, CancellationToken cancellationToken);
        Task<CurrentUserDto> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken);
    }
}
