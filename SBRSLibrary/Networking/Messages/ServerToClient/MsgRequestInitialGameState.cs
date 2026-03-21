using SBRSLibrary.Transports;

namespace SBRSLibrary.Messages.ServerToClient
{
    [System.Serializable]
    public struct MsgRequestInitialGameState : INetworkMessage
    {
        public void Serialize(NetWriter writer)
        {
        }
        
        public void Deserialize(NetReader reader)
        {
        }
    }
}