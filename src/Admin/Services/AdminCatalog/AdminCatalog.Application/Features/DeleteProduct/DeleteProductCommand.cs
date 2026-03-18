

namespace AdminCatalog.Application.Features.DeleteProduct;

public record DeleteProductCommand(Guid id): IRequest<Unit>;

