namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby;

using MessageData.GameConfig;

public sealed record PreLobbyStartMessage : IClientboundMessage
{
    public required ENamedOrCustom<CustomWaniaConfig> Config { get; init; }
}