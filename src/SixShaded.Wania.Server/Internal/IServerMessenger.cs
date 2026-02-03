namespace SixShaded.Wania.Server.Internal;

public interface IServerMessenger
{
    public Task<Messages.IServerResponse> SendMessage(Messages.IServerboundMessage message);
}