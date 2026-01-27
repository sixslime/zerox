namespace SixShaded.FourZeroOne.FZOSpec;

public interface IMemoryFZO
{
    public IReadOnlyCollection<ITiple<Addr, Rog>> Objects { get; }

    // Mellsanos is an ordered sequence allowing duplicates.
    // 'WithMellsanos' appends.
    // 'WithoutMellsanos' removes the *first* instance of each mellsano in sequence.
    // Mellsanos have a public ID assigned at creation, equality is based on ID.
    public IReadOnlyCollection<Mel> Mellsanos { get; }
    public IReadOnlyCollection<ITiple<MellsanoID, int>> MellsanoMutes { get; }

    public IOption<R> GetObject<R>(IRoda<R> address)
        where R : class, Rog;

    public IEnumerable<ITiple<IRoveggi<D>, R>> GetRovedanggiAssignmentsOfType<D, R>()
        where D : Rovedantu<R>
        where R : class, Rog;

    public int GetMellsanoMuteCount(MellsanoID mellsanoId);

    public IMemoryFZO WithOperation(EMemoryOperation operation);
}