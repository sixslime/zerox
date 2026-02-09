namespace SixShaded.Wania.Shared.MessageData.GameConfig;

using Shared.GameConfig;

public sealed record CustomWaniaConfig
{
    public required ENamedOrCustom<CustomAbilityPool> AbilityPool { get; init; }
    public required ENamedOrCustom<CustomPassivePool> PassivePool { get; init; }
    public required EPoolSelectMethod AbilitySelection { get; init; }
    public required EPoolSelectMethod PassiveSelection { get; init; }
    public required ENamedOrCustom<CustomWaniaModifier>[] Modifiers { get; init; }
}