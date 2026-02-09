namespace SixShaded.Wania.Shared.MessageData.InGame;

public record WithTimeout<T>
{
    public required IOption<DateTime> Timeout { get; init; }
    public required T Value { get; init; }
}