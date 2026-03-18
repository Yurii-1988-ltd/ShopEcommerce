namespace AdminCatalog.Application.Features.DeleteProduct;

public sealed class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Unit>
{
    private readonly IProductRepository _repository;

    public DeleteProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.id);
        if (product == null)
        {
            throw new KeyNotFoundException($"Product with id {request.id} not found.");
        }
        await _repository.DeleteAsync(product);
        return Unit.Value;
        
    }
}
