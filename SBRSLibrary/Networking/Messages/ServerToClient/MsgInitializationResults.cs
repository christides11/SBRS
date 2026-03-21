using SBRSLibrary.Transports;

namespace SBRSLibrary.Messages.ServerToClient
{
    [System.Serializable]
    public struct MsgInitializationResults : INetworkMessage
    {
        public int secret;
        
        public void Serialize(NetWriter writer)
        {
            writer.WriteInt(secret);
        }
        
        public void Deserialize(NetReader reader)
        {
            secret = reader.GetInt();
        }
    }
}