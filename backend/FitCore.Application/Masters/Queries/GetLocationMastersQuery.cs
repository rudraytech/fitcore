using FitCore.Application.Masters.Dtos;
using MediatR;

namespace FitCore.Application.Masters.Queries
{
    public record GetLocationMastersQuery(LocationMasterType Type, Guid? ParentId = null, Guid? Id = null) : IRequest<List<LocationMasterDto>>;
}
