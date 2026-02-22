namespace SixShaded.Wania.Shared.MessageData.PreLobby;

public abstract record EPregamePhase
{
    public sealed record PassiveBansSelection : EPregamePhase
    {
        public ESelectionPhase SelectionPhase => ESelectionPhase.PassiveBanning;
        public required ESelectionPhaseData SelectionData { get; init; }
    }
    public sealed record AbilityBansSelection : EPregamePhase
    {
        public ESelectionPhase SelectionPhase => ESelectionPhase.AbilityBanning;
        public required ESelectionPhaseData SelectionData { get; init; }
    }

    public sealed record BansAnnouncement : EPregamePhase
    {
        public KeyValuePair<EPlayerSide, int[]> PassiveBans { get; init; }
        public KeyValuePair<EPlayerSide, int[]> AbilityBans { get; init; }
    }

    public sealed record PassivePicksSelection : EPregamePhase
    {
        public ESelectionPhase SelectionPhase => ESelectionPhase.PassivePicking;
        public required ESelectionPhaseData SelectionData { get; init; }
    }
    public sealed record AbilityPicksSelection : EPregamePhase
    {
        public ESelectionPhase SelectionPhase => ESelectionPhase.AbilityPicking;
        public required ESelectionPhaseData SelectionData { get; init; }
    }
    public sealed record PicksAnnouncement : EPregamePhase
    {
        public KeyValuePair<EPlayerSide, int[]> PassivePicks { get; init; }
        public KeyValuePair<EPlayerSide, int[]> AbilityPicks { get; init; }
    }

    public sealed record ReadyConfirmation : EPregamePhase
    {
        public required Guid ConfirmId { get; init; }
        public required EPlayerSide[] PlayersReady { get; init; }
    }
}