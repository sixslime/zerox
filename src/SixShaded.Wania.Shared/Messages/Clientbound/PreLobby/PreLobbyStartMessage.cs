namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby;

using Data;

public sealed record PreLobbyStartMessage : IClientboundMessage
{
    public required IStateFZO InitialState { get; init; }
}