using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace FitCore.Infrastructure.Identity;

public class JwtTokenService
{
    private readonly JwtSettings _jwtSettings;

    public JwtTokenService(JwtSettings jwtSettings)
    {
        _jwtSettings = jwtSettings;

        byte[] secretBytes;

        try
        {
            secretBytes = Convert.FromBase64String(_jwtSettings.SecretKey);
        }
        catch (FormatException)
        {
            throw new InvalidOperationException("JWT SecretKey must be a valid Base64 string.");
        }

        if (secretBytes.Length < 32)
        {
            throw new InvalidOperationException("JWT SecretKey must contain at least 32 bytes.");
        }
    }

    public async Task<(string Token, DateTime ExpiresAtUtc)>
        GenerateAccessTokenAsync(ApplicationUser user, UserManager<ApplicationUser> userManager)
    {
        var roles = await userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(ClaimTypes.Name, user.UserName ?? user.Email ?? string.Empty),
            new("firstName", user.FirstName ?? string.Empty),
            new("lastName", user.LastName ?? string.Empty)
        };

        if (user.GymId.HasValue)
            claims.Add(new Claim("gymId", user.GymId.Value.ToString()));

        if (user.BranchId.HasValue)
            claims.Add(new Claim("branchId", user.BranchId.Value.ToString()));

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        // Decode Base64 secret
        var keyBytes = Convert.FromBase64String(_jwtSettings.SecretKey);

        // Diagnostic fingerprint (never log the actual secret)
        var fingerprint = Convert.ToHexString(SHA256.HashData(keyBytes));

        Console.WriteLine($"JWT GENERATION KEY: {fingerprint}");

        var key = new SymmetricSecurityKey(keyBytes);

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expires = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: expires,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expires);
    }

    public static string GenerateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    }

    public static string HashRefreshToken(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));

        return Convert.ToHexString(hash);
    }
}
