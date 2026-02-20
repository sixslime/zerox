namespace SixShaded.Wania.Shared.MessageData.GameConfig;

using Shared.GameConfig;


public sealed record CustomWaniaConfig
{
    public required ENamedOrCustom<CustomAbilityPool> AbilityPool { get; init; }
    public required ENamedOrCustom<CustomPassivePool> PassivePool { get; init; }
    public required ENamedOrCustom<CustomWaniaArena> Arena { get; init; }
    public required EPoolSelectMethod AbilityPicking { get; init; }
    public required EPoolSelectMethod PassivePicking { get; init; }
    public required EPoolSelectMethod AbilityBanning { get; init; }
    public required EPoolSelectMethod PassiveBanning { get; init; }
    public required ENamedOrCustom<CustomWaniaModifier>[] Modifiers { get; init; }
}