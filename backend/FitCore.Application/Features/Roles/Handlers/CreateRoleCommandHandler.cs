using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Roles.Commands;
using MediatR;

namespace FitCore.Application.Features.Roles.Handlers
{
    public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, Guid>
    {
        private readonly IRoleService _roleService;

        public CreateRoleCommandHandler(IRoleService roleService)
        {
            _roleService = roleService;
        }

        public async Task<Guid> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            var name = request.Name?.Trim();

            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidOperationException("Role name is required.");

            if (name.Length > 100)
                throw new InvalidOperationException("Role name cannot exceed 100 characters.");

            if (await _roleService.RoleExistsAsync(name, cancellationToken))
                throw new InvalidOperationException("Role already exists.");

            return await _roleService.CreateRoleAsync(name, cancellationToken);
        }
    }
}
