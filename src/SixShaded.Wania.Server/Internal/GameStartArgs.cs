namespace SixShaded.Wania.Server.Internal;

internal class GameStartArgs
{
    public class FZOImplementationArgs
    {
        public required IStateFZO State { get; init; }
        public required IProcessorFZO Processor { get; init; }
        public required IMemoryFZO EmptyMemory { get; init; }
    }

    public class TimeoutDurationArgs
    {
        public required TimeSpan? Turn { get; init; }
        public required TimeSpan? DrawRequest { get; init; }
        public required TimeSpan? UndoRequest { get; init; }
    }

    public required PlayerClientInfo BluePlayer { get; init; }
    public required PlayerClientInfo RedPlayer { get; init; }
    public required FZOImplementationArgs FZOImplementation { get; init; }
    public required int ArenaSelection { get; init; }
    public int[] GameModifierSelections { get; init; } = [];
    public required TimeoutDurationArgs TimeoutDurations { get; init; }
}