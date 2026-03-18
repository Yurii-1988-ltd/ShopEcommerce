

using AdminCatalog.Domain.Abstracts;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AdminCatalog.Domain.ValueObjects;

public class StronglyTypedIdConverter<T> : ValueConverter<T, Guid>
    where T : StronglyTypedId
{
    public StronglyTypedIdConverter()
        : base(
            id => id.Value,
            value => (T)Activator.CreateInstance(typeof(T), value)!)
    {
    }
}


