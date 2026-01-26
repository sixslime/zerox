namespace SixShaded.Matrim.Server;

public class PlayerInfo<TPlayer> where TPlayer : IGamemodePlayer
{
    public required UserInfo User { get; init; }
    public required TPlayer GamePlayer { get; init; }
}