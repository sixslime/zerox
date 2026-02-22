namespace SixShaded.Wania.Shared.Messages.Serverbound.Pregame;

using MessageData.Pregame;
public sealed record MakeSelectionMessage : IServerboundMessage
{
    public required EMadeSelection MadeSelection { get; init; }
}