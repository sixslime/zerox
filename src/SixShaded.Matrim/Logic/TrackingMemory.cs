namespace SixShaded.Matrim.Logic;

internal class TrackingMemory(IMemoryFZO implementation) : IMemoryFZO
{
    public IMemoryFZO Implementation { get; } = implementation;
    IEnumerable<ITiple<Addr, Rog>> IMemoryFZO.Objects => Implementation.Objects;

    IEnumerable<Mel> IMemoryFZO.Mellsanos => Implementation.Mellsanos;

    IEnumerable<ITiple<MellsanoID, int>> IMemoryFZO.MellsanoMutes => Implementation.MellsanoMutes;

    IOption<R> IMemoryFZO.GetObject<R>(IRoda<R> address) => Implementation.GetObject(address);

    IEnumerable<ITiple<IRoveggi<D>, R>> IMemoryFZO.GetRovedanggiAssignmentsOfType<D, R>() => Implementation.GetRovedanggiAssignmentsOfType<D, R>();

    int IMemoryFZO.GetMellsanoMuteCount(MellsanoID mellsanoId) => Implementation.GetMellsanoMuteCount(mellsanoId);
    public IMemoryFZO WithOperation(EMemoryOperation operation) => throw new NotImplementedException();
}