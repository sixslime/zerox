namespace SixShaded.FourZeroOne.Handles;

public interface IMemory
{
    public FZOSpec.IMemoryFZO InternalValue { get; }
    public IEnumerable<ITiple<Addr, Rog>> Objects { get; }
    public IEnumerable<Mel> Mellsanos { get; }
    public IEnumerable<ITiple<IRoveggi<D>, R>> GetRovedanggiAssignmentsOfType<D, R>()
        where D : Rovedantu<R>
        where R : class, Rog;
    public IOption<R> GetObject<R>(IRoda<R> address)
        where R : class, Rog;

    public RogOpt GetObjectUnsafe(Addr address);
    public IMemory WithOperation(FZOSpec.EMemoryOperation operation);
}