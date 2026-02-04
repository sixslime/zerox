namespace SixShaded.Wania.Client;

using Shared.Messages;
public interface IClientImplementation
{
    public void Initialize(ServerMessenger server);
    public void ReceiveMessage(IClientboundMessage message);
    public void Close();
}