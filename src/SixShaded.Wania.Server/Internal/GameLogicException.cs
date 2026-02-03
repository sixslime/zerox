namespace SixShaded.Wania.Server.Internal;

internal class GameLogicException(IStateFZO state, string message) : Exception(message)
{
    public IStateFZO State { get; } = state;
}