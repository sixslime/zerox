namespace SixShaded.Wania.Shared.MessageData;

using InGame;
using PreLobby;

public abstract record EGameData
{
    public sealed record InGame : EGameData
    {
        public required TurnSnapshot[] TurnHistory { get; init; }
        public required TurnSnapshot[] UndoneTurns { get; init; }
        public required IOption<IOption<WithTimeout<EPlayerSide[]>>> DrawRequests { get; init; }
        public required IOption<IOption<WithTimeout<EPlayerSide[]>>> UndoRequests { get; init; }
    }

    public sealed record PreLobby : EGameData
    {
        public required ISequentialComposition<ELobbyPhase.PassiveBansSelection, ELobbyPhase.AbilityBansSelection, ELobbyPhase.BansAnnouncement, ELobbyPhase.PassivePicksSelection, ELobbyPhase.AbilityPicksSelection, ELobbyPhase.PicksAnnouncement, ELobbyPhase.ReadyConfirmation> Progress { get; init; }
    }
}