namespace AdminCatalog.Application.Features.GetBrands;

public record GetBrandsQuery():IRequest<IEnumerable<BrandDTO>>;
