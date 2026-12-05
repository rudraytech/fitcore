using FitCore.Application.Features.Employees.Dtos;
using MediatR;

namespace FitCore.Application.Features.Employees.Queries
{
    public record GetEmployeesQuery(bool IncludeInactive, Guid? GymId, Guid? BranchId) : IRequest<List<EmployeeDto>>;
}
