namespace SixShaded.Wania.Shared.MessageData.PreLobby;

public abstract record ERequiredSelection
{
    public required ESelectionPhase SelectionPhase { get; init; }

    public sealed record Blind : ERequiredSelection
    {
        public required int Count { get; init; }
    }

    public sealed record Draft : ERequiredSelection
    {
        public required int TotalCount { get; init; }
        public required int InitialOffsetSize { get; init; }
        public required int BatchSize { get; init; }
        public required int ThisBatchIndex { get; init; }
        public required bool AllowCopying { get; init; }
    }
}