namespace SixShaded.Wania.Server.Internal.Logical;

using Shared.MessageData;
using Shared.MessageData.InGame;

internal record GameEndSnapshot
{
    public required TurnSelections Selections { get; init; }
    public required EProcessorHalt.Completed Result { get; init; }
}