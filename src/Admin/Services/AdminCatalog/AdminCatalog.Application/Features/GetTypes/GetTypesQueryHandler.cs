

using AdminCatalog.Domain.Entities.Products;
using Catalog.Application.DTOs;

namespace AdminCatalog.Application.Features.GetTypes;

public sealed class GetTypesQueryHandler : IRequestHandler<GetTypesQuery, IEnumerable<TypeDTO>>
{
    private readonly ITypeRepository _typeRepository;
    public GetTypesQueryHandler(ITypeRepository typeRepository)
    {
        _typeRepository = typeRepository ;
    }


    public async Task<IEnumerable<TypeDTO>> Handle(GetTypesQuery request, CancellationToken cancellationToken)
    {
        var typesList = await _typeRepository.GetAllAsync();
        return typesList.Select(t=>t.ToTypeDto());
        
    }
}
