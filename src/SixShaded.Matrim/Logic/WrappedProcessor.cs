namespace SixShaded.Matrim.Logic;

internal class WrappedProcessor(IProcessorFZO implementation) : IProcessorFZO
{
    public IProcessorFZO Implementation { get; } = implementation;
    public Task<IResult<EProcessorStep, EProcessorHalt>> GetNextStep(IStateFZO state, IInputFZO input) => throw new NotImplementedException();
}