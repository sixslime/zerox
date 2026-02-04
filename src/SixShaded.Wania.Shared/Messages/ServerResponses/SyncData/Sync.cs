namespace SixShaded.Wania.Shared.Messages.ServerResponses.SyncData;

public sealed record Sync : IServerResponse
{
    public required EGameData GameData { get; init; }
}