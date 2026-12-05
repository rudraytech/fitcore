using FitCore.Application.Features.Members.DTOs;
using MediatR;

namespace FitCore.Application.Features.Members.Queries.GetMembers
{
    public record GetMembersQuery(bool IncludeInactive, Guid? GymId, Guid? BranchId) : IRequest<List<MemberDto>>;
}
