using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Authentication.Dtos;
using FitCore.Domain.Entities;
using FitCore.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Infrastructure.Identity
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly FitCoreDbContext _fitCoreDbContext;
        private readonly JwtTokenService _jwtTokenService;
        private readonly JwtSettings _jwtSettings;

        private static readonly string[] AllowedRoles =
        {
            "Admin",
            "Receptionist",
            "Trainer",
            "Member",
            "Accountant"
        };
        public AuthenticationService(UserManager<ApplicationUser> userManager, FitCoreDbContext fitCoreDbContext, JwtTokenService jwtTokenService, JwtSettings jwtSettings)
        {
            _userManager = userManager;
            _fitCoreDbContext = fitCoreDbContext;
            _jwtTokenService = jwtTokenService;
            _jwtSettings = jwtSettings;
        }

        public async Task<CurrentUserDto> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user != null && !user.IsActive)
            throw new UnauthorizedAccessException("User not found");

            return new CurrentUserDto
            {
                UserId = user!.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                GymId = user.GymId,
                BranchId = user.BranchId,
                Roles = await _userManager.GetRolesAsync(user)
            };
        }

        public async Task<AuthResponse> LoginAsync(string email, string password, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null || !user.IsActive || await _userManager.IsLockedOutAsync(user) || !await _userManager.CheckPasswordAsync(user, password))
            {
                if (user != null && user.IsActive)
                {
                    await _userManager.AccessFailedAsync(user);
                }
                throw new UnauthorizedAccessException("Invalid email or password");
            }
            await _userManager.ResetAccessFailedCountAsync(user);
            user.LastLoginAtUtc = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);
            return await CreateSessionAsync(user, cancellationToken);
        }

        private async Task<AuthResponse> CreateSessionAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            var (accessToken, expiresAt) = await _jwtTokenService.GenerateAccessTokenAsync(user, _userManager);
            var refreshToken = JwtTokenService.GenerateRefreshToken();
            _fitCoreDbContext.RefreshTokens.Add(new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                TokenHash = JwtTokenService.HashRefreshToken(refreshToken),
                CreatedAtUtc = DateTime.UtcNow,
                ExpiresAtUtc = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays)
            });
            await _fitCoreDbContext.SaveChangesAsync(cancellationToken);
            return new AuthResponse
            {
                UserId = user.Id,
                FullName = string.Join(" ", new[] { user.FirstName, user.LastName }.Where(x => !string.IsNullOrWhiteSpace(x))),
                Email = user.Email ?? string.Empty,
                GymId = user.GymId,
                BranchId = user.BranchId,
                Roles = await _userManager.GetRolesAsync(user),
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiresAtUtc = expiresAt
            };
        }

        public async Task<AuthResponse> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
        {
            var hash = JwtTokenService.HashRefreshToken(refreshToken);

            var stored = await _fitCoreDbContext.RefreshTokens
                .FirstOrDefaultAsync(x => x.TokenHash == hash,
                    cancellationToken);

            if (stored == null || !stored.IsActive)
                throw new UnauthorizedAccessException("Refresh token is invalid or expired.");

            var user = await _userManager.FindByIdAsync(stored.UserId.ToString());

            if (user == null || !user.IsActive)
                throw new UnauthorizedAccessException("User account is unavailable.");

            // Rotate the refresh token in the same database transaction.
            await using var transaction =
                await _fitCoreDbContext.Database.BeginTransactionAsync(cancellationToken);

            stored.RevokedAtUtc = DateTime.UtcNow;

            var response = await CreateSessionAsync(user, cancellationToken);

            stored.ReplacedByTokenHash = JwtTokenService.HashRefreshToken(response.RefreshToken);

            await _fitCoreDbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return response;
        }

        public async Task<AuthResponse> RegisterAsync(string firstName, string lastName, string email, string password, string role, Guid gymId, Guid branchId, CancellationToken cancellationToken)
        {
            if (!AllowedRoles.Contains(role, StringComparer.OrdinalIgnoreCase))
                throw new InvalidOperationException("Invalid user role");

            var gymExists = await _fitCoreDbContext.Set<Gym>()
                .AnyAsync(x => x.ID == gymId, cancellationToken);

            var branchExist = await _fitCoreDbContext.Set<Branch>()
                .AnyAsync(x => x.ID == branchId && x.GymId == gymId, cancellationToken);
            if (!gymExists || !branchExist)
                throw new InvalidOperationException("The selected gym or branch does not exist.");

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                GymId = gymId,
                BranchId = branchId,
                IsActive = true,
                EmailConfirmed = false
            };
            var result = await _userManager.CreateAsync(user);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(string.Join("; ", result.Errors.Select(x => x.Description)));
            }
            var roleResult = await _userManager.AddToRolesAsync(user, new[] { role });
            if (!roleResult.Succeeded)
            {
                // Roll back user creation if role assignment fails
                await _userManager.DeleteAsync(user);

                throw new InvalidOperationException(string.Join("; ", roleResult.Errors.Select(x => x.Description)));
            }
            return await CreateSessionAsync(user, cancellationToken);
        }

        public async Task RevokeAsync(string refreshToken, CancellationToken cancellationToken)
        {
            var hash = JwtTokenService.HashRefreshToken(refreshToken);
            var stored = await _fitCoreDbContext.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == hash, cancellationToken);

            if (stored == null || stored.IsRevoked)
                return;

            stored.RevokedAtUtc = DateTime.UtcNow;
            await _fitCoreDbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
