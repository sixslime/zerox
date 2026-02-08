namespace SixShaded.Wania.Shared.GameConfig;

// DEV: yes these could totally all inherit from the same abstract class, and no i do not give a fuck.
public sealed class WaniaConfig
{
    public WaniaConfig()
    {
        Identifier = "custom";
    }

    private WaniaConfig(string identifier)
    {
        Identifier = identifier;
    }

    public string Identifier { get; }
    public required AbilityPool AbilityPool { get; init; }
    public required PassivePool PassivePool { get; init; }
    public required EPoolSelectMethod AbilitySelection { get; init; }
    public required EPoolSelectMethod PassiveSelection { get; init; }
    public required IReadOnlyList<WaniaModifier> Modifiers { get; init; }

    #region Static

    public static readonly WaniaConfig STANDARD =
        new("standard")
        {
            AbilityPool = AbilityPool.STANDARD,
            AbilitySelection =
                new EPoolSelectMethod.BlindSelect
                {
                    Count = 8,
                },
            PassivePool = PassivePool.STANDARD,
            PassiveSelection =
                new EPoolSelectMethod.BlindSelect
                {
                    Count = 1,
                },
            Modifiers = [],
        };
    public static readonly WaniaConfig NEO =
        new("neo")
        {
            AbilityPool = AbilityPool.NEO,
            AbilitySelection = STANDARD.AbilitySelection,
            PassivePool = PassivePool.NEO,
            PassiveSelection = STANDARD.PassiveSelection,
            Modifiers = [WaniaModifier.NEO],
        };
    public static readonly WaniaConfig TACTICAL =
        new("tactical")
        {
            AbilityPool = AbilityPool.TACTICAL,
            AbilitySelection = STANDARD.AbilitySelection,
            PassivePool = PassivePool.TACTICAL,
            PassiveSelection = STANDARD.PassiveSelection,
            Modifiers = [WaniaModifier.TACTICAL],
        };
    public static readonly WaniaConfig QUICK_STANDARD = QuickConfigOf(STANDARD);
    public static readonly WaniaConfig QUICK_NEO = QuickConfigOf(NEO);
    public static readonly WaniaConfig QUICK_TACTICAL = QuickConfigOf(TACTICAL);

    private static WaniaConfig QuickConfigOf(WaniaConfig original) =>
        new("quick_" + original.Identifier)
        {
            AbilityPool = original.AbilityPool,
            AbilitySelection =
                new EPoolSelectMethod.Randomized
                {
                    Count = null,
                },
            PassivePool = original.PassivePool,
            PassiveSelection =
                new EPoolSelectMethod.BlindSelect
                {
                    Count = 0,
                },
            Modifiers = original.Modifiers,
        };

    public static IReadOnlyList<WaniaConfig> Registry { get; } =
    [
        STANDARD,
        NEO,
        TACTICAL,
        QUICK_STANDARD,
        QUICK_NEO,
        QUICK_TACTICAL,
    ];

    private static IReadOnlyDictionary<string, WaniaConfig> _idMap { get; } = new Dictionary<string, WaniaConfig>(Registry.Map(x => new KeyValuePair<string, WaniaConfig>(x.Identifier, x)));
    public static WaniaConfig ByIdentifier(string identifier) => _idMap.TryGetValue(identifier, out var v) ? v : throw new($"No defined wania config exists with identifier {identifier}");

    #endregion
}