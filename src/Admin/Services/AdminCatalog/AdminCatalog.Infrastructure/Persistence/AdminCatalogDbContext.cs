

using System.Reflection;

namespace AdminCatalog.Infrastructure.Persistence;

public  class AdminCatalogDbContext : DbContext
{
    public AdminCatalogDbContext(DbContextOptions<AdminCatalogDbContext> options) : base(options)
    {
    }
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<ProductBrand> ProductBrands { get; set; } = null!;
    public DbSet<ProductType> ProductTypes { get; set; } = null!;
    public DbSet<MassTransit.EntityFrameworkCoreIntegration.OutboxState> OutboxStates { get; set; } = null!;
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AdminCatalogDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}