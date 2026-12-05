using FitCore.Application.Features.Members.DTOs;
using MediatR;

namespace FitCore.Application.Features.Members.Commands.UpdateMember
{
    public record UpdateMemberCommand(
        Guid Id,
        Guid GymId,
        Guid BranchId,
        string MemberCode,
        string FirstName,
        string LastName,
        string Phone,
        string? Email,
        DateTime? DateOfBirth,
        string? Gender,
        string? Address,
        DateTime JoiningDate,
        bool IsActive
    ) : IRequest<MemberDto>;
}
