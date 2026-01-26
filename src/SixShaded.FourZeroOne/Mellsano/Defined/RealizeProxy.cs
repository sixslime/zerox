namespace SixShaded.FourZeroOne.Mellsano.Defined;

using FZOSpec;

public record RealizeProxy<R> : Korssa.Defined.StateImplementedKorssa<IProxy<R>, R>
    where R : class, Rog
{
    public RealizeProxy(IKorssa<IProxy<R>> proxy) : base(proxy)
    { }

    protected override IOption<FZOSpec.EStateImplemented> MakeData(IKorssaContext context, IOption<IProxy<R>> proxyOpt) =>
        proxyOpt.RemapAs(
        proxy =>
            new FZOSpec.EStateImplemented.RealizeProxy
            {
                Korssa = proxy.Korssa,
                MemoryOperations =
                [
                    new EMemoryOperation.UnmuteMellsanos()
                    {
                        MellsanoIDs = proxy.ReallowsMellsano ? [proxy.FromMellsano] : []
                    }
                ],
            });

    protected override IOption<string> CustomToString() => $"{Arg1}!".AsSome();

}