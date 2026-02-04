namespace SixShaded.Wania.Shared.Messages.Clientbound.InGame;

public sealed record UndoDeniedMessage : IInGameMessage
{
    /// <summary>
    ///     None if timed out.
    /// </summary>
    public required IOption<EPlayerSide> DenyingSide { get; init; }
}