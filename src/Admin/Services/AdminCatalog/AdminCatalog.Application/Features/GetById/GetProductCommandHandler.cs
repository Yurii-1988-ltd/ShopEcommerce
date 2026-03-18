



namespace AdminCatalog.Application.Features.GetById;

public sealed class GetProductCommandHandler : IRequestHandler<GetProductCommand, ProductDTO>
{
    private readonly IProductRepository _repository;
    public GetProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }
    public async Task<ProductDTO> Handle(GetProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id);
        if (product is null)
        {
            throw new KeyNotFoundException($"Product with id {request.Id} not found.");
        }
        var productDTO = product.ToProductDto;
        return productDTO();


    }
}
