using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Members.Commands.UpdateMember;
using FitCore.Application.Features.Members.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Members.Handlers
{
    public class UpdateMemberHandler : IRequestHandler<UpdateMemberCommand, MemberDto>
    {
        private readonly IApplicationDbContext _context;

        public UpdateMemberHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<MemberDto> Handle(UpdateMemberCommand request, CancellationToken cancellationToken)
        {
            var member = await _context.Members.FirstOrDefaultAsync(
            x => x.ID == request.Id &&
                 x.GymId == request.GymId &&
                 (request.BranchId == Guid.Empty ||
                  x.BranchId == request.BranchId),
            cancellationToken);

            if (member == null)
                throw new KeyNotFoundException("Member not found.");

            var branchExists = await _context.Branches.AnyAsync(
                x => x.ID == request.BranchId &&
                     x.GymId == request.GymId,
                cancellationToken);

            if (!branchExists)
                throw new InvalidOperationException("Invalid branch.");

            var duplicateCode = await _context.Members.AnyAsync(
                x => x.ID != request.Id &&
                     x.GymId == request.GymId &&
                     x.MemberNumber == request.MemberCode,
                cancellationToken);

            if (duplicateCode)
                throw new InvalidOperationException(
                    "Member code already exists.");

            member.BranchId = request.BranchId;
            member.MemberNumber = request.MemberCode.Trim();
            member.FirstName = request.FirstName.Trim();
            member.FirstName = request.LastName.Trim();
            member.PhoneNumber = request.Phone.Trim();
            member.Email = request.Email?.Trim();
            member.DateOfBirth = DateOnly.FromDateTime(request.DateOfBirth!.Value);
            member.Gender = request.Gender;
            //member.Address = request.Address;
            member.JoiningDateUtc = request.JoiningDate;
            member.IsActive = request.IsActive;

            await _context.SaveChangesAsync(cancellationToken);

            return new MemberDto
            {
                Id = member.ID,
                GymId = member.GymId,
                BranchId = member.BranchId,
                MemberCode = member.MemberNumber,
                FullName = member.FirstName + " " + member.LastName,
                Phone = member.PhoneNumber,
                Email = member.Email,
                DateOfBirth = member.DateOfBirth!.Value.ToDateTime(TimeOnly.MinValue),
                Gender = member.Gender,
                //Address = member.Address,
                JoiningDate = member.JoiningDateUtc,
                IsActive = member.IsActive
            };
        }
    }
}
