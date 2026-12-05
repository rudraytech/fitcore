using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Authentication.Commands;
using FitCore.Application.Features.Authentication.Dtos;
using MediatR;

namespace FitCore.Application.Features.Authentication.Handlers
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, AuthResponse>
    {
        private readonly IAuthenticationService _authenticationService;

        public RegisterUserCommandHandler(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        public async Task<AuthResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            return await _authenticationService.RegisterAsync(request.FirstName, request.LastName, request.Email, request.Password, request.Role, request.GymId, request.BranchId, cancellationToken);
        }
    }
}
