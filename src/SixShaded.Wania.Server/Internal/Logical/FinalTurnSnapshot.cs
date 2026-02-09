namespace SixShaded.Wania.Server.Internal.Logical;

using MessageData;

internal record GameEndSnapshot
{
    public required TurnSelections Selections { get; init; }
    public required EProcessorHalt.Completed Result { get; init; }
}