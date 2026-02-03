namespace SixShaded.Wania.Server.Internal.Logical;

internal class UndelegatedSelectionPromptException(IStateFZO state) : Exception
{
    public IStateFZO State { get; } = state;
}