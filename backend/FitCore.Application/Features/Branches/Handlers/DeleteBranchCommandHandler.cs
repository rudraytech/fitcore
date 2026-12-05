using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Branches.Commands;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitCore.Application.Features.Branches.Handlers
{
    public class DeleteBranchCommandHandler : IRequestHandler<DeleteBranchCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public DeleteBranchCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeleteBranchCommand request, CancellationToken cancellationToken)
        {
            var branch = await _context.Branches
            .FirstOrDefaultAsync(x => x.ID == request.Id, cancellationToken);

            if (branch == null)
                throw new KeyNotFoundException("Branch not found.");

            branch.IsActive = false;
            branch.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return true;

        }
    }
}
