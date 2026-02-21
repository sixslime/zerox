namespace SixShaded.Wania.Shared.Messages.Serverbound.PreLobby.Selection;

using MessageData.PreLobby;
public sealed record MakeSelectionMessage : IServerboundMessage
{
    public required EMadeSelection MadeSelection { get; init; }
}