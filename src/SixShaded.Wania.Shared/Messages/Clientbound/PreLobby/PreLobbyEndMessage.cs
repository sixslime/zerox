namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby;

using MessageData;
using MessageData.PreLobby;

public sealed record PreLobbyEndMessage : IClientboundMessage
{
    public required KeyValuePair<EPlayerSide, CompletedSelections>[] PlayerSelections { get; init; }
}