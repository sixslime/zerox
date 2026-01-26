namespace SixShaded.Matrim.Server;

public static class StandardRegistry
{
    public static readonly IReadOnlyList<DevNamed<InfiniteAPI.IAbility>> ABILITIES = [];
    public static readonly IReadOnlyList<DevNamed<InfiniteAPI.PlayerModifier>> PASSIVES = [];
    public static readonly IReadOnlyList<DevNamed<InfiniteAPI.GameModifier>> GAME_MODIFIERS = [];

    public static readonly IReadOnlyDictionary<string, int> ABILITY_NAME_INDEX_MAP = ABILITIES.Enumerate().Map(x => (x.value.DevName, x.index).Tiple()).ToPMap().AsReadOnlyDictionary();
    public static readonly IReadOnlyDictionary<string, int> PASSIVE_NAME_INDEX_MAP = PASSIVES.Enumerate().Map(x => (x.value.DevName, x.index).Tiple()).ToPMap().AsReadOnlyDictionary();
    public static readonly IReadOnlyDictionary<string, int> GAME_MODIFIER_NAME_INDEX_MAP = GAME_MODIFIERS.Enumerate().Map(x => (x.value.DevName, x.index).Tiple()).ToPMap().AsReadOnlyDictionary();

    public static int[] AbilitiesByName(params string[] names) => names.Map(x => ABILITY_NAME_INDEX_MAP[x]).ToArray();
    public static int[] PassivesByName(params string[] names) => names.Map(x => PASSIVE_NAME_INDEX_MAP[x]).ToArray();
    public static int[] GameModifiersByName(params string[] names) => names.Map(x => GAME_MODIFIER_NAME_INDEX_MAP[x]).ToArray();
    public record DevNamed<T>
    {
        public required string DevName { get; init; }
        public required T Value { get; init; }
    }
}