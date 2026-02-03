namespace SixShaded.Wania.Server.Internal;

using Shared.Messages;
public interface IServerMessenger
{
    public Task<IServerResponse> SendMessage(IServerboundMessage message);
}