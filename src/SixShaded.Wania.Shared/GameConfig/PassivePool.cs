namespace SixShaded.Wania.Shared.GameConfig;

using MessageData.GameConfig;
public sealed class PassivePool
{
    public PassivePool()
    {
        Identifier = null;
    }
    private PassivePool(string identifier)
    {
        Identifier = identifier;
    }
    public string? Identifier { get; }
    public required IReadOnlyList<InfiniteAPI.PlayerModifier> Passives { get; init; }

    public ENamedOrCustom<CustomPassivePool> ToMessageData() =>
        Identifier is not null
            ? new ENamedOrCustom<CustomPassivePool>.Named
            {
                Identifier = Identifier,
            }
            : new ENamedOrCustom<CustomPassivePool>.Custom
            {
                CustomInfo =
                    new()
                    {
                        Passives = Passives,
                    }
            };
    #region Static

    public static readonly PassivePool STANDARD =
        new("standard")
        {
            Passives = []
        };
    public static readonly PassivePool NEO =
        new("neo")
        {
            Passives = []
        };
    public static readonly PassivePool TACTICAL =
        new("tactical")
        {
            Passives = []
        };
    public static IReadOnlyList<PassivePool> Registry { get; } =
    [
        STANDARD,
        NEO,
        TACTICAL,
    ];

    // 'x.Identifier!' is fine because we should never have a custom/unnamed entry in Registry.
    private static IReadOnlyDictionary<string, PassivePool> _idMap { get; } = new Dictionary<string, PassivePool>(Registry.Map(x => new KeyValuePair<string, PassivePool>(x.Identifier!, x)));
    public static PassivePool ByIdentifier(string identifier) => _idMap.TryGetValue(identifier, out var v) ? v : throw new($"No defined passive pool exists with identifier {identifier}");

    #endregion
}