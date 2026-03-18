
namespace AdminCatalog.Domain.ValueObjects;

public readonly record struct TypeId(Guid Value)
{
    public static implicit operator Guid(TypeId id) => id.Value;
    public static implicit operator TypeId(Guid value) => new(value);

}

