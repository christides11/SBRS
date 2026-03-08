using SBRSLibrary.Messages;
using SBRSLibrary.Transports;

namespace SBRSLibrary.DataTypes
{
    public struct StartSessionConfiguration : INetworkMessage
    {
        public string clientSecret;
        public int expectedClientCount;
        public int maxPlayerCount;
        public SessionConfiguration sessionConfiguration;
        
        public void Serialize(NetWriter writer)
        {
            writer.WriteString(clientSecret);
            writer.WriteInt(expectedClientCount);
            writer.WriteInt(maxPlayerCount);
            sessionConfiguration.Serialize(writer);
        }

        public void Deserialize(NetReader reader)
        {
            clientSecret = reader.GetString();
            expectedClientCount = reader.GetInt();
            maxPlayerCount = reader.GetInt();
            sessionConfiguration = new SessionConfiguration();
            sessionConfiguration.Deserialize(reader);
        }
    }
}