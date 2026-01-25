namespace SixShaded.FourZeroOne.Roggi;

using Core.Korssas;
using FZOSpec;

public static class Extensions
{
    public static FZOSpec.EStateImplemented.MetaExecute ConstructMetaExecute<R>(this Unsafe.IMetaFunction<R> metaFunction, params RogOpt[] argRoggis)
        where R : class, Rog
    {
        List<Addr> clears = [];
        List<ITiple<Addr, Rog>> writes = new(1 + metaFunction.CapturedVariables.Length + metaFunction.ArgAddresses.Length);
        foreach (var captureRoda in metaFunction.CapturedVariables)
        {
            if (metaFunction.CapturedMemory.GetObject(captureRoda).Check(out var data))
                writes.Add((captureRoda, data).Tiple());
            else
                clears.Add(captureRoda);
        }

        foreach (var (argRoda, argData) in metaFunction.ArgAddresses.ZipShort(argRoggis))
        {
            if (argData.Check(out var data))
                writes.Add((argRoda, data).Tiple());
            else
                clears.Add(argRoda);
        }
        writes.Add((metaFunction.SelfAddress, metaFunction).Tiple());

        return new()
        {
            Korssa = new MetaExecuted<R>(metaFunction.Korssa),
            MemoryOperations =
            [
                new EMemoryOperation.ClearRodas()
                {
                    Rodas = clears,
                },
                new EMemoryOperation.WriteObjects<Rog>()
                {
                    Writes = writes,
                }
            ]
        };
    }
}