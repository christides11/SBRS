using System.Collections.Generic;
using SBRSLibrary.DataTypes;
using SBRSLibrary.Transports;

namespace SBRSLibrary
{
    public class NetworkingManagerServerBased : NetworkingManagerBase
    {
        public const int bufferSize = 60;
        
        // SHARED
        public PlayerInputArray[] receivedInputs;
        public int verifiedTick;
        public SessionConfiguration SessionConfiguration;
        
        // SERVER DATA
        public GameStateSnapshot[] snapshots = new GameStateSnapshot[1];
        public Dictionary<string, NetPeerConnection> sessionSecretToConnection = new();
        public int expectedClientCount;
        public int maxPlayerCount;

        // CLIENT DATA
        

        public void ServerReceiveStartSessionRequest(NetPeerConnection client, StartSessionConfiguration ssconfig)
        {
            
        }

        public void ServerAddPlayer(NetPeerConnection client)
        {
            
        }

        public void ServerRemovePlayer(NetPeerConnection client)
        {
            
        }
    }
}