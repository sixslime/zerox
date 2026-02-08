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
    public required AbilityPool PassivePool { get; init; }
    public required EPoolSelectMethod AbilitySelection { get; init; }
    public required EPoolSelectMethod PassiveSelection { get; init; }
    public static IReadOnlyList<WaniaConfig> Registry { get; } =
    [
        
    ];

    private static IReadOnlyDictionary<string, WaniaConfig> _idMap { get; } = new Dictionary<string, WaniaConfig>(Registry.Map(x => new KeyValuePair<string, WaniaConfig>(x.Identifier, x)));
    public static WaniaConfig ByIdentifier(string identifier) => _idMap.TryGetValue(identifier, out var v) ? v : throw new($"No defined wania config exists with identifier {identifier}");
}