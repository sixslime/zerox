namespace SixShaded.Matrim.Server.Messages;

public readonly struct TurnCode(EPlayerSide playingSide)
{
    private readonly Guid _id = Guid.NewGuid();
    public EPlayerSide PlayingSide { get; } = playingSide;
}