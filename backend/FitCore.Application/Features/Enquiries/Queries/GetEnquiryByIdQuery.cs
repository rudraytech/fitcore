using FitCore.Application.Features.Enquiries.DTOs;
using MediatR;

namespace FitCore.Application.Features.Enquiries.Queries
{
    public record GetEnquiryByIdQuery(Guid ID) : IRequest<EnquiryDto?>;
}
