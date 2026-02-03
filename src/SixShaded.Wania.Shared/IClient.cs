namespace SixShaded.Wania.Shared;

public interface IClient
{
    public void Initialize(IServerMessenger server);
    public void RecieveMessageFromServer(Messages.IClientboundMessage message);
}