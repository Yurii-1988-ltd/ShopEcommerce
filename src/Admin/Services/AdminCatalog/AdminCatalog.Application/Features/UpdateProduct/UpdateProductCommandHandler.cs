using AdminCatalog.Domain.Entities.Products;
using AdminCatalog.Domain.ValueObjects;
using Infrastructure.Messages.Events;
using Infrastructure.Messages.Interfaces;
using MediatR;

namespace AdminCatalog.Application.Features.UpdateProduct
{
    public sealed class UpdateProductCommandHandler
        : IRequestHandler<UpdateProductCommand, Unit>
    {
        private readonly IProductRepository _repository;
        private readonly IEventBus _eventBus;

        public UpdateProductCommandHandler(
            IProductRepository repository,
            IEventBus eventBus)
        {
            _repository = repository;
            _eventBus = eventBus;
        }

        public async Task<Unit> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync(request.Id);

            if (product is null)
                throw new KeyNotFoundException($"Product with id {request.Id} not found");

            var money = new Money(request.Price, request.Currency);

            product.Update(
                request.Name,
                request.Summary,
                request.Description,
                request.ImageFile,
                new BrandId(request.BrandId),
                new TypeId(request.TypeId),
                money);

            await _repository.UpdateProduct(product);

            var integrationEvent = new ProductUpdatedEvent(
                product.Id,
                product.Name,
                product.Summary,
                product.Description,
                product.ImageFile,
                product.BrandId.ToString(),
                product.TypeId.ToString(),
                product.Price.Amount,
                product.Price.Currency,
                product.Status.ToString(),
                DateTimeOffset.UtcNow
            );

            await _eventBus.PublishAsync(integrationEvent, cancellationToken);

            return Unit.Value;
        }
    }
}