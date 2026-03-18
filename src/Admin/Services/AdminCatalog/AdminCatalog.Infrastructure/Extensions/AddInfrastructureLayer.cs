
using AdminCatalog.Infrastructure.Settings;


namespace AdminCatalog.Infrastructure.Extensions
{
    public static class AddInfrastructureLayer
    {
        public static IServiceCollection RegisterAdminCatalogInfrastructureLayer(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // ===== DbContext =====
            services.AddDbContext<AdminCatalogDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("AdminCatalogDbConnection")));

            // ===== Repositories =====
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IBrandRepository, BrandRepository>();
            services.AddScoped<ITypeRepository, TypeRepository>();


            // ===== EventBusSettings =====
            var eventBusSettings = configuration
                .GetSection("EventBusSettings")
                .Get<EventBusSettings>();

            // ===== MassTransit + Outbox =====
            services.AddMassTransit(cfg =>
            {
                // Добавление Outbox для надежной доставки сообщений
                cfg.AddEntityFrameworkOutbox<AdminCatalogDbContext>(o =>
                {
                    o.UsePostgres();
                    o.UseBusOutbox();
                });

                // Настройка RabbitMQ
                cfg.UsingRabbitMq((context, busCfg) =>
                {
                    if (string.IsNullOrWhiteSpace(eventBusSettings?.HostAddress))
                        throw new InvalidOperationException("EventBusSettings:HostAddress не задан!");

                    busCfg.Host(new Uri(eventBusSettings.HostAddress));
                });
            });

            // ===== EventBus =====
            services.AddScoped<IEventBus, MassTransitEventBus>();

            return services;
        }
    }
}