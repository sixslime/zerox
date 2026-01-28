namespace SixShaded.Matrim.Server;

public readonly struct TurnCode
{
    private readonly Guid _id = Guid.NewGuid();
    public EPlayerSide PlayingSide { get; init; }
    public int TurnIndex { get; init; }
}