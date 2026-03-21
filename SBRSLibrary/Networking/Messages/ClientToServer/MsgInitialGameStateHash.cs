using SBRSLibrary.Transports;

namespace SBRSLibrary.Messages.ClientToServer
{
    [System.Serializable]
    public struct MsgInitialGameStateHash : INetworkMessage
    {
        public int hashcode;

        public void Serialize(NetWriter writer)
        {
            writer.WriteInt(hashcode);
        }
        
        public void Deserialize(NetReader reader)
        {
            hashcode = reader.GetInt();
        }
    }
}