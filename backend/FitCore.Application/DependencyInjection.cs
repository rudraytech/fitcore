using FitCore.Application.Features.Authentication.Handlers;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace FitCore.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        var applicationAssembly = typeof(AuthenticationHandlers).Assembly;

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(applicationAssembly));

        services.AddValidatorsFromAssembly(applicationAssembly);

        return services;
    }
}
