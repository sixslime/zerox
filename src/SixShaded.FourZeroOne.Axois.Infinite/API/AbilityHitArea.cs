namespace SixShaded.FourZeroOne.Axois.Infinite.API;

using Helpers;

public class AbilityHitArea
{
    internal readonly PSet<HexPos> _coordinates;

    private AbilityHitArea(PSet<HexPos> coordinates)
    {
        _coordinates = coordinates;
    }

    public static AbilityHitArea Create { get; } = new(new());
    public AbilityHitArea Hex(int r, int u, int d, bool subtract = false) => new(subtract ? _coordinates.WithoutEntries(new HexPos(r, u, d)) : _coordinates.WithEntries(new HexPos(r, u, d)));

    public AbilityHitArea Steps((int r, int u, int d) start, (int r, int u, int d) offset, int times, bool subtract = false) =>
        new HexPos(start.r, start.u, start.d)
            .Sequence(prev => prev + new HexPos(offset.r, offset.u, offset.d))
            .Take(times)
            .ExprAs(steps => new AbilityHitArea(subtract ? _coordinates.WithoutEntries(steps) : _coordinates.WithEntries(steps)));
}