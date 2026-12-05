
namespace FitCore.Application.Features.Members.DTOs;

public class MemberDto
{
    public Guid Id { get; set; }
    public Guid GymId { get; set; }
    public Guid BranchId { get; set; }
    public string MemberCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Address { get; set; }
    public DateTime JoiningDate { get; set; }
    public bool IsActive { get; set; }
}
