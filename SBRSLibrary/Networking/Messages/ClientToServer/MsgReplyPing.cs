using SBRSLibrary.Transports;

namespace SBRSLibrary.Messages.ClientToServer
{
    [System.Serializable]
    public struct MsgReplyPing : INetworkMessage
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