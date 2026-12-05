using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Authentication.Dtos;
using FitCore.Application.Features.Authentication.Queries;
using MediatR;

namespace FitCore.Application.Features.Authentication.Handlers
{
    public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, CurrentUserDto>
    {
        private readonly IAuthenticationService _authenticationService;

        public GetCurrentUserQueryHandler(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        public async Task<CurrentUserDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
        {
            return await _authenticationService.GetCurrentUserAsync(request.UserId, cancellationToken);
        }
    }
}
