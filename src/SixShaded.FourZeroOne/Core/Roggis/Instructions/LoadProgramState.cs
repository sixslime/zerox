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
        new EMemoryOperation.LoadMemory()
        {
            LoadingMemory = State.Memory.InternalValue,
        }
    ];
    
    public override string ToString() => $"LOAD({State})";
}