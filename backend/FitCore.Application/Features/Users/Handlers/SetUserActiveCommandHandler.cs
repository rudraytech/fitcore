using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Users.Commands;
using MediatR;

namespace FitCore.Application.Features.Users.Handlers
{
    public class SetUserActiveCommandHandler : IRequestHandler<SetUserActiveCommand, bool>
    {
        private readonly IUserManagementService _service;

        public SetUserActiveCommandHandler(IUserManagementService service)
        {
            _service = service;
        }

        public async Task<bool> Handle(SetUserActiveCommand request, CancellationToken cancellationToken)
        {
            return await _service.SetUserActiveAsync(request.Id, request.IsActive, request.GymId, request.BranchId, request.IsSuperAdmin, cancellationToken);
        }
    }
}
