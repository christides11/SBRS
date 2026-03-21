using SBRSLibrary.Transports;

namespace SBRSLibrary.Messages.ClientToServer
{
    [System.Serializable]
    public struct MsgRequestAddPlayer : INetworkMessage
    {
        
        public void Serialize(NetWriter writer)
        {
        }
        
        public void Deserialize(NetReader reader)
        {
            
        }
    }
}