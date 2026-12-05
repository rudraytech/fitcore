using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.GymGroups.Commands;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.GymGroups.Handlers
{
    public class DeleteGymGroupCommandHandler : IRequestHandler<DeleteGymGroupCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public DeleteGymGroupCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeleteGymGroupCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.Gyms
            .FirstOrDefaultAsync(x => x.ID == request.Id, cancellationToken);

            if (entity == null)
                throw new KeyNotFoundException("Gym group not found.");

            var hasActiveGyms = await _context.Gyms.AnyAsync(
                x => x.ID == request.Id && x.IsDeleted,
                cancellationToken);

            if (hasActiveGyms)
                throw new InvalidOperationException(
                    "Deactivate or move all active gyms before deactivating this group.");

            entity.IsDeleted = true;
            entity.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
