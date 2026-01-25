namespace SixShaded.FourZeroOne.FZOSpec;

public static class Extensions
{
    public static IMemoryFZO WithRoggi(this IMemoryFZO memory, Rog roggi) => roggi.Instructions.AccumulateInto(memory, (mem, instruction) => mem.WithOperations(instruction.GetMemoryOperations(mem.ToHandle())));
    public static IMemoryFZO WithRoggi(this IMemoryFZO memory, RogOpt roggi) => roggi.Check(out var r) ? memory.WithRoggi(r) : memory;
    public static IMemoryFZO WithOperations(this IMemoryFZO memory, IEnumerable<EMemoryOperation> operations) => operations.AccumulateInto(memory, (mem, operation) => mem.WithOperation(operation));
}