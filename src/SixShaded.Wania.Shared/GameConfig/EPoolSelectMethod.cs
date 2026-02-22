namespace SixShaded.Wania.Shared.GameConfig;

public abstract record EPoolSelectMethod
{
    /// <summary>
    /// Null represents entire pool.
    /// </summary>
    public required int? Count { get; init; }

    public sealed record BlindSelect : EPoolSelectMethod;
    public sealed record Randomized : EPoolSelectMethod;

    public sealed record DraftSelect : EPoolSelectMethod
    {
        public required int InitialOffsetSize { get; init; }
        public required int BatchSize { get; init; }
        public required bool AllowCopying { get; init; }
    }
}