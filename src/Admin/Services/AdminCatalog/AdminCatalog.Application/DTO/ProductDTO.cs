public record BrandDTO(Guid Id, string Name);
public record TypeDTO(Guid Id, string Name);

public record ProductDTO(
    string Id,          // Guid.ToString() для frontend
    string Name,
    string Summary,
    string Description,
    string ImageFile,
    BrandDTO Brand,
    TypeDTO Type,
    decimal Price,
    string Currency,
    DateTimeOffset CreateDate
);