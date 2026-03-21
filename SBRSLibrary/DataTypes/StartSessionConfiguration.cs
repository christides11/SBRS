using SBRSLibrary.Messages;
using SBRSLibrary.Transports;

namespace SBRSLibrary.DataTypes
{
    public struct StartSessionConfiguration : INetworkMessage
    {
        public string clientSecret;
        public int expectedClientCount;
        public int maxPlayerCount;
        public string clientPlayerConfiguration;
        public SessionConfiguration sessionConfiguration;
        public int inputSize;
        public byte[] defaultInput;
        
        public void Serialize(NetWriter writer)
        {
            writer.WriteString(clientSecret);
            writer.WriteInt(expectedClientCount);
            writer.WriteInt(maxPlayerCount);
            writer.WriteString(clientPlayerConfiguration);
            sessionConfiguration.Serialize(writer);
            writer.WriteInt(inputSize);
            if(inputSize > 0) writer.WriteBytes(defaultInput);
        }

        public void Deserialize(NetReader reader)
        {
            clientSecret = reader.GetString();
            expectedClientCount = reader.GetInt();
            maxPlayerCount = reader.GetInt();
            clientPlayerConfiguration = reader.GetString();
            sessionConfiguration = new SessionConfiguration();
            sessionConfiguration.Deserialize(reader);
            inputSize = reader.GetInt();
            if (inputSize > 0) reader.GetBytes(ref defaultInput, inputSize);
            else defaultInput = null;
        }
    }
}