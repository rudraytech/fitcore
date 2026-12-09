using MediatR;

namespace FitCore.Application.Features.Enquiries.Commands
{
    public record ConvertEnquiryCommand(
        Guid EnquiryId
    ) : IRequest<Guid>;
}
