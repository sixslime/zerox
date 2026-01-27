namespace SixShaded.Matrim.Server;

public interface IServerMessenger
{
    public Task<Messages.IServerResponse> SendMessage(Messages.IServerboundMessage message);
}