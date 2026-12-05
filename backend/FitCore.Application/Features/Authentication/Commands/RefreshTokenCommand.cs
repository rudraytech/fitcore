using FitCore.Application.Features.Authentication.Dtos;
using MediatR;

namespace FitCore.Application.Features.Authentication.Commands
{
    public record RefreshTokenCommand(string RefreshToken) : IRequest<AuthResponse>;
}
