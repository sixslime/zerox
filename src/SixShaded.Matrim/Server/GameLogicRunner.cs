namespace SixShaded.Matrim.Server;

internal class GameLogicRunner
{
    public IStateFZO InitialState { get; }
    public IPStack<TurnSnapshot> TurnHistory { get; private set; }
    public GameLogicRunner(GameStartArgs args)
    {
        InitialState =
            args.FZOImplementation.State.Initialize(
            new InfiniteAPI.GameConfig
            {
                Arena = StandardRegistry.ARENAS[args.ArenaSelection].Value,
                Modifiers = args.GameModifierSelections.Map(i => StandardRegistry.GAME_MODIFIERS[i].Value),
                Players =
                [
                    new()
                    {
                        Id = "blue",
                        Deck = args.BluePlayer.AbilitySelections.Map(i => StandardRegistry.ABILITIES[i].Value),
                        HandSize = 4,
                        Modifiers = args.BluePlayer.PassiveSelections.Map(i => StandardRegistry.PASSIVES[i].Value),
                        PerspectiveRotation = 0,
                    },
                    new()
                    {
                        Id = "red",
                        Deck = args.RedPlayer.AbilitySelections.Map(i => StandardRegistry.ABILITIES[i].Value),
                        HandSize = 4,
                        Modifiers = args.RedPlayer.PassiveSelections.Map(i => StandardRegistry.PASSIVES[i].Value),
                        PerspectiveRotation = 0,
                    },
                ],
            }.ToStateOrigin(args.FZOImplementation.EmptyMemory));
    }
}