namespace SixShaded.Wania.Shared;

public sealed class GameModifierEntry
{
    internal GameModifierEntry() { }
    public required string Description { get; init; }
    /// <summary>
    /// Array of dev-names, not validated.
    /// </summary>
    public string[] Incompatiblilities { get; init; } = [];
}