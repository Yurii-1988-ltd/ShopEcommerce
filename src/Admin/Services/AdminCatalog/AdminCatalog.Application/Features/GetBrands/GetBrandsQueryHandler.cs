

namespace AdminCatalog.Application.Features.GetBrands;

public sealed class GetBrandsQueryHandler : IRequestHandler<GetBrandsQuery, IEnumerable<BrandDTO>>
{
    private readonly IBrandRepository _brandRepository;
    public GetBrandsQueryHandler(IBrandRepository brandRepository)
    {
        _brandRepository = brandRepository;
    }
    public async Task<IEnumerable<BrandDTO>> Handle(GetBrandsQuery request, CancellationToken cancellationToken)
    {
        var brandsList = await _brandRepository.GetAllAsync();
        return brandsList.Select(b => b.ToBrandDto());
    }

}
