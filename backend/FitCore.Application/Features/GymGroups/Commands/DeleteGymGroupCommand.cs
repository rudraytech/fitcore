using MediatR;

namespace FitCore.Application.Features.GymGroups.Commands
{
    public record DeleteGymGroupCommand(Guid Id) : IRequest<bool>;
}
