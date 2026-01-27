namespace SixShaded.Matrim.Server;

public interface IClient
{
    public void RecieveMessageFromServer(Messages.IClientboundMessage message, IServerMessenger server);
}