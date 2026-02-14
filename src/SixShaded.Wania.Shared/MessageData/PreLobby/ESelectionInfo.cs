namespace SixShaded.Wania.Shared.MessageData.PreLobby;

public abstract record ESelectionInfo
{
    public sealed record Blind : ESelectionInfo
    {
        public required int Count { get; init; }
    }
    // LEFTOFF: figure out a schema to nicely keep track of selection history for sync data.
}