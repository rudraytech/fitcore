using MediatR;

namespace FitCore.Application.Features.Branches.Commands
{
    public record DeleteBranchCommand(Guid Id) : IRequest<bool>;
}
