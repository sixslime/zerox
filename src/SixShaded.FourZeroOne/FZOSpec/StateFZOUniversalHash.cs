namespace SixShaded.FourZeroOne.FZOSpec;

public readonly struct StateFZOUniversalHash
{
    public int Value { get; }
    public StateFZOUniversalHash(IStateFZO state)
    {
        var hash = new HashCode();
        hash.Add(state.OperationStack.Count);
        hash.Add(state.KorssaMutationStack.Count);
        if (state.OperationStack.GetAt(0).Check(out var opNode))
        {
            hash.Add(opNode.Operation.GetHashCode());
            hash.Add(opNode.BaseMemory.Memory.Objects.Count);
        }
        Value = hash.ToHashCode();
    }

    public override int GetHashCode() => Value;
}