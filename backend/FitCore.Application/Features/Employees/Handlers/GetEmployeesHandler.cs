using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Employees.Dtos;
using FitCore.Application.Features.Employees.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Employees.Handlers
{
    public class GetEmployeesHandler : IRequestHandler<GetEmployeesQuery, List<EmployeeDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetEmployeesHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<EmployeeDto>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Employees.AsNoTracking().AsQueryable();

            if (request.GymId.HasValue)
                query = query.Where(x => x.GymId == request.GymId.Value);

            if (request.BranchId.HasValue)
                query = query.Where(x => x.BranchId == request.BranchId.Value);

            if (!request.IncludeInactive)
                query = query.Where(x => x.IsActive);

            return await query.OrderBy(x => x.FirstName).Select(x => new EmployeeDto
                {
                    Id = x.ID,
                    GymId = x.GymId,
                    BranchId = x.BranchId,
                    EmployeeCode = x.EmployeeCode,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Email = x.Email,
                    PhoneNumber = x.PhoneNumber,
                    Department = x.Department,
                    Designation = x.Designation,
                    DateOfJoining = x.DateOfJoining,
                    IsActive = x.IsActive
                })
                .ToListAsync(cancellationToken);
        }
    }
}
