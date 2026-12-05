using FitCore.Application.Common.Exceptions;
using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Expenses.DTOs;
using FitCore.Application.Features.Expenses.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Expenses.Handlers
{
    public class GetExpenseByIdHandler : IRequestHandler<GetExpenseByIdQuery, ExpenseDto>
    {
        private readonly IApplicationDbContext _context;

        public GetExpenseByIdHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ExpenseDto> Handle(GetExpenseByIdQuery request, CancellationToken cancellationToken)
        {
            var expense = await _context.Expenses.AsNoTracking()
                .Where(x =>
                x.ID == request.Id &&
                x.GymId == request.GymId &&
                x.BranchId == request.BranchId)
                .Select(x => new ExpenseDto
                {
                    Id = x.ID,
                    ExpenseNumber = x.ExpenseNumber,
                    Title = x.Title,
                    Description = x.Description,
                    Category = x.Category,
                    Amount = x.Amount,
                    TaxAmount = x.TaxAmount,
                    TotalAmount = x.TotalAmount,
                    Currency = x.Currency,
                    ExpenseDateUtc = x.ExpenseDateUtc,
                    PaymentMethod = x.PaymentMethod,
                    Status = x.Status,
                    VendorName = x.VendorName,
                    InvoiceNumber = x.InvoiceNumber,
                    TransactionReference = x.TransactionReference,
                    PaidAtUtc = x.PaidAtUtc,
                    Notes = x.Notes
                }).FirstOrDefaultAsync(cancellationToken);

            return expense ?? throw new NotFoundException("Expense not found.");
        }
    }
}
