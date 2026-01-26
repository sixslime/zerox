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

    IEnumerable<IStateFZO.IOperationNode> IStateFZO.OperationStack => _opStack.Elements;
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
                _opStack =
                _opStack.WithEntries(
                _prepStack.Elements
                    .GetLast()
                    .Expect("No korssa mutation stack?")
                    .MaybeA<EKorssaMutation.Identity>()
                    .Expect("Last element in korssa mutation stack not an identity?")
                    .RepresentsImplementation
                    .ExprAs(
                    implementingOpt =>
                        new OperationNode()
                        {
                            Operation = v.OperationKorssa,
                            ArgRoggiStack = new PStack<ArgRoggiNode>(),
                            IsImplementationOfParent = implementingOpt.IsSome(),
                            BaseMemory =
                                implementingOpt.Check(out var implementing)
                                    ? new()
                                    {
                                        DifferenceSequence = implementing.MemoryOperations.ToPSequence(),
                                        Memory = lastMemory.WithOperations(implementing.MemoryOperations)
                                    }
                                    : new()
                                    {
                                        DifferenceSequence = new PSequence<EMemoryOperation>(),
                                        Memory = lastMemory
                                    }
                        })),
                _prepStack = new PStack<EKorssaMutation>(),
            },
            EProcessorStep.Resolve v => v.Roggi.Split(out var rogOpt, out var stateImplemented)
                ? this with
                {
                    _opStack =
                    (_opStack.TopValue
                        .Expect("No current operation node?")
                        .IsImplementationOfParent
                        ? _opStack.At(2)
                        : _opStack.At(1))
                    .Expect("No parent operation node?")
                    .MapTopValue(
                    opNode =>
                        opNode with
                        {
                            ArgRoggiStack =
                            opNode.ArgRoggiStack.WithEntries(
                            new ArgRoggiNode
                            {
                                Roggi = rogOpt,
                                PostMemory =
                                    rogOpt.Check(out var roggi)
                                        ? roggi.GetOperations(lastMemory)
                                            .ToPSequence()
                                            .ExprAs(
                                            roggiOperations =>
                                                new MemoryNode
                                                {
                                                    Memory = lastMemory.WithOperations(roggiOperations.Elements),
                                                    DifferenceSequence = roggiOperations,
                                                })
                                        : new MemoryNode()
                                        {
                                            Memory = lastMemory,
                                            DifferenceSequence = new PSequence<EMemoryOperation>()
                                        }
                            }),
                        }),
                }
                : this with
                {
                    _prepStack =
                    new PStack<EKorssaMutation>()
                        .WithEntries(
                        new EKorssaMutation.Identity
                        {
                            Result = stateImplemented.Korssa,
                            RepresentsImplementation = stateImplemented.AsSome()
                        }),
                },
            _ => throw new NotSupportedException(),
        };
    }

    private record OperationNode : IStateFZO.IOperationNode
    {
        public bool IsImplementationOfParent { get; init; } = false;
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