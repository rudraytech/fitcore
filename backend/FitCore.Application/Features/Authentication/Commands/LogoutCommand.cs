using MediatR;

namespace FitCore.Application.Features.Authentication.Commands
{
    public record LogoutCommand(string RefreshToken) : IRequest<Unit>;
}
