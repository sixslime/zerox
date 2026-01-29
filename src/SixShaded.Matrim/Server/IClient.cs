namespace SixShaded.Matrim.Server;

public interface IClient
{
    public void Initialize(IServerMessenger server);
    public void RecieveMessageFromServer(Messages.IClientboundMessage message);
}