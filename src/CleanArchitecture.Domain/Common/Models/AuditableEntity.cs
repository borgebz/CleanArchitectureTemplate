using CleanArchitecture.Domain.Common.Interfaces;

namespace CleanArchitecture.Domain.Common.Models;

// AuditableEntityInterceptor sets the audit values through the EF Core change tracker.
// The setters are private, so domain code cannot change them.
public abstract class AuditableEntity<TId> : EntityBase<TId>, IAuditableEntity
    where TId : notnull, IStronglyTypedId<TId>
{
    public DateTime Created { get; private set; }

    public string? CreatedBy { get; private set; }

    public DateTime LastModified { get; private set; }

    public string? LastModifiedBy { get; private set; }
}
