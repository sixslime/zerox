namespace SixShaded.Matrim.Server;

public readonly struct TurnCode()
{
    private readonly Guid _id = Guid.NewGuid();
    public required EPlayerSide PlayingSide { get; init; }
    public required int TurnIndex { get; init; }
}