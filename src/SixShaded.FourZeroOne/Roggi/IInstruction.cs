namespace SixShaded.FourZeroOne.Roggi;

public interface IInstruction : Rog
{
    public IEnumerable<FZOSpec.EMemoryOperation> GetMemoryOperations(IMemory memory);
}