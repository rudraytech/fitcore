using FitCore.Application.Features.Members.DTOs;
using MediatR;

namespace FitCore.Application.Features.Members.Queries.GetMemberById
{
    public record GetMemberByIdQuery(Guid Id, Guid? GymId, Guid? BranchId) : IRequest<MemberDto?>;
}
