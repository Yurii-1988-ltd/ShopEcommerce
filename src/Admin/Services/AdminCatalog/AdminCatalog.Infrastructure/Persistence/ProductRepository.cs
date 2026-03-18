using AdminCatalog.Domain.Interfaces;

namespace AdminCatalog.Infrastructure.Persistence;

public class ProductRepository : IProductRepository
{
    private readonly AdminCatalogDbContext _dbContext;
    public ProductRepository(AdminCatalogDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task AddAsync(Product product)
    {
        await _dbContext.Products.AddAsync(product);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(Product product)
    {
       _dbContext.Remove(product);

    }

    public async Task<IEnumerable<Product>> GetAllAsync()
        => await _dbContext.Products.
        Include(p=>p.Brand)
        .Include(p=>p.Type)
        .ToListAsync();


    public async Task<Product?> GetByIdAsync(Guid id)
    => await _dbContext.Products.FindAsync(id);

    public async Task UpdateProduct(Product product)
    {
     _dbContext.Products.Update(product);
        await _dbContext.SaveChangesAsync();
      
    }
}
