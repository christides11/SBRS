using System;
using System.Collections.Generic;
using System.Linq;
using SBRSLibrary.Core;
using SBRSLibrary.DataTypes;
using SBRSLibrary.Transports;

namespace SBRSLibrary
{
    public class SessionHandlerServerClient : SessionManagerBase
    {
        public enum ServerStates
        {
            AwaitingStartRequests,
            AwaitingInitialState,
            AwaitingInitialStateHash,
            SessionInProgress
        }

        public struct ServerPlayerData
        {
            public PlayerRef playerRef;
            public CircularByteArrayBuffer inputBuffer;
        }
        
        // SHARED
        public PlayerInputArray[] receivedInputs;
        public int verifiedTick;
        public SessionConfiguration SessionConfiguration;
        public ISessionCallbacks callbacks;
        public List<PlayerRef> players = new List<PlayerRef>();
        
        // SERVER DATA
        public GameStateSnapshot[] snapshots = new GameStateSnapshot[1];
        public Dictionary<string, NetPeerConnection> sessionSecretToConnection = new();
        public int expectedClientCount;
        public int maxPlayerCount;
        private Dictionary<int, StartSessionConfiguration> clientStartSessionConfigurations = new();
        private ServerStates serverState = ServerStates.AwaitingStartRequests;
        private Dictionary<PlayerRef, ServerPlayerData> serverPlayerData = new();
        private Dictionary<int, List<PlayerRef>> clientToLocalPlayerRefs = new();
        private Dictionary<PlayerRef, int> playerRefToClientId = new();
        private int playerIdCounter;
        
        // CLIENT DATA


        public override void Tick()
        {
            base.Tick();

            if (IsServer())
            {
                ServerUpdate();
            }
            else
            {
                ClientUpdate();
            }
        }

        private void ClientUpdate()
        {
            
        }

        private void ServerUpdate()
        {
            
        }

        private void ServerChangeState(ServerStates toState)
        {
            if (serverState == toState) return;
            var oldState = serverState;
            serverState = toState;

            switch (serverState)
            {
                case ServerStates.AwaitingStartRequests:
                    break;
                case ServerStates.AwaitingInitialState:
                    var startSessionConfig = clientStartSessionConfigurations.Values.First();
                    SessionConfiguration = startSessionConfig.sessionConfiguration;
                    var writer = Transport.GetNetworkWriter();
                    break;
            }
        }

        public void ServerReceiveStartSessionRequest(NetPeerConnection client, StartSessionConfiguration ssconfig)
        {
            Console.WriteLine($"Got Start Session Request from client {client.Id}");
            clientStartSessionConfigurations[client.Id] = ssconfig;
            if (clientStartSessionConfigurations.Count < expectedClientCount) return;
            Console.WriteLine("All expected clients sent request, starting session.");
            ServerChangeState(ServerStates.AwaitingInitialState);
        }

        public void ServerAddPlayer(NetPeerConnection client)
        {
            if (serverState < ServerStates.AwaitingInitialState)
            {
                return;
            }
            
            var playerRef = new PlayerRef()
            {
                Id = playerIdCounter++,
            };
            players.Add(playerRef);
            
            serverPlayerData.Add(playerRef, new ServerPlayerData()
            {
                playerRef = playerRef,
                inputBuffer = new CircularByteArrayBuffer(null, 0)
            });

            if (!clientToLocalPlayerRefs.ContainsKey(client.Id))
            {
                clientToLocalPlayerRefs.Add(client.Id, new List<PlayerRef>());
            }
            
            clientToLocalPlayerRefs[client.Id].Add(playerRef);
            playerRefToClientId.Add(playerRef, client.Id);
        }

        public void ServerRemovePlayer(NetPeerConnection client)
        {
            
        }
    }
}