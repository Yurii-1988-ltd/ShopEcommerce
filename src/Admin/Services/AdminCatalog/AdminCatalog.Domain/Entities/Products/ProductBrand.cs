

using AdminCatalog.Domain.ValueObjects;

namespace AdminCatalog.Domain.Entities.Products;

public class ProductBrand
{
    public BrandId Id { get; set; } 
    public string Name { get; set; }
}
