namespace SixShaded.Matrim.Server.Messages.Clientbound;

public sealed record TurnProgressedMessage : IClientboundMessage
{
    public required TurnCode NewTurnCode { get; init; }
    public required int[][] Selections { get; init; }
}