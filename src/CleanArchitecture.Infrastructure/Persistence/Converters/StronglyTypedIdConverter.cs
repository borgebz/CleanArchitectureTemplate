using CleanArchitecture.Domain.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CleanArchitecture.Infrastructure.Persistence.Converters;

public class StronglyTypedIdConverter<TId>: ValueConverter<TId, Guid>
    where TId : IStronglyTypedId<TId> 
{
    public StronglyTypedIdConverter()
        : base(id => id.Value, value => FromGuid(value))
    {
    }

    private static TId FromGuid(Guid value) => TId.Create(value);
}
