

namespace AdminCatalog.Application.DTO
{
    public record  UpdateProductDTO(
           Guid Id,
    string Name,
    string Summary,
    string Description,
    string ImageFile,
    Guid BrandId,
    Guid TypeId,
    decimal Price,
    string Currency,
    DateTimeOffset CreateDate);
   
}
