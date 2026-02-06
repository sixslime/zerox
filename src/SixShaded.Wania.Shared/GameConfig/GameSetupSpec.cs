namespace SixShaded.Wania.Shared.GameConfig;

public record GameSetupSpec
{
    public required GameModifierEntry[] GameModifiers { get; init; }
    public required AbilityEntry[] AbilityPool { get; init; }
    public required PassiveEntry[] PassivePool { get; init; }

    /// <summary>
    /// 0 for none, null for all.
    /// </summary>
    public required Range? AbilityCount { get; init; }
    /// <summary>
    /// 0 for none, null for all.
    /// </summary>
    public required Range? PassiveCount { get; init; }
}