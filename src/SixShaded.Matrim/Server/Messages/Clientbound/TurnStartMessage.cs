namespace SixShaded.Matrim.Server.Messages.Clientbound;

public sealed record TurnStartMessage : IClientboundMessage
{
    public required TurnCode TurnCode { get; init; }
    public required IOption<DateTime> Timeout { get; init; }
}