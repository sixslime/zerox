namespace SixShaded.Wania.Shared.Messages.Serverbound.InGame;

using Data;

public sealed record DenyDrawMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
}