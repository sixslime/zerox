namespace SixShaded.MinimaFZO;

using FourZeroOne.Mellsano;
using FourZeroOne.Roggi;
using FourZeroOne.Roveggi;

public record MinimaMemoryFZO : IMemoryFZO
{
    private PMap<MellsanoID, int> _mellsanoMutes { get; init; }
    private PSequence<Mel> _mellsanos { get; init; }
    private PMap<Addr, Rog> _objects { get; init; }

    public MinimaMemoryFZO()
    {
        _objects = new();
        _mellsanos = new();
        _mellsanoMutes = new();
    }

    IReadOnlyCollection<ITiple<Addr, Rog>> IMemoryFZO.Objects => _objects.AsReadOnlyCollection();
    IReadOnlyCollection<Mel> IMemoryFZO.Mellsanos => _mellsanos.AsReadOnlyCollection();
    IReadOnlyCollection<ITiple<MellsanoID, int>> IMemoryFZO.MellsanoMutes => _mellsanoMutes.AsReadOnlyCollection();
    IOption<R> IMemoryFZO.GetObject<R>(IRoda<R> address) => _objects.At(address).RemapAs(x => (R)x);

    public IEnumerable<ITiple<IRoveggi<D>, R>> GetRovedanggiAssignmentsOfType<D, R>()
        where D : Rovedantu<R>
        where R : class, Rog =>
        _objects.Elements.FilterMap(
        x =>
            x.A is RovedanggiWrapper<R>
            {
                Roveggi: IRoveggi<D> roveggi
            }
                ? (roveggi, (R)x.B).Tiple().AsSome()
                : new None<ITiple<IRoveggi<D>, R>>());

    int IMemoryFZO.GetMellsanoMuteCount(MellsanoID mellsanoId) => _mellsanoMutes.At(mellsanoId).Or(0);

    public IMemoryFZO WithOperation(EMemoryOperation operation) =>
        operation switch
        {
            EMemoryOperation.ClearRodas v => this with
            {
                _objects = _objects.WithoutEntries(v.Rodas),
            },
            EMemoryOperation.WriteObjects v => this with
            {
                _objects = _objects.WithEntries(v.Writes),
            },
            EMemoryOperation.AddMellsanos v => this with
            {
                _mellsanos = _mellsanos.WithEntries(v.Mellsanos),
            },
            EMemoryOperation.MuteMellsanos v => this with
            {
                _mellsanoMutes =
                _mellsanoMutes.WithEntries(
                v.MellsanoIDs.Map(
                    mute =>
                        (mute, _mellsanoMutes.At(mute).Or(0) + 1))
                    .Tipled()),
            },
            EMemoryOperation.UnmuteMellsanos v => this with
            {
                _mellsanoMutes =
                v.MellsanoIDs.AccumulateInto(
                _mellsanoMutes,
                (countMap, x) =>
                    countMap.WithEntries((x, countMap.At(x).Or(0) - 1).Tiple())
                        .WithoutEntries<PMap<MellsanoID, int>, MellsanoID>(countMap.At(x).Or(0) > 0 ? [] : [x])),
            },
            EMemoryOperation.LoadMemory v => new()
            {
                _mellsanos = v.LoadingMemory.Mellsanos.ToPSequence(),
                // DEV: I'm pretty sure mutes should stay unchanged, if inherited, could lead to infinite mellsano application.
                _mellsanoMutes = _mellsanoMutes,
                _objects = v.LoadingMemory.Objects
                    .Where(x => x.A is not ILoadOverridingRoda<Rog>)
                    .Also(_objects.Elements.Where(x => x.A is ILoadOverridingRoda<Rog>))
                    .ToPMap(),
            },
            _ => throw new NotSupportedException(),
        };

    public override int GetHashCode() => HashCode.Combine(_objects, _mellsanoMutes, _mellsanos);
}