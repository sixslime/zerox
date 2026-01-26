namespace SixShaded.FourZeroOne.FZOSpec;

public abstract record EMemoryOperation
{
    public sealed record WriteObjects : EMemoryOperation
    {
        public required IEnumerable<ITiple<Addr, Rog>> Writes { get; init; }
    }

    public sealed record ClearRodas : EMemoryOperation
    {
        public required IEnumerable<Addr> Rodas { get; init; }
    }

    public sealed record AddMellsanos : EMemoryOperation
    {
        public required IEnumerable<Mel> Mellsanos { get; init; }
    }

    public sealed record MuteMellsanos : EMemoryOperation
    {
        public required IEnumerable<MellsanoID> MellsanoIDs { get; init; }
    }
    public sealed record UnmuteMellsanos : EMemoryOperation
    {
        public required IEnumerable<MellsanoID> MellsanoIDs { get; init; }
    }

    public sealed record LoadMemory : EMemoryOperation
    {
        public required IMemoryFZO LoadingMemory { get; init; }
    }
}