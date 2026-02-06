namespace SixShaded.Wania.Shared.Data;

public record WithTimeout<T>
{
    public required IOption<DateTime> Timeout { get; init; }
    public required T Value { get; init; }
}