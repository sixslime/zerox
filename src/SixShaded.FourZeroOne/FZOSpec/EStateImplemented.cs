namespace SixShaded.FourZeroOne.FZOSpec;

public abstract record EStateImplemented
{
    public required Kor Korssa { get; init; }
    public IEnumerable<EMemoryOperation> MemoryOperations { get; init; } = [];
    public sealed record MetaExecute : EStateImplemented { }
    public sealed record RealizeProxy : EStateImplemented { }
}