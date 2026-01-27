namespace SixShaded.Matrim.Server.Messages.Clientbound;

public sealed record TurnStartMessage : IClientboundMessage
{
    public required TurnCode TurnCode { get; init; }
    public required StateFZOUniversalHash StateHash { get; init; }
    public required DateTime Timeout { get; init; }
}