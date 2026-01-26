namespace SixShaded.Matrim.Server;

public interface IGamemode<TPlayer> where TPlayer : IGamemodePlayer
{
    public IReadOnlyList<InfiniteAPI.IAbility> Abilities { get; }
    public IReadOnlyList<InfiniteAPI.GameConfig
}