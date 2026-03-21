using SBRSLibrary.Transports;

namespace SBRSLibrary.Messages.ClientToServer
{
    [System.Serializable]
    public struct MsgInitialGameState : INetworkMessage
    {
        public byte[] data;

        public void Serialize(NetWriter writer)
        {
            if(data != null) writer.WriteBytes(data);
        }
        
        public void Deserialize(NetReader reader)
        {
            data = reader.GetRemainingBytes();
        }
    }
}