namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby;

using MessageData;
using MessageData.PreLobby;

public sealed record ReadyConfirmationCheckMessage : IClientboundMessage
{
    public required Guid ConfirmId { get; init; }
    public required KeyValuePair<EPlayerSide, CompletedSelections>[] PlayersSelections { get; init; }
}