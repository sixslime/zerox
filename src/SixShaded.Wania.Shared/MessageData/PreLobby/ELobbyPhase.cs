namespace SixShaded.Wania.Shared.MessageData.PreLobby;

public abstract record ELobbyPhase
{
    public sealed record PassiveBansSelection : ELobbyPhase
    {
        public ESelectionPhase SelectionPhase => ESelectionPhase.PassiveBanning;
        public required ESelectionPhaseData SelectionData { get; init; }
    }
    public sealed record AbilityBansSelection : ELobbyPhase
    {
        public ESelectionPhase SelectionPhase => ESelectionPhase.AbilityBanning;
        public required ESelectionPhaseData SelectionData { get; init; }
    }

    public sealed record BansAnnouncement : ELobbyPhase
    {
        public KeyValuePair<EPlayerSide, int[]> PassiveBans { get; init; }
        public KeyValuePair<EPlayerSide, int[]> AbilityBans { get; init; }
    }

    public sealed record PassivePicksSelection : ELobbyPhase
    {
        public ESelectionPhase SelectionPhase => ESelectionPhase.PassivePicking;
        public required ESelectionPhaseData SelectionData { get; init; }
    }
    public sealed record AbilityPicksSelection : ELobbyPhase
    {
        public ESelectionPhase SelectionPhase => ESelectionPhase.AbilityPicking;
        public required ESelectionPhaseData SelectionData { get; init; }
    }
    public sealed record PicksAnnouncement : ELobbyPhase
    {
        public KeyValuePair<EPlayerSide, int[]> PassivePicks { get; init; }
        public KeyValuePair<EPlayerSide, int[]> AbilityPicks { get; init; }
    }

    public sealed record ReadyConfirmation : ELobbyPhase
    {
        public required Guid ConfirmId { get; init; }
        public required EPlayerSide PlayersReady { get; init; }
    }
}