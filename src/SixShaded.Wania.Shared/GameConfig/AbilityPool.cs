namespace SixShaded.Wania.Shared.GameConfig;

public sealed class AbilityPool
{
    private AbilityPool() { }
    public required string Identifier { get; init; }
    public required IReadOnlyList<InfiniteAPI.IAbility> Abilities { get; init; }
    public override bool Equals(object? obj) => obj is AbilityPool other && other.Identifier == Identifier;
    public override int GetHashCode() => Identifier.GetHashCode();

    #region Static

    public static readonly AbilityPool STANDARD =
        new()
        {
            Identifier = "standard",
            Abilities = []
        };
    public static readonly AbilityPool NEO =
        new()
        {
            Identifier = "neo",
            Abilities = []
        };
    public static readonly AbilityPool TACTICAL =
        new()
        {
            Identifier = "tactical",
            Abilities = []
        };
    public static IReadOnlyList<AbilityPool> Registry { get; } =
    [
        STANDARD,
        NEO,
        TACTICAL,
    ];

    private static IReadOnlyDictionary<string, AbilityPool> _idMap { get; } = new Dictionary<string, AbilityPool>(Registry.Map(x => new KeyValuePair<string, AbilityPool>(x.Identifier, x)));
    public static AbilityPool ByIdentifier(string identifier) => _idMap.TryGetValue(identifier, out var v) ? v : throw new($"No defined ability pool exists with identifier {identifier}");

    #endregion
}