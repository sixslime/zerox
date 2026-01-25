namespace SixShaded.FourZeroOne.Core.Roggis.Instructions;

using FZOSpec;

public sealed record Assign<R> : Roggi.Defined.Instruction
    where R : class, Rog
{
    public required IRoda<R> Roda { get; init; }
    public required IOption<R> Data { get; init; }

    public override IEnumerable<EMemoryOperation> GetMemoryOperations(IMemory _) =>
    [
        Data.Check(out var data)
            ? new EMemoryOperation.WriteObjects<R>()
            {
                Writes = [(Roda, data).Tiple()]
            }
            : new EMemoryOperation.ClearRodas()
            {
                Rodas = [Roda]
            }
    ];
    public override string ToString() => $"{Roda}<-{Data}";
}