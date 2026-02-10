namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby;

using MessageData;
using MessageData.PreLobby;

public sealed record PreLobbyAbortedMessage : IClientboundMessage
{
    public required EPlayerSide AbortingPlayer { get; init; }
}