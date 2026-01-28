namespace SixShaded.FourZeroOne.FZOSpec;

public static class Extensions
{
    public static IMemoryFZO WithRoggi(this IMemoryFZO memory, Rog roggi) => memory.WithOperations(roggi.GetOperations(memory));
    public static IEnumerable<EMemoryOperation> GetOperations(this Rog roggi, IMemoryFZO memory) => roggi.Instructions.Map(x => x.GetMemoryOperations(memory.ToHandle())).Flatten();
    public static IMemoryFZO WithRoggi(this IMemoryFZO memory, RogOpt roggi) => roggi.Check(out var r) ? memory.WithRoggi(r) : memory;
    public static IMemoryFZO WithOperations(this IMemoryFZO memory, IEnumerable<EMemoryOperation> operations) => operations.AccumulateInto(memory, (mem, operation) => mem.WithOperation(operation));
    public static MemoryFZOUniversalHash GetUniversalHash(this IMemoryFZO memory) => new(memory);
    public static StateFZOUniversalHash GetUniversalHash(this IStateFZO memory) => new(memory);
    public static IEnumerable<IStateFZO.IMemoryNode> MemoryStack(this IStateFZO state)
    {
        if (state.Initialized.CheckNone(out var init)) yield break;
        foreach (var opNode in state.OperationStack)
        {
            foreach (var argNode in opNode.ArgRoggiStack)
            {
                yield return argNode.PostMemory;
            }
            yield return opNode.BaseMemory;
        }
        yield return new OriginMemoryNode(init.InitialMemory);
    }

    public static IOption<IStateFZO.IMemoryNode> CurrentMemory(this IStateFZO state)
    {
        if (state.Initialized.CheckNone(out var init)) return new None<IStateFZO.IMemoryNode>();
        foreach (var opNode in state.OperationStack)
        {
            foreach (var argNode in opNode.ArgRoggiStack)
            {
                return argNode.PostMemory.AsSome();
            }
            return opNode.BaseMemory.AsSome();
        }
        return new OriginMemoryNode(init.InitialMemory).AsSome();
    }

    public static IEnumerable<IStateFZO.IMemoryNode> MemoryStack(this IStateFZO.IOperationNode opNode)
    {
        foreach (var argNode in opNode.ArgRoggiStack)
        {
            yield return argNode.PostMemory;
        }
        yield return opNode.BaseMemory;
    }

    private class OriginMemoryNode(IMemoryFZO memory) : IStateFZO.IMemoryNode
    {
        public IMemoryFZO Memory { get; } = memory;
        public IReadOnlyCollection<EMemoryOperation> DifferenceSequence => [];
    }
}