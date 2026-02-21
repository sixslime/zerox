namespace SixShaded.Wania.Server.Internal.Logical;

using System.Diagnostics;
using System.Threading.Channels;
using Shared.MessageData;
using Shared.Messages;
using Serverbound = Shared.Messages.Serverbound;
using Responses = Shared.Messages.ServerResponses;

internal partial class LogicalServer
{
    private class MessageHandler(LogicalServer server)
    {
        private readonly LogicalServer _server = server;

        public IServerResponse HandleServerboundMessage(ClientManager.IClientHandle client, IServerboundMessage message)
        {
            switch (client.Role)
            {
            case EClientRoleInternal.NotAssigned
                or EClientRoleInternal.Spectator
                or EClientRoleInternal.BluePlayer
                or EClientRoleInternal.RedPlayer:
                break;
            default: throw new NotSupportedException("Unknown client role: " + client.Role);
            }
            return message switch
            {
                Serverbound.RoleAssignment.RequestPlayerMessage m => RequestPlayerMessageHandler(m, client),
                Serverbound.RoleAssignment.RequestSpectatorMessage m => RequestSpectatorMessageHandler(m, client),
                Serverbound.SyncDataMessage m => SyncDataMessageHandler(m, client),
                Serverbound.SyncConfigMessage m => SyncConfigMessageHandler(m, client),
                Serverbound.PreLobby.Selection.BlindSelectionMessage m => BlindSelectionMessageHandler(m, client),
                Serverbound.PreLobby.Selection.DraftBatchSelectionMessage m => DraftBatchSelectionMessageHandler(m, client),
                Serverbound.PreLobby.ConfirmReadyMessage m => ConfirmReadyMessageHandler(m, client),
                Serverbound.PreLobby.AbortGameMessage m => AbortGameMessageHandler(m, client),
                Serverbound.InGame.RequestDrawMessage m => RequestDrawMessageHandler(m, client),
                Serverbound.InGame.RequestUndoMessage m => RequestUndoMessageHandler(m, client),
                Serverbound.InGame.DenyDrawMessage m => DenyDrawMessageHandler(m, client),
                Serverbound.InGame.DenyUndoMessage m => DenyUndoMessageHandler(m, client),
                Serverbound.InGame.DoTurnMessage m => DoTurnMessageHandler(m, client),
                Serverbound.InGame.ForfeitMessage m => ForfeitMessageHandler(m, client),
                _ => new Responses.UnknownMessageType(),
            };
        }

        #region MessageHandlers

        private IServerResponse RequestPlayerMessageHandler(Serverbound.RoleAssignment.RequestPlayerMessage _, ClientManager.IClientHandle client)
        {
            if (IsPlayerRole(client.Role) && _server._serverPhase is EServerPhase.Pregame or EServerPhase.InGame)
                return new Responses.RoleAssignment.ActivePlayersCannotChange();
            switch (_server._serverPhase)
            {
            case EServerPhase.WaitingForPlayers waiting:
                client.Role =
                    waiting.ConnectedPlayers.Count switch
                    {
                        0 => EClientRoleInternal.BluePlayer,
                        1 => EClientRoleInternal.RedPlayer,
                        _ => EClientRoleInternal.Spectator,
                    };
                if (client.Role != EClientRoleInternal.Spectator) waiting.ConnectedPlayers.Add(client);
                Debug.Assert(waiting.ConnectedPlayers.Count <= PLAYERS_REQUIRED);
                if (waiting.ConnectedPlayers.Count == PLAYERS_REQUIRED) TransitionToPregame();
                return RoleJustAssigned(client, client.Role == EClientRoleInternal.Spectator);
            default:
                client.Role = EClientRoleInternal.Spectator;
                return RoleJustAssigned(client, true);
            }
        }

        private IServerResponse RequestSpectatorMessageHandler(Serverbound.RoleAssignment.RequestSpectatorMessage _, ClientManager.IClientHandle client)
        {
            if (IsPlayerRole(client.Role) && _server._serverPhase is EServerPhase.Pregame or EServerPhase.InGame)
                return new Responses.RoleAssignment.ActivePlayersCannotChange();
            client.Role = EClientRoleInternal.Spectator;
            return RoleJustAssigned(client, false);
        }

        private IServerResponse SyncDataMessageHandler(Serverbound.SyncDataMessage _, ClientManager.IClientHandle client)
        {
            if (RequireRole(client, out var err)) return err;
            return new Responses.SyncData.Sync
            {
                ClientRole = GetAssignedClientRoleData(client),
                SpectatorCount = _server._clientManager.GetClients().Count(x => x.Role is EClientRoleInternal.Spectator),
                GameData =
                    _server._serverPhase switch
                    {
                        EServerPhase.WaitingForPlayers v =>
                            new EGameData.WaitingForPlayers
                            {
                                PlayersNeeded = PLAYERS_REQUIRED - v.ConnectedPlayers.Count,
                            },
                        EServerPhase.Pregame v => throw new NotImplementedException("TODO"),
                        EServerPhase.InGame v => throw new NotImplementedException("TODO"),
                        _ => throw new NotSupportedException(),
                    },
            };
        }

