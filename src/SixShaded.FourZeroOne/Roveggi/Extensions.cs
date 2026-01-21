namespace SixShaded.FourZeroOne.Roveggi;

public static class Extensions
{
    public static RovedanggiWrapper<R> Rovedanggi<R>(this IRoveggi<Rovedantu<R>> roveggi)
        where R : class, Rog =>
        new(roveggi);
}