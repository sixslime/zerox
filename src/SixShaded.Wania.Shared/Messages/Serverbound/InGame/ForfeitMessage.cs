namespace SixShaded.Wania.Shared.Messages.Serverbound.InGame;

public sealed record ForfeitMessage : IInGameMessage
{
    public required TurnCode TurnCode { get; init; }
    public required bool Force { get; init; }
}