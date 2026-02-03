namespace SixShaded.Wania.Shared;

public interface IServerMessenger
{
    public Task<Messages.IServerResponse> SendMessage(Messages.IServerboundMessage message);
}