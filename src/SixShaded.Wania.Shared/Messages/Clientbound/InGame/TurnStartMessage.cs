namespace SixShaded.Wania.Shared.Messages.Clientbound.InGame;

public sealed record TurnStartMessage : IInGameMessage
{
    public required TurnCode TurnCode { get; init; }
    public required IOption<DateTime> Timeout { get; init; }
}