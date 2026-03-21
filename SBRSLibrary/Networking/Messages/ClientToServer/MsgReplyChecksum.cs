using SBRSLibrary.Core;
using SBRSLibrary.Transports;

namespace SBRSLibrary.Messages.ClientToServer
{
    [System.Serializable]
    public struct MsgReplyChecksum : INetworkMessage
    {
        public Frame frame;
        public int checksum;
        
        public void Serialize(NetWriter writer)
        {
            writer.WriteInt(frame.Number);
            writer.WriteInt(checksum);
        }
        
        public void Deserialize(NetReader reader)
        {
            frame = new Frame(reader.GetInt());
            checksum = reader.GetInt();
        }
    }
}