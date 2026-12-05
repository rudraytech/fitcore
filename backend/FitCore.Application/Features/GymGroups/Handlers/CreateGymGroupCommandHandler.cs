using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.GymGroups.Commands;
using FitCore.Application.Features.GymGroups.DTOs;
using FitCore.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.GymGroups.Handlers
{
    public class CreateGymGroupCommandHandler : IRequestHandler<CreateGymGroupCommand, GymGroupDto>
    {
        private readonly IApplicationDbContext _context;

        public CreateGymGroupCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<GymGroupDto> Handle(CreateGymGroupCommand request, CancellationToken cancellationToken)
        {
            var name = request.Name.Trim();
            var code = request.Code.Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException("Name and code are required.");
            }

            var exists = await _context.Gyms
                .AnyAsync(x => x.Code == code, cancellationToken);

            if (exists)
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

            var entity = new Gym
            {
                Name = name,
                Code = code,
                Description = request.Description,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                Website = request.Website,
                CountryId = request.CountryId,
                StateId = request.StateId,
                CityId = request.CityId,
                Address = request.Address,
                PostalCode = request.PostalCode
            };

            _context.Gyms.Add(entity);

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
