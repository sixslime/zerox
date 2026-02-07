namespace SixShaded.Wania.Shared.GameConfig;

public static class WaniaRegistry
{
    public static IReadOnlyList<GameModifierEntry> Modifiers { get; } =
    [
        new()
        {
            Identifier = "generative",
            Description = ["Both players' decks include all abilities in a random order."],
        },
        new()
        {
            Identifier = "pure",
            Description = ["Passives are not used."],
        },
        new()
        {
            Identifier = "neo",
            Description =
            [
                "Players gain 1 additional energy per turn that can only be used for defenses, utilities, or discarding",
                "Modifications to defenses, utilities, and passives."
            ],
        },
        new()
        {
            Identifier = "mutative",
            Description =
            [
                "Players start with no passive.",
                "Players swap to a random new passive every 2 turn cycles."
            ],
        },
        new()
        {
            Identifier = "tactical",
            Description =
            [
                "Players gain 2 additional energy per turn.",
                "Units cannot be the subject of standard moves more than twice per turn.",
                "Modifications to passives.",
            ],
        },
        new()
        {
            Identifier = "arena",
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

    public static IReadOnlyList<(string, string)> ModifierIncompatibilities { get; } =
    [
        ("pure", "mutative"),
        ("neo", "tactical"),
    ];
    private static Dictionary<string, GameModifierEntry> _modMap { get; } = new(Modifiers.Map(mod => new KeyValuePair<string, GameModifierEntry>(mod.Identifier, mod)));
    public static IOption<GameSetupSpec> GenerateSetupSpec(params GameModifierEntry[] modifiers)
    {
        var set = new HashSet<GameModifierEntry>(modifiers);
        foreach (var (a, b) in ModifierIncompatibilities)
        {
            if (set.Contains(_modMap[a]) && set.Contains(_modMap[b])) return new None<GameSetupSpec>();
        }
        set.Clear();
        foreach (var mod in modifiers)
        {
            if (!set.Add(mod)) continue;

        }
    }

    public static IOption<GameSetupSpec> GenerateSetupSpec(params string[] modifierIdentifiers) => GenerateSetupSpec(ModifiersByIdentifier(modifierIdentifiers));
    public static GameModifierEntry[] ModifiersByIdentifier(params string[] identifiers)
    {
        return identifiers.Map(x => _modMap[x]).ToArray();
    }

}