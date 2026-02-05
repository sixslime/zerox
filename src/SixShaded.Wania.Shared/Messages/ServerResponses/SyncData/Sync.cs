namespace SixShaded.Wania.Shared.Messages.ServerResponses.SyncData;

public sealed record Sync : IServerResponse
{
    public required EClientRole ClientRole { get; init; }
    public required EGameData GameData { get; init; }
}