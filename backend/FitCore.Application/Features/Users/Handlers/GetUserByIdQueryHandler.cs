using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Users.DTOs;
using FitCore.Application.Features.Users.Queries;
using MediatR;

namespace FitCore.Application.Features.Users.Handlers
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto?>
    {
        private readonly IUserManagementService _service;

        public GetUserByIdQueryHandler(IUserManagementService service)
        {
            _service = service;
        }

        public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetUserByIdAsync(request.Id, cancellationToken);
        }
    }
}
