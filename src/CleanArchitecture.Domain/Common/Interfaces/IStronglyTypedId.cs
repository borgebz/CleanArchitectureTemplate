namespace CleanArchitecture.Domain.Common.Interfaces;

public interface IStronglyTypedId<TSelf> where TSelf : IStronglyTypedId<TSelf>
{
    Guid Value { get; }

    static abstract TSelf CreateUnique();

    static abstract TSelf Create(Guid value);
}