using CleanArchitecture.Domain.Common.Interfaces;

namespace CleanArchitecture.Domain.Common.Models;

public abstract class AuditableEntity<TId> : EntityBase<TId>, IAuditableEntity
    where TId : notnull, IStronglyTypedId<TId>
{
    public DateTime Created { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime LastModified { get; set; }

    public string? LastModifiedBy { get; set; }
}