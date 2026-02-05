namespace SixShaded.Wania.Shared.Messages.Serverbound.InGame;

public interface IInGameMessage : IServerboundMessage
{
    public TurnCode TurnCode { get; }
}