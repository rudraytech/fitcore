using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Authentication.Commands;
using FitCore.Application.Features.Authentication.Dtos;
using MediatR;

namespace FitCore.Application.Features.Authentication.Handlers
{
    public class AuthenticationHandlers : IRequestHandler<LoginCommand, AuthResponse>
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationHandlers(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            return await _authenticationService.LoginAsync(request.Email, request.Password, cancellationToken);
        }
    }
}
