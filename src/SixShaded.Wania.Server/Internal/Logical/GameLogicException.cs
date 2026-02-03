namespace SixShaded.Wania.Server.Internal.Logical;

internal class GameLogicException(IStateFZO state, string message) : Exception(message)
{
    public IStateFZO State { get; } = state;
}