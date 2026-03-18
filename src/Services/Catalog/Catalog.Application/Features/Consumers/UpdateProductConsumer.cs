using MassTransit;
using Infrastructure.Messages.Events;

namespace Catalog.Application.Features.Consumers;

public sealed class UpdateProductConsumer : IConsumer<ProductUpdatedEvent>
{
    private readonly IProductRepository _repository;
    public UpdateProductConsumer(IProductRepository productRepository)
    {
        _repository = productRepository;
    }

    public async Task Consume(ConsumeContext<ProductUpdatedEvent> context)
    {
        var evt = context.Message;
        var cancellationToken = context.CancellationToken;

        var product = await _repository.GetProductByIdAsync(evt.ProductId.ToString(), cancellationToken);
        var brand = new ProductBrand { Id = evt.BrandId };
        var type = new ProductType { Id = evt.TypeId };
        var status = Enum.TryParse<ProductStatus>(evt.Status, true, out var parsedStatus)
            ? parsedStatus
            : ProductStatus.Active;

        if (product == null)
        {
            product = new Product
            {
                Id = evt.ProductId.ToString(),
                Name = evt.Name,
                Summary = evt.Summary,
                Description = evt.Description,
                ImageFile = evt.ImageFile,
                Brands = brand,
                Type = type,
                Price = evt.Price,
                Currency = evt.Currency,
                Status = status,
                CreateDate = DateTimeOffset.UtcNow
            };

            await _repository.CreateProductAsync(product, cancellationToken);
            return;
        }

        product.Name = evt.Name;
        product.Summary = evt.Summary;
        product.Description = evt.Description;
        product.ImageFile = evt.ImageFile;
        product.Brands = brand;
        product.Type = type;
        product.Price = evt.Price;
        product.Currency = evt.Currency;
        product.Status = status;
        product.CreateDate = DateTimeOffset.Now;

        await _repository.UpdateProductAsync(product, cancellationToken);
    }
}
