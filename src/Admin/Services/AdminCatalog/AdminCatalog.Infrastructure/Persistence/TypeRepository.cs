namespace AdminCatalog.Infrastructure.Persistence;

public class TypeRepository : ITypeRepository
{
    private readonly AdminCatalogDbContext _context;
    public TypeRepository(AdminCatalogDbContext context)
    {
        _context = context;
    }
    public async Task<ProductType?> GetByIdAsync(Guid id)
    => await _context.ProductTypes.FindAsync(id);
   

    public async Task<IEnumerable<ProductType>> GetAllAsync()
    => await _context.ProductTypes.ToListAsync();
  

    public async Task AddAsync(ProductType product)
    {
       await _context.ProductTypes.AddAsync(product);
       await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(ProductType product)
    {
       _context.ProductTypes.Remove(product);
       await _context.SaveChangesAsync();
    }

    public async Task UpdateProduct(ProductType product)
    {
       _context.ProductTypes.Update(product);
       await _context.SaveChangesAsync();
    }
}