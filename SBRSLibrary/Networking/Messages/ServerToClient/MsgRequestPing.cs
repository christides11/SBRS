using SBRSLibrary.Transports;

namespace SBRSLibrary.Messages.ServerToClient
{
    [System.Serializable]
    public struct MsgRequestPing : INetworkMessage
    {
        public int requestId;
        
        public void Serialize(NetWriter writer)
        {
            writer.WriteInt(requestId);
        }
        
        public void Deserialize(NetReader reader)
        {
            requestId = reader.GetInt();
        }
    }
}