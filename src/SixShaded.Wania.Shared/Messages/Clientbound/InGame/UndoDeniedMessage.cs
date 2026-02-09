namespace SixShaded.Wania.Shared.Messages.Clientbound.InGame;

using MessageData;

public sealed record UndoDeniedMessage : IClientboundMessage
{
    /// <summary>
    ///     None if timed out.
    /// </summary>
    public required IOption<EPlayerSide> DenyingSide { get; init; }
}