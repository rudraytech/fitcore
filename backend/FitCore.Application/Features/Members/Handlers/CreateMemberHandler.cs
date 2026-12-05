using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Members.Commands.CreateMember;
using FitCore.Application.Features.Members.DTOs;
using FitCore.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FitCore.Application.Features.Members.Handlers
{
    public class CreateMemberHandler : IRequestHandler<CreateMemberCommand, MemberDto>
    {
        private readonly IApplicationDbContext _context;

        public CreateMemberHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<MemberDto> Handle(CreateMemberCommand request, CancellationToken cancellationToken)
        {
            var branch = await _context.Branches
            .FirstOrDefaultAsync(
                x => x.ID == request.BranchId &&
                     x.GymId == request.GymId,
                cancellationToken);

            if (branch == null)
                throw new InvalidOperationException(
                    "Selected branch does not belong to the selected Gym Group.");

            var duplicateCode = await _context.Members.AnyAsync(
                x => x.GymId == request.GymId &&
                     x.MemberNumber == request.MemberCode,
                cancellationToken);

            if (duplicateCode)
                throw new InvalidOperationException(
                    "Member code already exists in this Gym Group.");

            var member = new Member
            {
                GymId = request.GymId,
                BranchId = request.BranchId,
                MemberNumber = request.MemberCode.Trim(),
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                PhoneNumber = request.Phone.Trim(),
                Email = request.Email?.Trim(),
                DateOfBirth = DateOnly.FromDateTime(request.DateOfBirth!.Value),
                Gender = request.Gender,
                //Address = request.Address,
                JoiningDateUtc = request.JoiningDate,
                IsActive = true
            };

            _context.Members.Add(member);
            await _context.SaveChangesAsync(cancellationToken);

            return ToDto(member);
        }

        private static MemberDto ToDto(Member x) => new()
        {
            Id = x.ID,
            GymId = x.GymId,
            BranchId = x.BranchId,
            MemberCode = x.MemberNumber,
            FullName = x.FirstName + " " + x.LastName,
            Phone = x.PhoneNumber,
            Email = x.Email,
            DateOfBirth = x.DateOfBirth!.Value.ToDateTime(TimeOnly.MinValue),
            Gender = x.Gender,
            //Address = x.Address,
            JoiningDate = x.JoiningDateUtc,
            IsActive = x.IsActive
        };
    }
}
