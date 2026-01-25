namespace SixShaded.FourZeroOne.Handles.Defined;

internal class MemoryHandle(FZOSpec.IMemoryFZO implementation) : IMemory
{
    private readonly FZOSpec.IMemoryFZO _implementation = implementation;
    FZOSpec.IMemoryFZO IMemory.InternalValue => _implementation;
    IEnumerable<ITiple<Addr, Rog>> IMemory.Objects => _implementation.Objects;
    IEnumerable<Mel> IMemory.Mellsanos => _implementation.Mellsanos;
    IEnumerable<ITiple<IRoveggi<D>, R>> IMemory.GetRovedanggiAssignmentsOfType<D, R>() => _implementation.GetRovedanggiAssignmentsOfType<D, R>();
    IOption<R> IMemory.GetObject<R>(IRoda<R> address) => _implementation.GetObject(address);
    RogOpt IMemory.GetObjectUnsafe(Addr address) => _implementation.GetObject(address);
    IMemory IMemory.WithOperation(FZOSpec.EMemoryOperation operation) => _implementation.WithOperation(operation).ToHandle();
}