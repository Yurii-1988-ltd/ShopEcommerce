

using Microsoft.EntityFrameworkCore.Design;

namespace AdminCatalog.Infrastructure.Persistence;

public sealed class AdminCatalogDesignFactory : IDesignTimeDbContextFactory<AdminCatalogDbContext>
{
    public AdminCatalogDbContext CreateDbContext(string[] args)
    {
       var optionsBuilder = new DbContextOptionsBuilder<AdminCatalogDbContext>();
         optionsBuilder.UseNpgsql("Host=admincatalogdb;Port=5432;Database=AdminCatalogDb;Username=postgres;Password=postgres");
        return new AdminCatalogDbContext(optionsBuilder.Options);
    }
}
