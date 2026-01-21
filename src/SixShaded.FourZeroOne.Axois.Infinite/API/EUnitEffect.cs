namespace SixShaded.FourZeroOne.Axois.Infinite.API;

public abstract record EUnitEffect
{
    public sealed record Damage : EUnitEffect
    { }

    public sealed record Shock : EUnitEffect
    { }

    public sealed record Slow : EUnitEffect
    { }

    public sealed record Immobile : EUnitEffect
    { }

    public sealed record Block : EUnitEffect
    { }

    public sealed record Guard : EUnitEffect
    { }
}