
using Catalog.Application.DTOs;

namespace AdminCatalog.Application.Features.GetTypes
{
    public record GetTypesQuery() : IRequest<IEnumerable<TypeDTO>>;
  
}
