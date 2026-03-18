using Infrastructure.Messages.Events;
using Infrastructure.Messages.Interfaces;

namespace Catalog.Application.Features.Products.Handlers
{
    public sealed class ProductUpdatedEventHandler
        : IIntegrationEventHandler<ProductUpdatedEvent>
    {
        private readonly IProductRepository _productRepository;

        public ProductUpdatedEventHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task Handle(ProductUpdatedEvent evt, CancellationToken cancellationToken)
        {
            var product = await _productRepository
                .GetProductByIdAsync(evt.ProductId.ToString(), cancellationToken);

            var brand = new ProductBrand { Id = evt.BrandId};
            var type = new ProductType { Id = evt.TypeId };

            var status = Enum.TryParse<ProductStatus>(evt.Status, true, out var parsedStatus)
                ? parsedStatus
                : ProductStatus.InActive;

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

                await _productRepository.CreateProductAsync(product, cancellationToken);
                return;
            }

            // update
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

            await _productRepository.UpdateProductAsync(product, cancellationToken);
        }
    }
}