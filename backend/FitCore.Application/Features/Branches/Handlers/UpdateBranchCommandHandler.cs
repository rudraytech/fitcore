using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Branches.Commands;
using FitCore.Application.Features.Branches.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Branches.Handlers
{
    public class UpdateBranchCommandHandler : IRequestHandler<UpdateBranchCommand, BranchDto>
    {
        private readonly IApplicationDbContext _context;

        public UpdateBranchCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<BranchDto> Handle(UpdateBranchCommand request, CancellationToken cancellationToken)
        {
            var branch = await _context.Branches
            .FirstOrDefaultAsync(x => x.ID == request.Id, cancellationToken);

            if (branch == null)
                throw new KeyNotFoundException("Branch not found.");

            var name = request.Name.Trim();
            var code = request.Code.Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Branch name and code are required.");

            var duplicate = await _context.Branches.AnyAsync(
                x => x.ID != request.Id &&
                     x.GymId == branch.GymId &&
                     x.Code == code,
                cancellationToken);

            if (duplicate)
                throw new InvalidOperationException("Branch code already exists.");

            if (request.CountryId.HasValue &&
                !await _context.Countries.AnyAsync(
                    x => x.ID == request.CountryId.Value && x.IsActive,
                    cancellationToken))
                throw new ArgumentException("Invalid or inactive country.");

            if (request.StateId.HasValue &&
                (!request.CountryId.HasValue ||
                 !await _context.States.AnyAsync(
                     x => x.ID == request.StateId.Value &&
                          x.CountryId == request.CountryId.Value &&
                          x.IsActive,
                     cancellationToken)))
                throw new ArgumentException("Invalid state for the selected country.");

            if (request.CityId.HasValue &&
                (!request.StateId.HasValue ||
                 !await _context.Cities.AnyAsync(
                     x => x.ID == request.CityId.Value &&
                          x.StateId == request.StateId.Value &&
                          x.IsActive,
                     cancellationToken)))
                throw new ArgumentException("Invalid city for the selected state.");

            branch.Name = name;
            branch.Code = code;
            branch.Description = request.Description;
            branch.Email = request.Email;
            branch.PhoneNumber = request.PhoneNumber;
            branch.CountryId = request.CountryId;
            branch.StateId = request.StateId;
            branch.CityId = request.CityId;
            branch.Address = request.Address;
            branch.PostalCode = request.PostalCode;
            branch.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return new BranchDto
            {
                Id = branch.ID,
                GymId = branch.GymId,
                Name = branch.Name,
                Code = branch.Code,
                Description = branch.Description,
                Email = branch.Email,
                PhoneNumber = branch.PhoneNumber,
                CountryId = branch.CountryId,
                StateId = branch.StateId,
                CityId = branch.CityId,
                Address = branch.Address,
                PostalCode = branch.PostalCode,
                IsActive = branch.IsActive,
                CreatedAtUtc = branch.CreatedAtUtc
            };

        }
    }
}
