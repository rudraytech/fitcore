using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Users.Commands;
using FitCore.Application.Features.Users.DTOs;
using MediatR;

namespace FitCore.Application.Features.Users.Handlers
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
    {
        private readonly IUserManagementService _service;

        public UpdateUserCommandHandler(IUserManagementService service)
        {
            _service = service;
        }

        public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            return await _service.UpdateUserAsync(request.Id, request.Request, request.GymId, request.BranchId, request.IsSuperAdmin, cancellationToken);
        }
    }
}
