using MediatR;

namespace FitCore.Application.Masters.Commands
{
    public record DeleteLocationMasterCommand(Guid Id, LocationMasterType Type) : IRequest<bool>;
}
