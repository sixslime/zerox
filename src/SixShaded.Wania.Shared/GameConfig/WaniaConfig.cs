namespace SixShaded.Wania.Shared.GameConfig;

using MessageData.GameConfig;
using MessageData.Pregame;

// DEV: yes these could totally all inherit from the same abstract class, and no i do not give a fuck.
public sealed class WaniaConfig
{
    public WaniaConfig()
    {
        Identifier = null;
    }

    private WaniaConfig(string identifier)
    {
        Identifier = identifier;
    }

    public string? Identifier { get; }
    public required AbilityPool AbilityPool { get; init; }
    public required PassivePool PassivePool { get; init; }
    public required WaniaArena Arena { get; init; }
    public required EPoolSelectMethod AbilityPicking { get; init; }
    public required EPoolSelectMethod PassivePicking { get; init; }
    public required EPoolSelectMethod AbilityBanning { get; init; }
    public required EPoolSelectMethod PassiveBanning { get; init; }
    public required IReadOnlyList<WaniaModifier> Modifiers { get; init; }

    public ENamedOrCustom<CustomWaniaConfig> ToMessageData() =>
        Identifier is not null
            ? new ENamedOrCustom<CustomWaniaConfig>.Named
            {
                Identifier = Identifier,
            }
            : new ENamedOrCustom<CustomWaniaConfig>.Custom
            {
                CustomInfo =
                    new()
                    {
                        AbilityPool = AbilityPool.ToMessageData(),
                        PassivePool = PassivePool.ToMessageData(),
                        AbilityPicking = AbilityPicking,
                        PassivePicking = PassivePicking,
                        AbilityBanning = AbilityBanning,
                        PassiveBanning = PassiveBanning,
                        Modifiers = Modifiers.Map(x => x.ToMessageData()).ToArray(),
                        Arena = Arena.ToMessageData(),
                    }
            };

    public EPoolSelectMethod GetSelectMethodByPhase(ESelectionPhase phase) =>
        phase switch
        {
            ESelectionPhase.PassiveBanning => PassiveBanning,
            ESelectionPhase.AbilityBanning => AbilityBanning,
            ESelectionPhase.PassivePicking => PassivePicking,
            ESelectionPhase.AbilityPicking => AbilityPicking,
            _ => throw new NotSupportedException()
        };
    #region Static

    public static readonly WaniaConfig STANDARD =
        new("standard")
        {
            AbilityPool = AbilityPool.STANDARD,
            AbilityPicking =
                new EPoolSelectMethod.BlindSelect
                {
                    Count = 8,
                },
            AbilityBanning = 
                new EPoolSelectMethod.BlindSelect
                {
                    Count = 0
                },
            PassivePool = PassivePool.STANDARD,
            PassivePicking =
                new EPoolSelectMethod.BlindSelect
                {
                    Count = 1,
                },
            PassiveBanning =
                new EPoolSelectMethod.BlindSelect
                {
                    Count = 0
                },
            Modifiers = [],
            Arena = WaniaArena.ORIGINS,
        };
    public static readonly WaniaConfig NEO =
        new("neo")
        {
            AbilityPool = AbilityPool.NEO,
            PassivePool = PassivePool.NEO,
            Modifiers = [WaniaModifier.NEO],
            AbilityPicking = STANDARD.AbilityPicking,
            AbilityBanning = STANDARD.AbilityBanning,
            PassivePicking = STANDARD.PassivePicking,
            PassiveBanning = STANDARD.PassiveBanning,
            Arena = STANDARD.Arena,
        };
    public static readonly WaniaConfig TACTICAL =
        new("tactical")
        {
            AbilityPool = AbilityPool.TACTICAL,
            PassivePool = PassivePool.TACTICAL,
            Modifiers = [WaniaModifier.TACTICAL],
            AbilityPicking = STANDARD.AbilityPicking,
            AbilityBanning = STANDARD.AbilityBanning,
            PassivePicking = STANDARD.PassivePicking,
            PassiveBanning = STANDARD.PassiveBanning,
            Arena = STANDARD.Arena,
        };
    public static readonly WaniaConfig QUICK_STANDARD = QuickConfigOf(STANDARD);
    public static readonly WaniaConfig QUICK_NEO = QuickConfigOf(NEO);
    public static readonly WaniaConfig QUICK_TACTICAL = QuickConfigOf(TACTICAL);

    private static WaniaConfig QuickConfigOf(WaniaConfig original) =>
        new("quick_" + original.Identifier)
        {
            AbilityPicking =
                new EPoolSelectMethod.Randomized
                {
                    Count = null,
                },
            PassivePicking =
                new EPoolSelectMethod.BlindSelect
                {
                    Count = 0,
                },
            AbilityBanning = 
                new EPoolSelectMethod.BlindSelect()
                {
                    Count = 0,
                },
            PassiveBanning =
                new EPoolSelectMethod.BlindSelect()
                {
                    Count = 0,
                },
            AbilityPool = original.AbilityPool,
            PassivePool = original.PassivePool,
            Modifiers = original.Modifiers,
            Arena = original.Arena,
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

    // 'x.Identifier!' is fine because we should never have a custom/unnamed entry in Registry.
    private static IReadOnlyDictionary<string, WaniaConfig> _idMap { get; } = new Dictionary<string, WaniaConfig>(Registry.Map(x => new KeyValuePair<string, WaniaConfig>(x.Identifier!, x)));
    public static WaniaConfig ByIdentifier(string identifier) => _idMap.TryGetValue(identifier, out var v) ? v : throw new($"No defined wania config exists with identifier {identifier}");

    #endregion
}