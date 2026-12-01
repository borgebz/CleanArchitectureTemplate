using Mediator;

namespace CleanArchitecture.Domain.Common.Models;

public interface IDomainEvent : INotification
{
  DateTime DateOccurred { get; }
}