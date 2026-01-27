namespace SixShaded.Matrim.Server;

public class GameStartArgs
{
    public required PlayerInfo BluePlayer { get; init; }
    public required PlayerInfo RedPlayer { get; init; }
    public required FZOImplementationArgs FZOImplementation { get; init; }
    public required int ArenaSelection { get; init; }
    public int[] GameModifierSelections { get; init; } = [];

    public class FZOImplementationArgs
    {
        public required IStateFZO State { get; init; }
        public required IProcessorFZO Processor { get; init; }
        public required IMemoryFZO EmptyMemory { get; init; }
    }
}