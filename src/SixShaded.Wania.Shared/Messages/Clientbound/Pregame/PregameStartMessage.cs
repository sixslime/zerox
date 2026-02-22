namespace SixShaded.Wania.Shared.Messages.Clientbound.Pregame;

using SixShaded.Wania.Shared.MessageData.GameConfig;

public sealed record PregameStartMessage : IClientboundMessage
{
    public required ENamedOrCustom<CustomWaniaConfig> Config { get; init; }
}