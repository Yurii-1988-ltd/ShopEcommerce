


using AdminCatalog.Domain.Entities.Products;


namespace AdminCatalog.Application.Mapping;

public static class ProductMapping
{
        public static ProductDTO ToProductDto(this Product product)
        {
        return new ProductDTO(

            
            product.Id.ToString(),
            product.Name,
            product.Summary,
            product.Description,
            product.ImageFile,
            new BrandDTO(product.BrandId.Value, product.Brand.Name),
            new TypeDTO(product.TypeId.Value, product.Type.Name),
            product.PriceAmount,
            product.PriceCurrency,
            product.CreateDate

        );
        
    }
    public static UpdateProductDTO ToUpdateProductDto (this Product product)
    {
        return new UpdateProductDTO(
            product.Id,
            product.Name,
            product.Summary,
            product.Description,
            product.ImageFile,
            product.BrandId.Value,
            product.TypeId.Value,
            product.Price.Amount,
            product.Price.Currency,
            product.CreateDate);
    }
    public static BrandDTO ToBrandDto(this ProductBrand brand)
    {
        return new BrandDTO(brand.Id, brand.Name);
    }
     public static TypeDTO ToTypeDto(this ProductType type)
    {
        return new TypeDTO(type.Id, type.Name);
    }
}
