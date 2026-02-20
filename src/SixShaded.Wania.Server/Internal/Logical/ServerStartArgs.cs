namespace SixShaded.Wania.Server.Internal.Logical;

internal class ServerStartArgs
{
    public required FZOImplementationArgs FZOImplementation { get; init; }
    public required int ArenaSelection { get; init; }
    public int[] GameModifierSelections { get; init; } = [];
    public required TimeoutDurationArgs TimeoutDurations { get; init; }

    public class FZOImplementationArgs
    {
        public required IMemoryFZO EmptyMemory { get; init; }
        public required IProcessorFZO Processor { get; init; }
        public required IStateFZO State { get; init; }
    }

    public class TimeoutDurationArgs
    {
        public required TimeSpan? DrawRequest { get; init; }
        public required TimeSpan? Turn { get; init; }
        public required TimeSpan? UndoRequest { get; init; }
    }
}