namespace SixShaded.Wania.Shared.MessageData.PreLobby;

public abstract record EMadeSelection
{
    public required ESelectionPhase SelectionPhase { get; init; }
    public required int[] Selections { get; init; }

    public sealed record Blind : EMadeSelection
    {
    }

    public sealed record Draft : EMadeSelection
    {
        public required int BatchIndex { get; init; }
    }
}