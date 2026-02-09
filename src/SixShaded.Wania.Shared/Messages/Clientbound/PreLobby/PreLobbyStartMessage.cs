namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby;

using MessageData;

public sealed record PreLobbyStartMessage : IClientboundMessage
{
    public required IStateFZO InitialState { get; init; }
}