namespace SixShaded.FourZeroOne.Roggi.Defined;

public abstract record Instruction : Roggi, IInstruction
{
    public abstract IEnumerable<FZOSpec.EMemoryOperation> GetMemoryOperations(IMemory memory);
    public override IEnumerable<IInstruction> Instructions => [this];
}