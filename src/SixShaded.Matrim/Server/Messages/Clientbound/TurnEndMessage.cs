namespace SixShaded.Matrim.Server.Messages.Clientbound;

public sealed record TurnEndMessage : IClientboundMessage
{
    public required TurnCode TurnCode { get; init; }
    public required StateFZOUniversalHash StateHash { get; init; }
    public required TurnSelections Selections { get; init; }
}