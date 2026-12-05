using FitCore.Application.Features.Payments.DTOs;
using MediatR;

namespace FitCore.Application.Features.Payments.Queries
{
    public class GetPaymentsQuery : IRequest<List<PaymentDto>>
    {
        public Guid? MemberId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? PaymentMethod { get; set; }
        public int? Status { get; set; }
        public Guid? GymId { get; set; }
        public Guid? BranchId { get; set; }
    }
}
