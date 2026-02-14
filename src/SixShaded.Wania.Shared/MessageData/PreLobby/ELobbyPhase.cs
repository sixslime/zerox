namespace SixShaded.Wania.Shared.MessageData.PreLobby;

public abstract record ELobbyPhase
{
    public sealed record Selection : ELobbyPhase
    {
        public required ESelectionPhase SelectionPhase { get; init; }
        public required
    }
}