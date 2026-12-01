namespace CleanArchitecture.Domain.Common.Results;

public record Error(string Code, string Description, ErrorType Type)
{
    public static Error None { get; } = new Error("None", "No error", ErrorType.None);

    public static Error Validation(string code, string description)
    {
        return new Error(code, description, ErrorType.Validation);
    }

    public static Error NotFound(string code, string description)
    {
        return new Error(code, description, ErrorType.NotFound);
    }

    public static Error Conflict(string code, string description)
    {
        return new Error(code, description, ErrorType.Conflict);
    }
}

public enum ErrorType
{
    None = 0,

    Validation = 1,

    NotFound = 2,

    Conflict = 3,
}