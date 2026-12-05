using FitCore.Application.Common.Interfaces;
using FitCore.Application.Masters.Commands;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Masters.Handlers
{
    public class DeleteLocationMasterHandler : IRequestHandler<DeleteLocationMasterCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public DeleteLocationMasterHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeleteLocationMasterCommand request, CancellationToken cancellationToken)
        {
            switch (request.Type)
            {
                case LocationMasterType.Country:
                    {
                        var entity = await _context.Countries
                            .FirstOrDefaultAsync(x => x.ID == request.Id,
                                cancellationToken)
                            ?? throw new KeyNotFoundException("Country not found.");

                        entity.IsActive = false;
                        break;
                    }

                case LocationMasterType.State:
                    {
                        var entity = await _context.States
                            .FirstOrDefaultAsync(x => x.ID == request.Id,
                                cancellationToken)
                            ?? throw new KeyNotFoundException("State not found.");

                        entity.IsActive = false;
                        break;
                    }

                case LocationMasterType.City:
                    {
                        var entity = await _context.Cities
                            .FirstOrDefaultAsync(x => x.ID == request.Id,
                                cancellationToken)
                            ?? throw new KeyNotFoundException("City not found.");

                        entity.IsActive = false;
                        break;
                    }

                case LocationMasterType.PostalCode:
                    {
                        var entity = await _context.PostalCodes
                            .FirstOrDefaultAsync(x => x.ID == request.Id,
                                cancellationToken)
                            ?? throw new KeyNotFoundException("Postal code not found.");

                        entity.IsActive = false;
                        break;
                    }

                default:
                    throw new ArgumentOutOfRangeException(nameof(request.Type));
            }

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
