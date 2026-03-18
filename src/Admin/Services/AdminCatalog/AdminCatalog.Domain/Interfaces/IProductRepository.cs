

using AdminCatalog.Domain.Entities.Products;

namespace AdminCatalog.Domain.Interfaces;

public interface IProductRepository
{
    Task<Product?>GetByIdAsync(Guid id);
    Task<IEnumerable<Product>>GetAllAsync();
    Task AddAsync(Product product);
    Task DeleteAsync(Product  product);
    Task UpdateProduct(Product product);
}
