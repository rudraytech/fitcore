using FitCore.Application.Common.Exceptions;
using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Expenses.Commands;
using FitCore.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Expenses.Handlers
{
    public class DeleteExpenseHandler : IRequestHandler<DeleteExpenseCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public DeleteExpenseHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeleteExpenseCommand request, CancellationToken cancellationToken)
        {
            var expense = await _context.Expenses.FirstOrDefaultAsync(x => x.ID == request.Id && x.GymId == request.GymId && x.BranchId == request.BranchId, cancellationToken);

            if (expense == null)
                throw new NotFoundException("Expense not found.");

            if (expense.Status == ExpenseStatus.Paid)
            {
                throw new BusinessRuleException("Paid expenses cannot be deleted. Cancel or reverse the transaction using an audited process.");
            }

            expense.IsDeleted = true;

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
