namespace SixShaded.MinimaFZO;

using MorseCode.ITask;

public record MinimaStateFZO : IStateFZO
{
    private IOption<IStateFZO.IOrigin> _initialized;
    private IPStack<OperationNode> _opStack;
    private IPStack<EKorssaMutation> _prepStack;

    public MinimaStateFZO()
    {
        _opStack = new PStack<OperationNode>();
        _prepStack = new PStack<EKorssaMutation>();
        _initialized = new None<IStateFZO.IOrigin>();
    }

    IEnumerable<IStateFZO.IOperationNode> IStateFZO.OperationStack => _opStack.Elements.Take(_opStack.Count - 1);
    IEnumerable<EKorssaMutation> IStateFZO.KorssaMutationStack => _prepStack.Elements;
    IOption<IStateFZO.IOrigin> IStateFZO.Initialized => _initialized;

    public IStateFZO Initialize(IStateFZO.IOrigin source)
    {
        if (_initialized.IsSome())
            throw new InvalidOperationException("Attempted initialization of an already initialized IStateFZO");
        return new MinimaStateFZO
        {
            _initialized = _initialized.Some(source),
            _opStack = new PStack<OperationNode>(),
        };
    }

    IStateFZO IStateFZO.WithStep(EProcessorStep step)
    {
        if (_initialized.CheckNone(out var init))
            throw new InvalidOperationException("Attempted operation on an uninitialized IStateFZO");
        var lastMemory = this.MemoryStack().GetAt(0).Unwrap().Memory;
        return step switch
        {
            EProcessorStep.KorssaMutate v => this with
            {
                _prepStack = _prepStack.WithEntries(v.Mutation),
            },
            EProcessorStep.PushOperation v => this with
            {
                _opStack = _opStack.WithEntries(new OperationNode()
                {
                    Operation = v.OperationKorssa,
                    BaseMemory = new()
                    {
                        DifferenceSequence = new PSequence<EMemoryOperation>(),
                        Memory = lastMemory,
                    },
                    ArgRoggiStack = new PStack<ArgRoggiNode>(),
                }),
                _prepStack = new PStack<EKorssaMutation>(),
            },
            EProcessorStep.Resolve v => v.Roggi.Split(out var rogOpt, out var stateImplemented)
                ? this with
                {
                    _opStack =
                    _opStack.At(1)
                        .Expect("No parent operation node?")
                        .MapTopValue(
                        opNode =>
                            opNode with
                            {
                                ArgRoggiStack = opNode.ArgRoggiStack.WithEntries(new ArgRoggiNode
                                {
                                    Roggi = rogOpt,
                                    PostMemory =
                                        rogOpt.Check(out var roggi)
                                        ? roggi.GetOperations(lastMemory).ToPSequence()
                                                .ExprAs(
                                                roggiOperations =>
                                                    new MemoryNode
                                                    {
                                                        Memory = lastMemory.WithOperations(roggiOperations.Elements),
                                                        DifferenceSequence = roggiOperations,
                                                    })
                                            : new MemoryNode
                                            {
                                                Memory = lastMemory,
                                                DifferenceSequence = new PSequence<EMemoryOperation>()
                                            }
                                }),
                            }),
                }
                : stateImplemented switch
                {
                    EStateImplemented.MetaExecute metaExecute => this with
                    {
                        _opStack =
                        _opStack.At(1)
                            .Expect("No parent operation node?")
                            .MapTopValue(
                            opNode =>
                                opNode with
                                {
                                    MemoryStack =
                                    node.MemoryStack.WithEntries(
                                    node.MemoryStack.TopValue.Unwrap()
                                        .ExprAs(
                                        mem =>
                                            metaExecute.ObjectWrites.ExprAs(
                                                writes =>
                                                    mem.WithObjects(writes.FilterMap(x => x.B.RemapAs(r => (x.A, r).Tiple())))
                                                        .WithClearedAddresses(writes.FilterMap(x => x.B.IsSome().Not().ToOption(x.A))))
                                                .WithMellsanoMutes(metaExecute.MellsanoMutes)
                                                .WithoutMellsanoMutes(metaExecute.MellsanoAllows))),
                                })
                            .IsA<PStack<OperationNode>>(),
                        _prepStack =
                        _prepStack.WithEntries(
                        new EKorssaMutation.Identity
                        {
                            Result = metaExecute.Korssa,
                        }),
                    },
                    _ => throw new NotSupportedException(),
                },
            _ => throw new NotSupportedException(),
        };
    }

    private record OperationNode : IStateFZO.IOperationNode
    {
        public required Kor Operation { get; init; }
        public required MemoryNode BaseMemory { get; init; }
        public required IPStack<ArgRoggiNode> ArgRoggiStack { get; init; }
        IStateFZO.IMemoryNode IStateFZO.IOperationNode.BaseMemory => BaseMemory;
        IEnumerable<IStateFZO.IArgRoggiNode> IStateFZO.IOperationNode.ArgRoggiStack => ArgRoggiStack.Elements;
    }

    private record MemoryNode : IStateFZO.IMemoryNode
    {
        public required IMemoryFZO Memory { get; init; }
        public required IPSequence<EMemoryOperation> DifferenceSequence { get; init; }
        IEnumerable<EMemoryOperation> IStateFZO.IMemoryNode.DifferenceSequence => DifferenceSequence.Elements;
    }

    private record ArgRoggiNode : IStateFZO.IArgRoggiNode
    {
        public required RogOpt Roggi { get; init; }
        public required MemoryNode PostMemory { get; init; }
        IStateFZO.IMemoryNode IStateFZO.IArgRoggiNode.PostMemory => PostMemory;
    }
}