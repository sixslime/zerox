namespace SixShaded.Matrim.Server;

internal class UndelegatedSelectionPromptException : Exception
{
    public required IStateFZO State { get; init; }
}