        private IServerResponse SyncConfigMessageHandler(Serverbound.SyncConfigMessage _, ClientManager.IClientHandle client)
        {
            if (RequireRole(client, out var err)) return err;
            return new Responses.SyncConfig.Sync
            {
                Config = _server.StartArgs.WaniaConfig.ToMessageData(),
            };
        }
        private IServerResponse BlindSelectionMessageHandler(Serverbound.PreLobby.Selection.BlindSelectionMessage _, ClientManager.IClientHandle client) => throw new NotImplementedException();
        private IServerResponse DraftBatchSelectionMessageHandler(Serverbound.PreLobby.Selection.DraftBatchSelectionMessage _, ClientManager.IClientHandle client) => throw new NotImplementedException();
        private IServerResponse ConfirmReadyMessageHandler(Serverbound.PreLobby.ConfirmReadyMessage _, ClientManager.IClientHandle client) => throw new NotImplementedException();
        private IServerResponse AbortGameMessageHandler(Serverbound.PreLobby.AbortGameMessage _, ClientManager.IClientHandle client) => throw new NotImplementedException();
        private IServerResponse RequestDrawMessageHandler(Serverbound.InGame.RequestDrawMessage _, ClientManager.IClientHandle client) => throw new NotImplementedException();
        private IServerResponse RequestUndoMessageHandler(Serverbound.InGame.RequestUndoMessage _, ClientManager.IClientHandle client) => throw new NotImplementedException();
        private IServerResponse DenyDrawMessageHandler(Serverbound.InGame.DenyDrawMessage _, ClientManager.IClientHandle client) => throw new NotImplementedException();
        private IServerResponse DenyUndoMessageHandler(Serverbound.InGame.DenyUndoMessage _, ClientManager.IClientHandle client) => throw new NotImplementedException();
        private IServerResponse DoTurnMessageHandler(Serverbound.InGame.DoTurnMessage _, ClientManager.IClientHandle client) => throw new NotImplementedException();
        private IServerResponse ForfeitMessageHandler(Serverbound.InGame.ForfeitMessage _, ClientManager.IClientHandle client) => throw new NotImplementedException();

        #endregion

        #region Helpers

        private static bool RequireRole(ClientManager.IClientHandle client, out IServerResponse errResponse) => (client.Role is EClientRoleInternal.NotAssigned).ToOption(new Responses.NoClientRole()).Check(out errResponse);
        private static bool RequirePlayerRole(ClientManager.IClientHandle client, out IServerResponse errResponse) => RequireRole(client, out errResponse) || IsPlayerRole(client.Role).Not().ToOption(new Responses.ClientIsNotPlayer()).Check(out errResponse);

        private Responses.RoleAssignment.Assigned RoleJustAssigned(ClientManager.IClientHandle client, bool putInQueue)
        {
            Debug.Assert(client.Role != EClientRoleInternal.NotAssigned);
            IOption<int> queuePosition = new None<int>();
            if (putInQueue)
            {
                Debug.Assert(client.Role == EClientRoleInternal.Spectator);
                if (_server._playQueue.Enumerate().FirstMatch(x => x.value == client).Check(out var existingQueuePos))
                    queuePosition = existingQueuePos.index.AsSome();
                else
                {
                    queuePosition = _server._playQueue.Count.AsSome();
                    _server._playQueue.Enqueue(client);
                }
            }
            return new()
            {
                ClientRole = GetClientRoleData(client, queuePosition).Unwrap(),
            };
        }

        private static bool IsPlayerRole(EClientRoleInternal role) => role is EClientRoleInternal.BluePlayer or EClientRoleInternal.RedPlayer;
        private void TransitionToPregame() => throw new NotImplementedException();
s
        private void TransitionToInGame()
        {

        }
        private EClientRole GetAssignedClientRoleData(ClientManager.IClientHandle client, IOption<int>? knownPositionInQueue = null) => GetClientRoleData(client, knownPositionInQueue).Expect("Unexpected unassigned client role.");

        private IOption<EClientRole> GetClientRoleData(ClientManager.IClientHandle client, IOption<int>? knownPositionInQueue = null) =>
            client.Role switch
            {
                EClientRoleInternal.NotAssigned => new None<EClientRole>(),
                EClientRoleInternal.BluePlayer => new EClientRole.Player
                {
                    Side = EPlayerSide.Blue,
                }.AsSome(),
                EClientRoleInternal.RedPlayer => new EClientRole.Player
                {
                    Side = EPlayerSide.Red,
                }.AsSome(),
                EClientRoleInternal.Spectator => new EClientRole.Spectator
                {
                    PositionInQueue = knownPositionInQueue ?? _server._playQueue.Enumerate().FirstMatch(x => x.value == client).RemapAs(x => x.index),
                }.AsSome(),
                _ => throw new NotSupportedException(),
            };

        #endregion
    }
}