namespace SixShaded.Wania.Shared.Messages.Serverbound.InGame;

public sealed record RequestDrawMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
}