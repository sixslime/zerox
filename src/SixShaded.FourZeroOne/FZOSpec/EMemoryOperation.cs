namespace SixShaded.FourZeroOne.FZOSpec;

public abstract record EMemoryOperation
{
    public sealed record WriteObjects<R> : EMemoryOperation
    where R : class, Rog
    {
        public required IEnumerable<ITiple<IRoda<R>, R>> Writes { get; init; }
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
}