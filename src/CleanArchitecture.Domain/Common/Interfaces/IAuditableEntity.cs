namespace CleanArchitecture.Domain.Common.Interfaces;

// Non-generic marker for AuditableEntity<TId>.
// Generic code cannot name AuditableEntity<?>, so it finds auditable entities through this interface.
public interface IAuditableEntity
{
    DateTime Created { get; }

    DateTime LastModified { get; }
}
