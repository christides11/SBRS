using SBRSLibrary.Core;
using SBRSLibrary.Transports;

namespace SBRSLibrary.Messages.ServerToClient
{
    [System.Serializable]
    public struct MsgRequestChecksum : INetworkMessage
    {
        public Frame frame;
        
        public void Serialize(NetWriter writer)
        {
            writer.WriteInt(frame.Number);
        }
        
        public void Deserialize(NetReader reader)
        {
            frame = new Frame(reader.GetInt());
        }
    }
}