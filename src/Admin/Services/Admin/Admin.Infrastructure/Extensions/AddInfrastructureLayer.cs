
using AdminCatalog.Domain.Interfaces;
using AdminCatalog.Infrastructure.Persistence;

public static class AddInfrastructureLayer
{
    public static IServiceCollection RegisterInfrastructureLayer(this IServiceCollection services, 
        IConfiguration configuration)
    {
       services.AddDbContext<AdminDbContext>(options =>
        {

            options.UseNpgsql(
                configuration.GetConnectionString("AdminDbConnection"),
                o => o.EnableRetryOnFailure(
                    maxRetryCount: 10,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorCodesToAdd: null));
        });
        services.AddScoped<IAdminUserRepository, AdminUserRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();

  


        return services;
    }
}