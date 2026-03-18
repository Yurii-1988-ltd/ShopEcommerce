

using AdminCatalog.Application.Features.CreateProduct;
using AdminCatalog.Application.Features.UpdateProduct;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace AdminCatalog.Application.Extensions;

public static class AddApplicationExtension
{
    public static IServiceCollection RegisterApplicationLayer(this IServiceCollection services)
    {
        services.AddMediatR(opt =>
        {
            opt.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
          //  opt.RegisterServicesFromAssembly(typeof(UpdateProductCommandHandler).Assembly);
        });

       
        return services;
    }
}
