namespace SixShaded.FourZeroOne.Core.Roggis.Instructions;

using FZOSpec;

public sealed record MellsanoAdd : Roggi.Defined.Instruction
{
    public required Mel Mellsano { get; init; }

    public override IEnumerable<EMemoryOperation> GetMemoryOperations(IMemory _) =>
    [
        new EMemoryOperation.AddMellsanos()
        {
            Mellsanos = [Mellsano]
        }
    ];
    public override string ToString() => $"<?>+{Mellsano}";
}