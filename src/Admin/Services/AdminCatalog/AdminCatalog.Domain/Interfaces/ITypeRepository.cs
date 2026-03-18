

using AdminCatalog.Domain.Entities.Products;

namespace AdminCatalog.Domain.Interfaces;

public interface ITypeRepository
{
        Task<ProductType?> GetByIdAsync(Guid id);
        Task<IEnumerable<ProductType>> GetAllAsync();
        Task AddAsync(ProductType product);
        Task DeleteAsync(ProductType product);
        Task UpdateProduct(ProductType product);
}
