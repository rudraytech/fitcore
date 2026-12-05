using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Expenses.DTOs;
using FitCore.Application.Features.Expenses.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Expenses.Handlers
{
    public class GetExpensesHandler : IRequestHandler<GetExpensesQuery, List<ExpenseDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetExpensesHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ExpenseDto>> Handle(GetExpensesQuery request, CancellationToken cancellationToken)
        {
            var pageNumber = Math.Max(1, request.PageNumber);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var query = _context.Expenses.AsNoTracking().Where(x => x.GymId == request.GymId && x.BranchId == request.BranchId);

            if (request.FromDate.HasValue)
            {
                var from = request.FromDate.Value.Date;
                query = query.Where(x => x.ExpenseDateUtc >= from);
            }

            if (request.ToDate.HasValue)
            {
                var toExclusive = request.ToDate.Value.Date.AddDays(1);
                query = query.Where(x => x.ExpenseDateUtc < toExclusive);
            }

            if (request.Category.HasValue)
                query = query.Where(x => x.Category == request.Category.Value);

            if (request.Status.HasValue)
                query = query.Where(x => x.Status == request.Status.Value);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();

                query = query.Where(x => x.Title.Contains(search) || x.ExpenseNumber.Contains(search) || (x.VendorName != null && x.VendorName.Contains(search)) || (x.InvoiceNumber != null && x.InvoiceNumber.Contains(search)));
            }

            return await query.OrderByDescending(x => x.ExpenseDateUtc).Skip((pageNumber - 1) * pageSize).Take(pageSize).Select(x => new ExpenseDto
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
                }).ToListAsync(cancellationToken);
        }
    }
}
