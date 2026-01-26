namespace SixShaded.FourZeroOne.Core.AxoiTest.Tests;

using DeTes.Declaration;
using Internal.DummyAxoi.Rovetus;
using Core = Syntax.Core;
using Roggis;
using Roggi;
using k = Core.Korssas;
using Roveggi;

[TestClass]
public class Sanity
{
    [TestMethod]
    public async Task MemoryCleanup() =>
        await Run(
        c =>
            Core.kSubEnvironment<Rog>(
            new()
            {
                Environment =
                [
                    Core.kSubEnvironment<Rog>(
                    new()
                    {
                        Environment = [1.kFixed().kAsVariable(out _)],
                        Value = 0.kFixed()
                    })
                ],
                Value =
                    1.kFixed()
                        .DeTesAssertMemory(c, m => !m.Objects.Any())
            }));
    [TestMethod]
    public async Task Multi() =>
        await Run(c =>
            Core.kMulti<Number>([..Iter.Over(1, 2, 3).Map(x => x.kFixed())]));

    [TestMethod]
    public async Task Compose() =>
        await Run(
        c =>
            Core.kCompose<uFooRovetu>()
                .kWithRovi(uFooRovetu.NUM, 401.kFixed())
                .DeTesAssertRoggi(c, r => r.GetComponent(uFooRovetu.NUM).Unwrap().Value == 401, "NUM check"));

    [TestMethod]
    public async Task AMap() =>
        await Run(
        c =>
            (1..5).kFixed()
            .kMap(x => x.kRef().kAdd(10.kFixed()))
            .DeTesAssertRoggi(c, r => r.Count == 5));

    [TestMethod]
    public async Task Concat() =>
        await Run(c =>
            (1..5).kFixed()
            .kConcat((6..10).kFixed())
            .kConcat(Core.kMulti<Number>([]))
            .DeTesAssertRoggi(c, r => r.Elements.Map(x => x.Unwrap().Value).SequenceEqual((1..10).ToIter(true))));

    [TestMethod]
    public async Task FlattenNolla() =>
        await Run(
        c =>
            Core.kMulti<IMulti<Number>>([
                (1..10).kFixed(),
                Core.kNollaFor<IMulti<Number>>()])
                .kFlatten()
                .DeTesAssertRoggiUnstable(c, r => !r.IsSome()));

    [TestMethod]
    public async Task Flatten() =>
        await Run(
        c =>
            (1..10).ToIter(true)
            .Map(x => x.kFixed().kYield())
            .kToMulti()
            .kFlatten()
            .DeTesAssertRoggi(c, r => r.Elements.Map(x => x.Unwrap().Value).SequenceEqual((1..10).ToIter(true))));
    [TestMethod]
    [DataRow(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, new[] { 5, 2, 0, 1 }, 0)]
    public async Task Selection(int[] initialPool, int[] firstSelection, int secondSelection) =>
        await Run(
        c =>
            initialPool.kFixed()
                .kIOSelectMultiple(firstSelection.Length.kFixed())
                .DeTesDomain(c, [firstSelection], out var firstDomain, "first selection")
                .DeTesAssertRoggiUnstable(
                c, r =>
                    firstSelection.Length > initialPool.Length
                        ? !r.IsSome()
                        : r.Check(out var multi) &&
                          multi.Count == firstSelection.Length &&
                          firstSelection.Map(i => initialPool[i]).SequenceEqual(multi.Elements.Map(x => x.Unwrap().Value)))
                .DeTesReference(c, out var reducedPool)
                .kIOSelectOne()
                .DeTesDomain(c, [secondSelection], out var secondDomain, "second selection")
                .DeTesAssertRoggiUnstable(c, r => true));

