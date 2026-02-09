namespace SixShaded.Wania.Shared.Messages.ServerResponses.SyncConfig;

using Data.GameConfig;

public sealed record Sync : IServerResponse
{
    public required ENamedOrCustom<CustomWaniaConfig> Config { get; init; }
}