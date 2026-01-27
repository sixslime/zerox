namespace SixShaded.Matrim.Server;

public class GameStartArgs
{
    public required PlayerInfo BluePlayer { get; init; }
    public required PlayerInfo RedPlayer { get; init; }
    public int[] GameModifierSelections { get; init; } = [];
}