


namespace AdminCatalog.Infrastructure.Persistence;

public sealed class BrandRepository : IBrandRepository
{
    private readonly AdminCatalogDbContext _dbContext;
    public BrandRepository(AdminCatalogDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task AddAsync(ProductBrand product)
    {
       await _dbContext.ProductBrands.AddAsync(product);
        await _dbContext.SaveChangesAsync();

    }

    public async Task DeleteAsync(ProductBrand product)
    {
        _dbContext.ProductBrands.Remove(product);
        await _dbContext.SaveChangesAsync();

    }

    public async Task<IEnumerable<ProductBrand>> GetAllAsync()
        => await _dbContext.ProductBrands.ToListAsync();

    public async Task<ProductBrand?> GetByIdAsync(Guid id)
    
        => await _dbContext.ProductBrands.FindAsync(id);


    public async Task UpdateProduct(ProductBrand product)
    {
        _dbContext.ProductBrands.Update(product);
        await _dbContext.SaveChangesAsync();

    }
}
