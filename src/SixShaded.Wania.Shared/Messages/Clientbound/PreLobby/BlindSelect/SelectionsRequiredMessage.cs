namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby.BlindSelect;

using MessageData.GameConfig;

public sealed record SelectionsRequiredMessage : IClientboundMessage
{
    public required ENamedOrCustom<CustomWaniaConfig> Config { get; init; }
}