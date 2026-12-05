using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Members.Commands.DeactivateMember;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Members.Handlers
{
    public class DeleteMemberHandler : IRequestHandler<DeleteMemberCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public DeleteMemberHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeleteMemberCommand request, CancellationToken cancellationToken)
        {
            var member = await _context.Members.FirstOrDefaultAsync(
                x => x.ID == request.Id &&
                     x.GymId == request.GymId &&
                     (!request.BranchId.HasValue ||
                      x.BranchId == request.BranchId.Value),
                cancellationToken);

            if (member == null)
                return false;

            // Deactivate instead of physically deleting member history.
            member.IsActive = false;

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
