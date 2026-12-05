using FitCore.Application.Features.Employees.Dtos;
using MediatR;

namespace FitCore.Application.Features.Employees.Commands
{
    public record CreateEmployeeCommand(
        Guid GymId,
        Guid BranchId,
        string EmployeeCode,
        string FirstName,
        string LastName,
        string Email,
        string? PhoneNumber,
        string Department,
        string Designation,
        DateTime DateOfJoining
    ) : IRequest<EmployeeDto>;
}
