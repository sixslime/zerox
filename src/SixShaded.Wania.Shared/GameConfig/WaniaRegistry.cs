namespace SixShaded.Wania.Shared.GameConfig;

public static class WaniaRegistry
{
    public static IReadOnlyList<GameModifierEntry> Modifiers { get; } =
    [
        new()
        {
            Alias = "generative",
            Description = ["Both players' decks include all abilities in a random order."],
        },
        new()
        {
            Alias = "pure",
            Description = ["Passives are not used."],
        },
        new()
        {
            Alias = "neo",
            Description =
            [
                "Players gain 1 additional energy per turn that can only be used for defenses, utilities, or discarding",
                "Modifications to defenses, utilities, and passives."
            ],
        },
        new()
        {
            Alias = "mutative",
            Description =
            [
                "Players start with no passive.",
                "Players swap to a random new passive every 2 turn cycles."
            ],
        },
        new()
        {
            Alias = "tactical",
            Description =
            [
                "Players gain 2 additional energy per turn.",
                "Units cannot be the subject of standard moves more than twice per turn.",
                "Modifications to passives.",
            ],
        },
        new()
        {
            Alias = "arena",
            Description =
            [
                "Players must obtain 3 control to win.",
                "If a player would gain control and their opponent has any control, subtract from their opponent's control instead.",
                "Units grant 1 control to their opponent when they are eliminated.",
                "Units start at 2 HP.",
                "Units can be revived for 2 energy.",
            ]
        }
    ];

    public static IReadOnlyList<(int, int)> ModifierIncompatibilities { get; } =
    [
        (1, 3),
        (2, 4),
    ];
    private static Dictionary<string, int> _modAliasMap { get; } = new(Modifiers.Enumerate().Map(x => new KeyValuePair<string, int>(x.value.Alias, x.index)));
    public static IOption<GameSetupSpec> GenerateSetupSpec(params int[] modifierIndicies)
    {
        var set = new HashSet<int>(modifierIndicies);
        foreach (var (a, b) in ModifierIncompatibilities)
        {
            if (set.Contains(a) && set.Contains(b)) return new None<GameSetupSpec>();
        }
        set.Clear();
        foreach (int i in modifierIndicies)
        {
            if (!set.Add(i)) continue;

        }
    }

    public static int[] ModifiersByAlias(params string[] aliases)
    {
        return aliases.Map(
            alias =>
                _modAliasMap.TryGetValue(alias, out int i) ? i : throw new($"No modifier exists with alias '{alias}'"))
            .ToArray();
    }
}