using SBRSLibrary.DataTypes;
using SBRSLibrary.Transports;

namespace SBRSLibrary.Messages.ClientToServer
{
    [System.Serializable]
    public struct MsgRequestStartSession : INetworkMessage
    {
        public StartSessionConfiguration startSessionConfiguration;

        public void Serialize(NetWriter writer)
        {
            startSessionConfiguration.Serialize(writer);
        }
        
        public void Deserialize(NetReader reader)
        {
            startSessionConfiguration = new StartSessionConfiguration();
            startSessionConfiguration.Deserialize(reader);
        }
    }
}