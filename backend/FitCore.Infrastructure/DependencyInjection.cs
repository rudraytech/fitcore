
using System.Security.Cryptography;
using FitCore.Application.Common.Interfaces;
using FitCore.Infrastructure.Identity;
using FitCore.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace FitCore.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // 1. Database
        services.AddDbContext<FitCoreDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // 2. Application DbContext
        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<FitCoreDbContext>());

        // 3. JWT Settings
        var jwtSettings = configuration.GetSection("JwtSettings").Get<JwtSettings>() ?? throw new InvalidOperationException("JwtSettings configuration is missing.");

        byte[] secretBytes;

        try
        {
            secretBytes = Convert.FromBase64String(jwtSettings.SecretKey);
        }
        catch (FormatException)
        {
            throw new InvalidOperationException("JWT SecretKey must be valid Base64.");
        }

        if (secretBytes.Length < 32)
        {
            throw new InvalidOperationException("JWT SecretKey must contain at least 32 bytes.");
        }

        // Diagnostic fingerprint
        var fingerprint = Convert.ToHexString(SHA256.HashData(secretBytes));

        Console.WriteLine($"JWT VALIDATION KEY: {fingerprint}");

        services.AddSingleton(jwtSettings);

        // 4. Identity
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.User.RequireUniqueEmail = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        }).AddRoles<IdentityRole<Guid>>().AddEntityFrameworkStores<FitCoreDbContext>().AddSignInManager().AddDefaultTokenProviders();

        // 5. JWT Authentication
        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = jwtSettings.Issuer,
                        ValidAudience = jwtSettings.Audience,

                        IssuerSigningKey = new SymmetricSecurityKey(secretBytes),

                        ClockSkew = TimeSpan.FromSeconds(30),

                        NameClaimType = System.Security.Claims.ClaimTypes.Name,

                        RoleClaimType = System.Security.Claims.ClaimTypes.Role
                    };

                // Log authentication failures for diagnosis
                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        Console.WriteLine($"JWT AUTHENTICATION FAILED: " + context.Exception.GetType().Name);

                        Console.WriteLine($"JWT ERROR: {context.Exception.Message}");

                        return Task.CompletedTask;
                    }
                };
            });

        // 6. Authorization
        services.AddAuthorization();
        services.AddHttpContextAccessor();

        // 7. Authentication Services
        services.AddScoped<JwtTokenService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IUserManagementService, UserManagementService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IRoleService, RoleService>();

        return services;
    }
}
