using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.GymGroups.Commands;
using FitCore.Application.Features.GymGroups.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.GymGroups.Handlers
{
    public class UpdateGymGroupCommandHandler : IRequestHandler<UpdateGymGroupCommand, GymGroupDto>
    {
        private readonly IApplicationDbContext _context;

        public UpdateGymGroupCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<GymGroupDto> Handle(UpdateGymGroupCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.Gyms
            .FirstOrDefaultAsync(x => x.ID == request.Id, cancellationToken);

            if (entity == null)
                throw new KeyNotFoundException("Gym group not found.");

            var name = request.Name.Trim();
            var code = request.Code.Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Name and code are required.");

            var duplicate = await _context.Gyms.AnyAsync(
                x => x.ID != request.Id && x.Code == code,
                cancellationToken);

            if (duplicate)
                throw new InvalidOperationException("Gym group code already exists.");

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

            entity.Name = name;
            entity.Code = code;
            entity.Description = request.Description;
            entity.Email = request.Email;
            entity.PhoneNumber = request.PhoneNumber;
            entity.Website = request.Website;
            entity.CountryId = request.CountryId;
            entity.StateId = request.StateId;
            entity.CityId = request.CityId;
            entity.Address = request.Address;
            entity.PostalCode = request.PostalCode;
            entity.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return new GymGroupDto
            {
                Id = entity.ID,
                Name = entity.Name,
                Code = entity.Code,
                Description = entity.Description,
                Email = entity.Email,
                PhoneNumber = entity.PhoneNumber,
                Website = entity.Website,
                CountryId = entity.CountryId,
                StateId = entity.StateId,
                CityId = entity.CityId,
                Address = entity.Address,
                PostalCode = entity.PostalCode,
                IsActive = !entity.IsDeleted,
                CreatedAtUtc = entity.CreatedAtUtc
            };

        }
    }
}
