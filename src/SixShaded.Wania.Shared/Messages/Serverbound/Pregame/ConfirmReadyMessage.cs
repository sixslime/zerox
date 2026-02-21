namespace SixShaded.Wania.Shared.Messages.Serverbound.Pregame;

using MessageData.PreLobby;
public sealed record ConfirmReadyMessage : IServerboundMessage
{
    public required Guid ConfirmId { get; init; }
}