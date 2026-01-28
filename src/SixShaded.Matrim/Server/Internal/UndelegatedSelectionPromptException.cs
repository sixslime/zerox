namespace SixShaded.Matrim.Server.Internal;

internal class UndelegatedSelectionPromptException(IStateFZO state) : Exception
{
    public IStateFZO State { get; } = state;
}