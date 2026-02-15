namespace SixShaded.Zerox;

using System.Reflection;
using System.Text;
using SixShaded.FourZeroOne;
using SixShaded.FourZeroOne.Core.Syntax;
using FZOTypeMatch;
using FZOTypeMatch.Syntax;
using CoreTypeMatcher;
using Types = CoreTypeMatcher.Types;
using MinimaFZO;
using FourZeroOne.FZOSpec;
using SixShaded.SixLib.ICEE;

internal class Program
{
    public static void Main(string[] args)
    {
        Init();
        var o =
            SequentialData.Filled(3, 2, 1)
                .WithEmpty(Hint<string>.HINT)
                .WithEmpty(Hint<bool>.HINT);
        Log(o);
    }

    private class Origin : IStateFZO.IOrigin
    {
        public required Kor Program { get; init; }
        public required IMemoryFZO InitialMemory { get; init; }
    }
    private static void Loop(string msg)
    {
        while (true)
        {
            var e = Console.ReadKey();
            Console.WriteLine(msg);
        }
    }

    private static void Init()
    {
        Master.RegisterAxoi<FourZeroOne.Axois.Infinite.Axoi>();
    }
    private static void Log(object obj)
    {
        Console.WriteLine("LOG:");
        Console.WriteLine(obj);
    }
}

/* LANG (not up to date / recovered)
 * Token -> Korssa
 * Macro -> Korvessa
 * Resolution -> Roggi
 * Composition -> Roveggi
 * CompositionType -> Rovetu
 * ComponentIdentifier -> Rovu
 * Rule -> Mellsano
 * Matcher -> Ullasem
 * Package/Plugin -> Axoi
 *
 * 'v' ~ part
 * 'u' ~ identify
 * 've' ~ sum of parts
 * 'du' ~ data identifier
 * 'tu' ~ type identifier
 * 'sem' ~ comparison / match
 * 'no' ~ mutate
 * 'sa' ~ expression / literal relation to korssa
 * 'ro' ~ final / literal relation to roggi
 * '.n' ~ concept of
 *
 * SHAKY
 * 'a' ~ address?
 * 'da' ~ memory?
 *
 * perhaps rename
 * Korvessa -> Korssave
 * Roveggi -> Roggive
 *
 * NOLLA CHAR : \u2205
 */

/* DEV
 * mabye change "Axoi" to "Axxoc"
 */

/* TODO
 * - consider forcing all references to 'Multi<T>' to be 'IMulti<T>' (even in outputs), similar to how its always 'IRoveggi<C>', not 'Roveggi<C>'
 * - rework how axois/axovendus work.
 */