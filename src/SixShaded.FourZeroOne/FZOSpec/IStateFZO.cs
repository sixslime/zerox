namespace SixShaded.FourZeroOne.FZOSpec;

// DEV:
// codesmell: This should be typed, and IOperationNode shoulde be moved out.
// enum types should also be converted to interfaces so they can be typed too.
public interface IStateFZO
{
    public IOption<IOrigin> Initialized { get; }
    public IReadOnlyCollection<IOperationNode> OperationStack { get; }
    public IReadOnlyCollection<EKorssaMutation> KorssaMutationStack { get; }
    public IStateFZO WithStep(EProcessorStep step);

    public IStateFZO Initialize(IOrigin source);

    public interface IOperationNode
    {
        /// <summary>
        /// If this node is the top node and this is true:<br></br>
        /// The top node in ArgRoggiStack does not correspond to an arg, but is the result of this operation and immediately resolves as such.
        /// </summary>
        public bool ImplementedByChild { get; }
        public Kor Operation { get; }
        public IMemoryNode BaseMemory { get; }
        public IReadOnlyCollection<IArgRoggiNode> ArgRoggiStack { get; }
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
        public IReadOnlyCollection<EMemoryOperation> DifferenceSequence { get; }
    } 
}