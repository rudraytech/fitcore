using FitCore.Application.Features.Authentication.Dtos;
using MediatR;

namespace FitCore.Application.Features.Authentication.Commands
{
    public record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;
}
