namespace SixShaded.Wania.Shared.GameConfig;

public sealed class WaniaModifier
{
    private WaniaModifier() { }
    public required string Identifier { get; init; }
    public required InfiniteAPI.GameModifier Modifier { get; init; }
    public override bool Equals(object? obj) => obj is WaniaModifier other && other.Identifier == Identifier;
    public override int GetHashCode() => Identifier.GetHashCode();

    #region Static

    /// <summary>
    /// Players gain 1 additional energy per turn that can only be used on defenses, utilities, or discarding.
    /// </summary>
    public static readonly WaniaModifier NEO =
        new()
        {
            Identifier = "neo",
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
        new()
        {
            Identifier = "mutative",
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
        new()
        {
            Identifier = "tactical",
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

    private static IReadOnlyDictionary<string, WaniaModifier> _idMap { get; } = new Dictionary<string, WaniaModifier>(Registry.Map(x => new KeyValuePair<string, WaniaModifier>(x.Identifier, x)));
    public static WaniaModifier ByIdentifier(string identifier) => _idMap.TryGetValue(identifier, out var v) ? v : throw new($"No defined wania modifier exists with identifier {identifier}");
    #endregion
}