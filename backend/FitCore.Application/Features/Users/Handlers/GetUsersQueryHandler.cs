using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Users.DTOs;
using FitCore.Application.Features.Users.Queries;
using MediatR;

namespace FitCore.Application.Features.Users.Handlers
{
    public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, List<UserDto>>
    {
        private readonly IUserManagementService _service;

        public GetUsersQueryHandler(IUserManagementService service)
        {
            _service = service;
        }

        public async Task<List<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetUsersAsync(request.GymId, request.BranchId, request.IncludeInactive, cancellationToken);
        }
    }
}
