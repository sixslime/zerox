namespace SixShaded.Wania.Server.Internal.Logical;

using Shared.MessageData;

internal class FZORunnerArgs
{
    public required PlayerInfo BluePlayer { get; init; }
    public required PlayerInfo RedPlayer { get; init; }
    public required InfiniteAPI.Arena Arena { get; init; }
    public required InfiniteAPI.GameModifier[] GameModifiers { get; init; }
    public required ServerStartArgs.FZOImplementationArgs FZOImplementation { get; init; }
}