    [TestMethod]
    public async Task MetaExecuteCapture() =>
        await Run(
        c =>
            Core.kSubEnvironment<MetaFunction<Number, Number>>(
                new()
                {
                    Environment = [400.kFixed().kAsVariable(out var iNumber)],
                    Value =
                        (..1).kFixed()
                        .kIOSelectOne()
                        .DeTesDomain(c, [0, 1], out var domain)
                        .kIsGreaterThan(0.kFixed())
                        .kIfTrue<MetaFunction<Number, Number>>(
                        new()
                        {
                            Then =
                                Core.kMetaFunction<Number, Number>(
                                [iNumber],
                                x =>
                                    iNumber.kRef().kAdd(x.kRef())),
                            Else =
                                Core.kMetaFunction<Number, Number>(
                                [],
                                x =>
                                    iNumber.kRef().kAdd(x.kRef())),
                        }),
                })
                .kExecuteWith(
                new()
                {
                    A = 1.kFixed(),
                })
                .DeTesAssertRoggiUnstable(c, r => domain.SelectedIndex() == 1 ? r.Check(out var v) && v.Value is 401 : !r.IsSome()));

    [TestMethod]
    public async Task MemoryRoveggi() =>
        await Run(
        c =>
            Core.kSubEnvironment<Multi<Number>>(
            new()
            {
                Environment =
                [
                    Core.kCompose<uFooRovedantu>()
                        .kWithRovi(uFooRovedantu.ID, 8.kFixed())
                        .kWithRovi(uFooRovedantu.PART, true.kFixed())
                        .kAsVariable(out var iComp),
                    iComp.kRef().kWrite(401.kFixed()),
                ],
                Value =
                    Core.kMultiOld(
                    iComp.kRef()
                        .kRead()
                        .DeTesAssertRoggi(c, r => r.Value is 401, "direct reference"),
                    Core.kCompose<uFooRovedantu>()
                        .kWithRovi(uFooRovedantu.ID, 8.kFixed())
                        .kWithRovi(uFooRovedantu.PART, true.kFixed())
                        .kRead()
                        .DeTesAssertRoggi(c, r => r.Value is 401, "reconstructed")),
            }));

    [TestMethod]
    public async Task Mellsano() =>
        await Run(
        c =>
            Core.kSubEnvironment<Number>(
                new()
                {
                    Environment =
                    [
                        Core.kAddMellsano<Number, Number, Number>(
                        new()
                        {
                            Matches =
                                m =>
                                    m.mIsType<k.Number.Add>(),
                            Definition =
                                (iOrig, iA, iB) =>
                                    iOrig.kRef().kRealize().kAdd(iA.kRef().kRealize()),
                        })
                    ],
                    Value =
                        400.kFixed().kAdd(1.kFixed())
                })
                .DeTesAssertRoggi(c, r => r.Value == 801));

    [TestMethod]
    public async Task Varovu() =>
        await Run(
        c =>
            Core.kSubEnvironment<Rog>(
            new()
            {
                Environment =
                [
                    Core.kCompose<uFooRovetu>()
                        .kWithRovi(uFooRovetu.NUM, 111.kFixed())
                        .kAsVariable(out var iFooKeyA),
                    Core.kCompose<uFooRovetu>()
                        .kWithRovi(uFooRovetu.NUM, 222.kFixed())
                        .kAsVariable(out var iFooKeyB),
                    333.kFixed()
                        .kAsVariable(out var iNumKeyA),
                    444.kFixed()
                        .kAsVariable(out var iNumKeyB),
                    Core.kCompose<uBarRovetu>()
                        .kWithRovi<uBarRovetu, Number>(uFooRovetu.NUM, 111.kFixed())
                        .kWithVarovi(uBarRovetu.FOO_MAP, iFooKeyA.kRef(), 100.kFixed())
                        .kWithVarovi(uBarRovetu.FOO_MAP, iFooKeyB.kRef(), 200.kFixed())
                        .kWithVarovi(uBarRovetu.NUM_MAP, iNumKeyA.kRef(), 300.Yield(3).kFixed())
                        .kWithVarovi(uBarRovetu.NUM_MAP, iNumKeyB.kRef(), 400.Yield(4).kFixed())
                        .kAsVariable(out var iObj)
                ],
                Value =
                    Core.kMultiOld<Rog>(
                    Core.kCompose<uBarRovetu>()
                        .kWithRovi<uBarRovetu, Number>(uFooRovetu.NUM, 7575.kFixed())
                        .kGetVarovi(uBarRovetu.FOO_MAP, iFooKeyA.kRef())
                        .DeTesAssertRoggiUnstable(c, ro => !ro.IsSome()),
                    iObj.kRef()
                        .kGetVarovi(
                        uBarRovetu.FOO_MAP,
                        Core.kCompose<uFooRovetu>()
                            .kWithRovi(uFooRovetu.NUM, 111.kFixed()))
                        .DeTesAssertRoggi(c, r => r.Value == 100),
                    iObj.kRef()
                        .kGetVarovi(uBarRovetu.FOO_MAP, iFooKeyB.kRef())
                        .DeTesAssertRoggi(c, r => r.Value == 200),
                    iObj.kRef()
                        .kGetVarovi(uBarRovetu.NUM_MAP, iNumKeyA.kRef())
                        .DeTesAssertRoggi(c, r => r.Count == 3 && r.Elements.All(x => x.Unwrap().Value == 300)),
                    iObj.kRef()
                        .kGetVarovi(uBarRovetu.NUM_MAP, 444.kFixed())
                        .DeTesAssertRoggi(c, r => r.Count == 4 && r.Elements.All(x => x.Unwrap().Value == 400)))
            }));

