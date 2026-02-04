namespace SixShaded.Wania.Shared.Messages.ServerResponses.InGame;

public sealed record Sync : IServerResponse
{
    public required EGameData GameData { get; init; }
}