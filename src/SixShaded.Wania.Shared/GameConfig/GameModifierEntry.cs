namespace SixShaded.Wania.Shared.GameConfig;

public record GameModifierEntry
{
    internal GameModifierEntry()
    { }

    public required string Identifier { get; init; }
    public required string[] Description { get; init; }
}