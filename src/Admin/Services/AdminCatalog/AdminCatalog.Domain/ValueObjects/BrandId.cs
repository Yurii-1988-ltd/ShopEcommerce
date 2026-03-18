

namespace AdminCatalog.Domain.ValueObjects;

public record struct BrandId(Guid Value)
{
    public static implicit operator Guid(BrandId id) => id.Value;
    public static implicit operator BrandId(Guid value) => new(value);
}

