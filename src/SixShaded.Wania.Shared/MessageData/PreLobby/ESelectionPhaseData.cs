namespace SixShaded.Wania.Shared.MessageData.PreLobby;

public abstract record ESelectionPhaseData
{
    public required int Count { get; init; }
    public required ESelectionPhase SelectionPhase { get; init; }
    public sealed record Blind : ESelectionPhaseData
    {
        public required EPlayerSide[] HasSelected { get; init; }
    }

    public sealed record Draft : ESelectionPhaseData
    {
        public required int BatchSize { get; init; }
        public required int FirstBatchSize { get; init; }
        public required KeyValuePair<EPlayerSide, int[][]>[] BatchSelections { get; init; }
    }

    public sealed record Random : ESelectionPhaseData;
}