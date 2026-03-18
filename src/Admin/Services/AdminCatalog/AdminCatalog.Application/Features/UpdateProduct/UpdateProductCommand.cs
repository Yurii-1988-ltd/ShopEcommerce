

namespace AdminCatalog.Application.Features.UpdateProduct;

public record UpdateProductCommand(Guid Id,
    string Name,
    string Summary,
    string Description,
    string ImageFile,
    Guid BrandId,
    Guid TypeId,
    decimal Price,
    string Currency) : IRequest<Unit>;

