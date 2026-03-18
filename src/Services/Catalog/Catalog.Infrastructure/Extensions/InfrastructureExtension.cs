using AdminCatalog.Infrastructure.Events;
using Catalog.Application.Features.Consumers;
using Catalog.Infrastructure.Data;
using Catalog.Infrastructure.Data.Settings;
using Catalog.Infrastructure.Repositories;
using Infrastructure.Messages.Interfaces;
using MassTransit;
using MongoDB.Driver;

namespace Infrastructure.Extensions;

public static class InfrastructureExtension
{
    public static IServiceCollection RegisterInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Mongo settings
        services.Configure<DatabaseSettings>(configuration.GetSection("DatabaseSettings"));

        services.AddSingleton<IMongoClient>(sp =>
        {
            var settings = configuration.GetSection("DatabaseSettings").Get<DatabaseSettings>()
                ?? throw new InvalidOperationException("DatabaseSettings missing");

            return new MongoClient(settings.ConnectionString);
        });

        services.AddSingleton<IMongoDatabase>(sp =>
        {
            var settings = configuration.GetSection("DatabaseSettings").Get<DatabaseSettings>()
                ?? throw new InvalidOperationException("DatabaseSettings missing");

            var client = sp.GetRequiredService<IMongoClient>();
            return client.GetDatabase(settings.DatabaseName);
        });

        // Repositories
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IBrandRepository, BrandRepository>();
        services.AddScoped<ITypeRepository, TypeRepository>();

        // MassTransit (Consumer)
        services.AddMassTransit(cfg =>
        {
            cfg.AddConsumer<UpdateProductConsumer>();

            cfg.UsingRabbitMq((context, busCfg) =>
            {
                busCfg.Host(configuration["EventBusSettings:HostAddress"]);

                busCfg.ReceiveEndpoint("catalog-product-updated-queue", e =>
                {
                    e.ConfigureConsumer<UpdateProductConsumer>(context);
                });
            });
        });

        // services.AddSingleton<IEventBus, MassTransitEventBus>();

        return services;
    }
}