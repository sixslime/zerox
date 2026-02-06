namespace SixShaded.Wania.Shared;

public static class StandardRegistry
{
    public record DevNamed<T>
    {
        public required string DevName { get; init; }
        public required T Value { get; init; }
    }

    public static readonly IReadOnlyList<DevNamed<InfiniteAPI.IAbility>> ABILITIES = [];
    public static readonly IReadOnlyList<DevNamed<InfiniteAPI.PlayerModifier>> PASSIVES = [];
    public static readonly IReadOnlyList<DevNamed<InfiniteAPI.Arena>> ARENAS = [];
    public static readonly IReadOnlyList<DevNamed<GameModifierEntry>> GAME_MODIFIERS =
    [
        new()
        {
            DevName = "generative",
            Value =
                new()
                {
                    Description = "Each players' ability deck includes all abilities in a random order."
                },
        },
        new()
        {
            DevName = "newstyle",
            Value =
                new()
                {
                    Description = "Each player gains 1 special energy per turn "
                }
        }
    ];
    public static readonly IReadOnlyDictionary<string, int> ABILITY_NAME_INDEX_MAP = ABILITIES.Enumerate().Map(x => (x.value.DevName, x.index).Tiple()).ToPMap().AsReadOnlyDictionary();
    public static readonly IReadOnlyDictionary<string, int> PASSIVE_NAME_INDEX_MAP = PASSIVES.Enumerate().Map(x => (x.value.DevName, x.index).Tiple()).ToPMap().AsReadOnlyDictionary();
    public static readonly IReadOnlyDictionary<string, int> ARENA_NAME_INDEX_MAP = ARENAS.Enumerate().Map(x => (x.value.DevName, x.index).Tiple()).ToPMap().AsReadOnlyDictionary();
    public static readonly IReadOnlyDictionary<string, int> GAME_MODIFIER_NAME_INDEX_MAP = GAME_MODIFIERS.Enumerate().Map(x => (x.value.DevName, x.index).Tiple()).ToPMap().AsReadOnlyDictionary();
    public static int[] AbilitiesByName(params string[] names) => names.Map(x => ABILITY_NAME_INDEX_MAP[x]).ToArray();
    public static int[] PassivesByName(params string[] names) => names.Map(x => PASSIVE_NAME_INDEX_MAP[x]).ToArray();
    public static int[] GameModifiersByName(params string[] names) => names.Map(x => GAME_MODIFIER_NAME_INDEX_MAP[x]).ToArray();
    public static int[] ArenasByName(params string[] names) => names.Map(x => ARENA_NAME_INDEX_MAP[x]).ToArray();
}