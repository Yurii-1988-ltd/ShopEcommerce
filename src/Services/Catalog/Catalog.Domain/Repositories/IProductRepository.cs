using System.Threading;

namespace Catalog.Domain.Repositories;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetProductsAsync();
    Task<IReadOnlyList<Product>> GetProductsByNamesAsync(string name);
    Task<Pagination<Product>> GetProductsAsync(CatalogSpecParams specParams);
    Task<IReadOnlyList<Product>> GetProductByBrand(string name);
    Task<ProductBrand> GetBrandByIdAsync(string brandId);
    Task<Product> GetProductByIdAsync(string productId,CancellationToken cancellationToken);
    Task<Product>CreateProductAsync(Product product, CancellationToken cancellationToken);
    Task<bool> UpdateProductAsync(Product product,CancellationToken cancellationToken);
    Task<bool> DeleteProductAsync(string productId);
   
    Task<ProductType> GetTypeByIdAsync(string id);

}
