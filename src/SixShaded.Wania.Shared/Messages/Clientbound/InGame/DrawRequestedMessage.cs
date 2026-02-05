namespace SixShaded.Wania.Shared.Messages.Clientbound.InGame;

public sealed record DrawRequestedMessage : IClientboundMessage
{
    public required TurnCode TurnCode { get; init; }
    public required EPlayerSide InitiatingSide { get; init; }
    public required IOption<DateTime> Timeout { get; init; }
}