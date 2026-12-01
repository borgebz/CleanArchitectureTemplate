namespace CleanArchitecture.Domain.Common.Models;

public interface IHasDomainEvents
{
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }
  
    void ClearDomainEvents();
}