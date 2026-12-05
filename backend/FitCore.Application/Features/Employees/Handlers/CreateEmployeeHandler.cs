using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Employees.Commands;
using FitCore.Application.Features.Employees.Dtos;
using FitCore.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Employees.Handlers
{
    public class CreateEmployeeHandler : IRequestHandler<CreateEmployeeCommand, EmployeeDto>
    {
        private readonly IApplicationDbContext _context;

        public CreateEmployeeHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<EmployeeDto> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var branch = await _context.Branches.FirstOrDefaultAsync(x => x.ID == request.BranchId && x.GymId == request.GymId, cancellationToken);

            if (branch == null)
                throw new InvalidOperationException("The selected branch does not belong to this Gym Group.");

            var codeExists = await _context.Employees.AnyAsync(x => x.GymId == request.GymId && x.EmployeeCode == request.EmployeeCode, cancellationToken);

            if (codeExists)
                throw new InvalidOperationException("Employee code already exists in this Gym Group.");

            var employee = new Employee
            {
                GymId = request.GymId,
                BranchId = request.BranchId,
                EmployeeCode = request.EmployeeCode.Trim(),
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = request.Email.Trim(),
                PhoneNumber = request.PhoneNumber?.Trim(),
                Department = request.Department.Trim(),
                Designation = request.Designation.Trim(),
                DateOfJoining = request.DateOfJoining,
                IsActive = true
            };

            _context.Employees.Add(employee);

            await _context.SaveChangesAsync(cancellationToken);

            return new EmployeeDto
            {
                Id = employee.ID,
                GymId = employee.GymId,
                BranchId = employee.BranchId,
                EmployeeCode = employee.EmployeeCode,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                Department = employee.Department,
                Designation = employee.Designation,
                DateOfJoining = employee.DateOfJoining,
                IsActive = employee.IsActive
            };
        }
    }
}
