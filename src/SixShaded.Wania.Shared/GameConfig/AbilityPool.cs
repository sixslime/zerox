namespace SixShaded.Wania.Shared.GameConfig;

using MessageData.GameConfig;
public sealed class AbilityPool
{
    public AbilityPool()
    {
        Identifier = null;
    }
    private AbilityPool(string identifier)
    {
        Identifier = identifier;
    }
    public string? Identifier { get; }
    public required IReadOnlyList<InfiniteAPI.IAbility> Abilities { get; init; }

    public ENamedOrCustom<CustomAbilityPool> ToMessageData() =>
        Identifier is not null
            ? new ENamedOrCustom<CustomAbilityPool>.Named
            {
                Identifier = Identifier,
            }
            : new ENamedOrCustom<CustomAbilityPool>.Custom
            {
                CustomInfo =
                    new()
                    {
                        Abilities = Abilities,
                    }
            };

    #region Static

    public static readonly AbilityPool STANDARD =
        new("standard")
        {
            Abilities = []
        };
    public static readonly AbilityPool NEO =
        new("neo")
        {
            Abilities = []
        };
    public static readonly AbilityPool TACTICAL =
        new("tactical")
        {
            Abilities = []
        };
    public static IReadOnlyList<AbilityPool> Registry { get; } =
    [
        STANDARD,
        NEO,
        TACTICAL,
    ];
    // 'x.Identifier!' is fine because we should never have a custom/unnamed entry in Registry.
    private static IReadOnlyDictionary<string, AbilityPool> _idMap { get; } = new Dictionary<string, AbilityPool>(Registry.Map(x => new KeyValuePair<string, AbilityPool>(x.Identifier!, x)));
    public static AbilityPool ByIdentifier(string identifier) => _idMap.TryGetValue(identifier, out var v) ? v : throw new($"No defined ability pool exists with identifier {identifier}");

    #endregion
}