    [TestMethod]
    public async Task AbstractRovis() =>
        await Run(
        c =>
            Core.kSubEnvironment<Rog>(
            new()
            {
                Environment =
                [
                    Core.kCompose<uImplement>()
                        .kWithRovi(uImplement.RANGE, (5..10).kFixed())
                        .kWithRovi(uAbstract.ABSTRACT_SET, 15.kFixed())
                        .kIsType<IRoveggi<uImplement>>()
                        .kAsVariable(out var iComp)
                ],
                Value =
                    Core.kMultiOld<Rog>(
                    iComp.kRef()
                        .kGetRovi(uAbstract.ABSTRACT_GET)
                        .DeTesAssertRoggi(c, r => r.Value == 5),
                    iComp.kRef()
                        .kGetRovi(uImplement.ABSTRACT_GET)
                        .DeTesAssertRoggi(c, r => r.Value == 5),
                    iComp.kRef()
                        .kGetRovi(uImplement.RANGE)
                        .DeTesAssertRoggi(c, r => r.Start.Value == 5 && r.End.Value == 15)),
            }));

    [TestMethod]
    public async Task LoadProgramState() =>
        await Run(
        c =>
            Core.kSubEnvironment<Rog>(
            new()
            {
                Environment =
                [
                    Core.kCompose<uFooRovedantu>()
                        .kWithRovi(uFooRovedantu.ID, 10.kFixed())
                        .kAsVariable(out var iA),
                    Core.kCompose<uFooRovedantu>()
                        .kWithRovi(uFooRovedantu.ID, 20.kFixed())
                        .kAsVariable(out var iB),
                    iA.kRef()
                        .kWrite(100.kFixed()),
                    Core.kGetProgramState()
                        .kAsVariable(out var iState),
                    Core.kCompose<uFooRovedantu>()
                        .kWithRovi(uFooRovedantu.ID, 10.kFixed())
                        .kAsVariable(out var iAClone),
                    iB.kRef()
                        .kWrite(200.kFixed())
                ],
                Value =
                    Core.kMulti<Rog>(
                    new()
                    {
                        iA.kRef()
                            .kRead()
                            .DeTesAssertRoggi(c, r => r.Value == 100),
                        iB.kRef()
                            .kRead()
                            .DeTesAssertRoggi(c, r => r.Value == 200),
                        iAClone.kRef()
                            .kRead()
                            .DeTesAssertRoggi(c, r => r.Value == 100),
                        iState.kRef().kLoad(),
                        iA.kRef()
                            .kRead()
                            .DeTesAssertRoggi(c, r => r.Value == 100),
                        iB.kRef()
                            .kRead()
                            .DeTesAssertRoggiUnstable(c, r => !r.IsSome()),
                        iAClone.kRef()
                            .kRead()
                            .DeTesAssertRoggi(c, r => r.Value == 100),

                    })
            }));
    private static Task Run(DeTesDeclaration declaration) => Assert.That.DeclarationHolds(declaration);
}