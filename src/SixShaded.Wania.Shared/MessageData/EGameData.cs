namespace SixShaded.Wania.Shared.MessageData;

using InGame;
using PreLobby;

public abstract record EGameData
{
    public sealed record WaitingForPlayers : EGameData
    {
        public required int PlayersNeeded { get; init; }
    }
    public sealed record InGame : EGameData
    {
        public required TurnSnapshot[] TurnHistory { get; init; }
        public required TurnSnapshot[] UndoneTurns { get; init; }
        /// <summary>
        /// First IOption is None if request has already been denied/not possible, second is None if no request has been made.
        /// </summary>
        public required IOption<IOption<PendingRequest>> DrawRequest { get; init; }
        /// <summary>
        /// First IOption is None if request has already been denied/not possible, second is None if no request has been made.
        /// </summary>
        public required IOption<IOption<PendingRequest>> UndoRequest { get; init; }
    }

    public sealed record Pregame : EGameData
    {
        public required ISequentialComposition<EPregamePhase.PassiveBansSelection, EPregamePhase.AbilityBansSelection, EPregamePhase.BansAnnouncement, EPregamePhase.PassivePicksSelection, EPregamePhase.AbilityPicksSelection, EPregamePhase.PicksAnnouncement, EPregamePhase.ReadyConfirmation> Progress { get; init; }
    }
}