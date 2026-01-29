namespace SixShaded.Matrim.Server;

internal record GameEndSnapshot
{
    public required TurnSelections Selections { get; init; }
    public required EProcessorHalt.Completed Result { get; init; }

}