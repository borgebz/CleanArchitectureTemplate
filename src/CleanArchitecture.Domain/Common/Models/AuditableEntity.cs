using CleanArchitecture.Domain.Common.Interfaces;

namespace CleanArchitecture.Domain.Common.Models;

public abstract class AuditableEntity<TId> : EntityBase<TId>
    where TId : notnull, IStronglyTypedId<TId>
{
    public DateTimeOffset Created { get; set; }

    public string? CreatedBy { get; set; }

    public DateTimeOffset LastModified { get; set; }

    public string? LastModifiedBy { get; set; }
}