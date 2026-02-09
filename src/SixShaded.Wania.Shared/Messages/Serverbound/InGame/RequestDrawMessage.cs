namespace SixShaded.Wania.Shared.Messages.Serverbound.InGame;

using MessageData;
using MessageData.InGame;

public sealed record RequestDrawMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
}