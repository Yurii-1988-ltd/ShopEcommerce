

namespace AdminCatalog.Domain.Abstracts;

public abstract class StronglyTypedId
{
    public Guid Value { get; }

    protected StronglyTypedId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("Id cannot be empty");

        Value = value;
    }

    public override string ToString() => Value.ToString();
}
