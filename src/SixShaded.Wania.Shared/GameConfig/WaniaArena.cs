namespace SixShaded.Wania.Shared.GameConfig;

using MessageData.GameConfig;
public sealed class WaniaArena
{
    public WaniaArena()
    {
        Identifier = null;
    }
    private WaniaArena(string identifier)
    {
        Identifier = identifier;
    }
    public string? Identifier { get; }
    public required InfiniteAPI.Arena Arena { get; init; }

    public ENamedOrCustom<CustomWaniaArena> ToMessageData() =>
        Identifier is not null
            ? new ENamedOrCustom<CustomWaniaArena>.Named
            {
                Identifier = Identifier,
            }
            : new ENamedOrCustom<CustomWaniaArena>.Custom
            {
                CustomInfo =
                    new()
                    {
                        Arena = Arena,
                    }
            };
    #region Static

    public static readonly WaniaArena ORIGINS =
        new("origins")
        {
            Arena =
                new()
                {
                    Key =
                        new()
                        {
                            {
                                '.', new InfiniteAPI.EHexType.Open()
                            },
                            {
                                'o', new InfiniteAPI.EHexType.Wall()
                            },
                            {
                                'C', new InfiniteAPI.EHexType.Control()
                            },
                            {
                                'B', new InfiniteAPI.EHexType.Base()
                                {
                                    OwnerId = "blue",
                                    UnitSpawn = "blue",
                                }
                            },
                            {
                                'R', new InfiniteAPI.EHexType.Base()
                                {
                                    OwnerId = "red",
                                    UnitSpawn = "red",
                                }
                            },
                        },

                    // TODO
                    Layout = "",
                },
        };

    public static IReadOnlyList<WaniaArena> Registry { get; } =
    [
        ORIGINS,
    ];

    // 'x.Identifier!' is fine because we should never have a custom/unnamed entry in Registry.
    private static IReadOnlyDictionary<string, WaniaArena> _idMap { get; } = new Dictionary<string, WaniaArena>(Registry.Map(x => new KeyValuePair<string, WaniaArena>(x.Identifier!, x)));
    public static WaniaArena ByIdentifier(string identifier) => _idMap.TryGetValue(identifier, out var v) ? v : throw new($"No defined wania arena exists with identifier {identifier}");
    #endregion
}