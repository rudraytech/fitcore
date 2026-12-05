using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Branches.Commands;
using FitCore.Application.Features.Branches.DTOs;
using FitCore.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Branches.Handlers
{
    public class CreateBranchCommandHandler : IRequestHandler<CreateBranchCommand, BranchDto>
    {
        private readonly IApplicationDbContext _context;

        public CreateBranchCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<BranchDto> Handle(CreateBranchCommand request, CancellationToken cancellationToken)
        {
            var name = request.Name.Trim();
            var code = request.Code.Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException("Branch name and code are required.");
            }

            var gym = await _context.Gyms
                .FirstOrDefaultAsync(
                    x => x.ID == request.GymId && !x.IsDeleted,
                    cancellationToken);

            if (gym == null)
                throw new KeyNotFoundException("Gym not found or inactive.");

            var duplicate = await _context.Branches.AnyAsync(
                x => x.GymId == request.GymId && x.Code == code,
                cancellationToken);

            if (duplicate)
                throw new InvalidOperationException("This branch code already exists for the selected gym.");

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

            var branch = new Branch
            {
                GymId = request.GymId,
                Name = name,
                Code = code,
                Description = request.Description,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                CountryId = request.CountryId,
                StateId = request.StateId,
                CityId = request.CityId,
                Address = request.Address,
                PostalCodeId = request.PostalCodeId!.Value
            };

            _context.Branches.Add(branch);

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
