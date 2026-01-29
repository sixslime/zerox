namespace SixShaded.Matrim.Server.Messages.Serverbound.DoTurn;

public sealed record DoTurnMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
    public required TurnSelections Selections { get; init; }
}