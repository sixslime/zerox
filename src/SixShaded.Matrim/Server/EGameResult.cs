namespace SixShaded.Matrim.Server;

public abstract record EGameResult
{
    public required TurnSnapshot[] TurnHistory { get; init; }
    public sealed record Completed : EGameResult
    {
        public required EProcessorHalt.Completed Completion { get; init; }
    }

    public sealed record Forfeit : EGameResult
    {
        public required EPlayerSide Forfeiter { get; init; }
    }

    public sealed record AgreedDraw : EGameResult
    {

    }
}