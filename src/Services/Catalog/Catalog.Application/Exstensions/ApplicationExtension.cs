

using Catalog.Application.Features.Products.Handlers;
using Infrastructure.Messages.Events;
using Infrastructure.Messages.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Catalog.Application.Exstensions;

public static class ApplicationExtension
{
    public static IServiceCollection RegisterApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<
        IIntegrationEventHandler<ProductUpdatedEvent>,
        ProductUpdatedEventHandler>();
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ApplicationExtension).Assembly));
        return services;
    }
}
