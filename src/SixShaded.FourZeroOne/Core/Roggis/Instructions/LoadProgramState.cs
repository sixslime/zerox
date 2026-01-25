namespace SixShaded.FourZeroOne.Core.Roggis.Instructions;

using FZOSpec;

/// <summary>
/// intentionally keeps dynamic rodas.
/// </summary>
public sealed record LoadProgramState : Roggi.Defined.Instruction
{
    public required ProgramState State { get; init; }

    public override IEnumerable<EMemoryOperation> GetMemoryOperations(IMemory previousMemory) =>
    [
        new EMemoryOperation.ClearRodas
        {
            Rodas = State.Memory.Objects.FilterMap(x => x.A.MaybeA<ILoadOverridingRoda<Rog>>()).ToArray(),
        },
        new EMemoryOperation.WriteObjects<Rog>()
        {
            Writes = previousMemory.Objects.Where(x => x.A is ILoadOverridingRoda<Rog>).ToArray(),
        },
    ];
    public override string ToString() => $"LOAD({State})";
}