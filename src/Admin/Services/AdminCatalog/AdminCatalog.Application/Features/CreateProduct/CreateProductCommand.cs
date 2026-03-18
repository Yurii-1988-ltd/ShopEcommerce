

using MediatR;

namespace AdminCatalog.Application.Features.CreateProduct
{
    public record CreateProductCommand(string Name,string Summary,
        string Description,string ImageFile,Guid BrandId,Guid TypeId, decimal Price, string Currency ) : IRequest<Guid>
    {
    }
}
