namespace SixShaded.Wania.Shared.Messages.Clientbound.InGame;

using MessageData;

public sealed record TurnStartMessage : IClientboundMessage
{
    public required TurnCode TurnCode { get; init; }
    public required IOption<DateTime> Timeout { get; init; }
}