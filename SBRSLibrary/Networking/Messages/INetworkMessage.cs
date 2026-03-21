using SBRSLibrary.Transports;

namespace SBRSLibrary.Messages
{
    public interface INetworkMessage
    {
        public void Serialize(NetWriter writer);
        public void Deserialize(NetReader reader);
    }
}