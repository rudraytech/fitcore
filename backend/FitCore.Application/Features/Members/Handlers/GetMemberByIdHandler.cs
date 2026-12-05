using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Members.DTOs;
using FitCore.Application.Features.Members.Queries.GetMemberById;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Members.Handlers
{
    public class GetMemberByIdHandler : IRequestHandler<GetMemberByIdQuery, MemberDto?>
    {
        private readonly IApplicationDbContext _context;

        public GetMemberByIdHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<MemberDto?> Handle(GetMemberByIdQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Members.AsNoTracking()
                .Where(x => x.ID == request.Id);

            if (request.GymId.HasValue)
                query = query.Where(x => x.GymId == request.GymId.Value);

            if (request.BranchId.HasValue)
                query = query.Where(x => x.BranchId == request.BranchId.Value);

            return await query.Select(x => new MemberDto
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
            }).FirstOrDefaultAsync(cancellationToken);
        }
    }
}
