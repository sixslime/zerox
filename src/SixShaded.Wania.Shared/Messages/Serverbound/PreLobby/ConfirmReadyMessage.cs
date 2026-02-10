namespace SixShaded.Wania.Shared.Messages.Serverbound.PreLobby;

using MessageData.PreLobby;
public sealed record ConfirmReadyMessage : IServerboundMessage
{
    public required Guid ConfirmId { get; init; }
}