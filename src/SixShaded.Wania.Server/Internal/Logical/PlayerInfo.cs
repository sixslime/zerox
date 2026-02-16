namespace SixShaded.Wania.Server.Internal.Logical;

internal record PlayerInfo
{
    public required InfiniteAPI.IAbility[] Abilities { get; init; }
    public required InfiniteAPI.PlayerModifier[] Passives { get; init; }
}
