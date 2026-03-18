using AdminCatalog.Application.Features.CreateProduct;
using AdminCatalog.Domain.Entities.Products;

public sealed class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
{
    private readonly IProductRepository _productRepository;
    private readonly IEventBus _eventBus;

    public CreateProductCommandHandler(
        IProductRepository productRepository,
        IEventBus eventBus)
    {
        _productRepository = productRepository;
        _eventBus = eventBus;
    }

    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var price = new Money(request.Price, request.Currency);

        var product = Product.Create(
            request.Name,
            request.Summary,
            request.Description,
            request.ImageFile,
            new BrandId(request.BrandId),
            new TypeId(request.TypeId),
            price
        );

        await _productRepository.AddAsync(product);

        // ПУБЛИКАЦИЯ СОБЫТИЯ
        var evt = new ProductUpdatedEvent(
            product.Id,
            product.Name,
            product.Summary,
            product.Description,
            product.ImageFile,
            product.BrandId.Value.ToString(),
            product.TypeId.Value.ToString(),
            product.Price.Amount,
            product.Price.Currency,
            product.Status.ToString(),
            DateTimeOffset.UtcNow
        );

        await _eventBus.PublishAsync(evt);

        return product.Id;
    }
}