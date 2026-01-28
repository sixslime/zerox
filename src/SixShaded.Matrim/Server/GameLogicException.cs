namespace SixShaded.Matrim.Server;

internal class GameLogicException(IStateFZO state, string message) : Exception(message)
{
    public IStateFZO State { get; } = state;
}