namespace SixShaded.FourZeroOne.FZOSpec;

// DEV:
// codesmell: This should be typed, and IOperationNode shoulde be moved out.
// enum types should also be converted to interfaces so they can be typed too.
public interface IStateFZO
{
    public IOption<IOrigin> Initialized { get; }
    public IEnumerable<IOperationNode> OperationStack { get; }
    public IEnumerable<EKorssaMutation> KorssaMutationStack { get; }
    public IStateFZO WithStep(EProcessorStep step);

    public IStateFZO Initialize(IOrigin source);

    public interface IOperationNode
    {
        public bool IsImplementationOfParent { get; }
        public Kor Operation { get; }
        public IMemoryNode BaseMemory { get; }
        public IEnumerable<IArgRoggiNode> ArgRoggiStack { get; }
    }

    public interface IOrigin
    {
        public Kor Program { get; }
        public IMemoryFZO InitialMemory { get; }
    }

    public interface IArgRoggiNode
    {
        public RogOpt Roggi { get; }
        public IMemoryNode PostMemory { get; }
    }
    public interface IMemoryNode
    {
        public IMemoryFZO Memory { get; }
        public IEnumerable<EMemoryOperation> DifferenceSequence { get; }
    } 
}