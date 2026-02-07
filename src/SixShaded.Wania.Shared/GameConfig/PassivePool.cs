namespace SixShaded.Wania.Shared.GameConfig;

public sealed class PassivePool
{
    internal PassivePool() { }
    public required string Identifier { get; init; }
    public required IReadOnlyList<InfiniteAPI.PlayerModifier> Passives { get; init; }
    public override bool Equals(object? obj) => obj is PassivePool other && other.Identifier == Identifier;
    public override int GetHashCode() => Identifier.GetHashCode();

    #region Static

    public static readonly PassivePool STANDARD =
        new()
        {
            Identifier = "standard",
            Passives = []
        };
    public static readonly PassivePool NEO =
        new()
        {
            Identifier = "neo",
            Passives = []
        };
    public static readonly PassivePool TACTICAL =
        new()
        {
            Identifier = "standard",
            Passives = []
        };
    public static IReadOnlyList<PassivePool> Registry { get; } =
    [
        STANDARD,
        NEO,
        TACTICAL,
    ];

    private static IReadOnlyDictionary<string, PassivePool> _idMap { get; } = new Dictionary<string, PassivePool>(Registry.Map(x => new KeyValuePair<string, PassivePool>(x.Identifier, x)));
    public static PassivePool ByIdentifier(string identifier) => _idMap.TryGetValue(identifier, out var v) ? v : throw new($"No defined passive pool exists with identifier {identifier}");

    #endregion
}