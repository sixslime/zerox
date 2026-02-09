namespace SixShaded.Wania.Shared.Messages.Serverbound.InGame;

using MessageData;
using MessageData.InGame;

public sealed record ForfeitMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
    public required bool Force { get; init; }
}