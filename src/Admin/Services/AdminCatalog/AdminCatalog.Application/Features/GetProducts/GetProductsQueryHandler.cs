

namespace AdminCatalog.Application.Features.GetProducts;

public sealed class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, IEnumerable<ProductDTO>>
{
    private readonly IProductRepository _productRepository;

    public GetProductsQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<IEnumerable<ProductDTO>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var productList = await _productRepository.GetAllAsync();
        return productList.Select(p=>p.ToProductDto());
        
    }
}
