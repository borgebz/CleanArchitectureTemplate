using CleanArchitecture.Domain.Common.Interfaces;

namespace CleanArchitecture.Domain.Common.Models;

/// <summary>
/// A base class for DDD Entities. Includes support for domain events dispatched post-persistence.
/// </summary>
public abstract class EntityBase<TId> : HasDomainEventsBase, IEquatable<EntityBase<TId>>
    where TId : notnull, IStronglyTypedId<TId>
{
    public TId Id { get; protected set; } = default!;

    public override bool Equals(object? obj)
    {
        return obj is EntityBase<TId> entity && Id.Equals(entity.Id);
    }

    public bool Equals(EntityBase<TId>? other)
    {
        return Equals((object?)other);
    }

    public static bool operator ==(EntityBase<TId> left, EntityBase<TId> right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(EntityBase<TId> left, EntityBase<TId> right)
    {
        return !Equals(left, right);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
