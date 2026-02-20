namespace SixShaded.Wania.Shared.GameConfig;

using MessageData.GameConfig;
public sealed class WaniaModifier
{
    public WaniaModifier()
    {
        Identifier = null;
    }
    private WaniaModifier(string identifier)
    {
        Identifier = identifier;
    }
    public string? Identifier { get; }
    public required InfiniteAPI.GameModifier Modifier { get; init; }

    public ENamedOrCustom<CustomWaniaModifier> ToMessageData() =>
        Identifier is not null
            ? new ENamedOrCustom<CustomWaniaModifier>.Named
            {
                Identifier = Identifier,
            }
            : new ENamedOrCustom<CustomWaniaModifier>.Custom
            {
                CustomInfo =
                    new()
                    {
                        Modifier = Modifier,
                    }
            };
    #region Static

    /// <summary>
    /// Players gain 1 additional energy per turn that can only be used on defenses, utilities, or discarding.
    /// </summary>
    public static readonly WaniaModifier NEO =
        new("neo")
        {
            Modifier =
                new()
                {
                    Definition = _ => throw new NotImplementedException(),
                },
        };

    /// <summary>
    /// Players only gain the effects of the i'th (wrapping) passive that they selected, where 'i' starts at -1 (no passive), incrementing every 2 turn cycles. <br></br>
    /// <i>To match old functionality, passive pool selection should be ALL and randomized.</i>
    /// </summary>
    public static readonly WaniaModifier MUTATIVE =
        new("mutative")
        {
            Modifier =
                new()
                {
                    Definition = _ => throw new NotImplementedException(),
                },
        };

    /// <summary>
    /// Players gain 2 additional energy per turn.<br></br>
    /// Units cannot standard move more than twice per turn.
    /// </summary>
    public static readonly WaniaModifier TACTICAL =
        new("tactical")
        {
            Modifier =
                new()
                {
                    Definition = _ => throw new NotImplementedException(),
                },
        };

    public static IReadOnlyList<WaniaModifier> Registry { get; } =
    [
        NEO,
        MUTATIVE,
    ];

    // 'x.Identifier!' is fine because we should never have a custom/unnamed entry in Registry.
    private static IReadOnlyDictionary<string, WaniaModifier> _idMap { get; } = new Dictionary<string, WaniaModifier>(Registry.Map(x => new KeyValuePair<string, WaniaModifier>(x.Identifier!, x)));
    public static WaniaModifier ByIdentifier(string identifier) => _idMap.TryGetValue(identifier, out var v) ? v : throw new($"No defined wania modifier exists with identifier {identifier}");
    #endregion
}