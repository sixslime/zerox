namespace SixShaded.Wania.Server.Internal.Logical;

using Shared.Messages;

public interface IServerMessenger
{
    public Task<IServerResponse> SendMessage(IServerboundMessage message);
}