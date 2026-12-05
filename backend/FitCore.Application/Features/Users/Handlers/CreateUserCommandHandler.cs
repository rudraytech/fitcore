using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Users.Commands;
using FitCore.Application.Features.Users.DTOs;
using MediatR;

namespace FitCore.Application.Features.Users.Handlers
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
    {
        private readonly IUserManagementService _service;

        public CreateUserCommandHandler(IUserManagementService service)
        {
            _service = service;
        }

        public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            return await _service.CreateUserAsync(request.Request, request.GymId, request.BranchId, cancellationToken);
        }
    }
}
