
using Microsoft.EntityFrameworkCore.Design;

namespace Admin.Infrastructure.Persistence
{
    public sealed class AdminDbContextFactory : IDesignTimeDbContextFactory<AdminDbContext>
    {
        public AdminDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AdminDbContext>();
            optionsBuilder.UseNpgsql("Host=localhost;Port=5436;Database=AdminDb;Username=postgres;Password=postgres");
            return new AdminDbContext(optionsBuilder.Options);
        }
    }
}
