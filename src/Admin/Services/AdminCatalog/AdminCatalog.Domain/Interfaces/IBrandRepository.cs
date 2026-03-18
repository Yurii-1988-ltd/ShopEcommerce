
using AdminCatalog.Domain.Entities.Products;

namespace AdminCatalog.Domain.Interfaces;

public interface IBrandRepository
{
    Task<ProductBrand?> GetByIdAsync(Guid id);
    Task<IEnumerable<ProductBrand>> GetAllAsync();
    Task AddAsync(ProductBrand product);
    Task DeleteAsync(ProductBrand product);
    Task UpdateProduct(ProductBrand product);
}
