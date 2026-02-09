namespace SixShaded.Wania.Server.Internal.Logical;

using Shared.MessageData;

internal class GameStartArgs
{
    public required PlayerInfo BluePlayer { get; init; }
    public required PlayerInfo RedPlayer { get; init; }
    public required InfiniteAPI.Arena ArenaSelection { get; init; }
    public required InfiniteAPI.GameModifier[] GameModifierSelections { get; init; }
    public required ServerStartArgs.FZOImplementationArgs FZOImplementation { get; init; }
}