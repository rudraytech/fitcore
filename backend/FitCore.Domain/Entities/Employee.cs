using FitCore.Domain.Common;

namespace FitCore.Domain.Entities;

public class Employee : BaseEntity
{
    public Guid GymId { get; set; }
    public Guid BranchId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string Department { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public DateTime DateOfJoining { get; set; }
    public bool IsActive { get; set; } = true;
    public Gym? GymGroup { get; set; }
    public Branch? Branch { get; set; }
}