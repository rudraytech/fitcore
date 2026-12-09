namespace FitCore.Application.Features.Enquiries.DTOs
{
    public record EnquiryDashboardDto(
        int Total,
        int New,
        int Contacted,
        int FollowUp,
        int Converted,
        int Lost
    );
}
