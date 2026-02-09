namespace SixShaded.Wania.Shared.Messages.ServerResponses.SyncConfig;

using MessageData.GameConfig;

public sealed record Sync : IServerResponse
{
    public required ENamedOrCustom<CustomWaniaConfig> Config { get; init; }
}