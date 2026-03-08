using SBRSLibrary.Transports;

namespace SBRSLibrary.Messages.ServerToClient
{
    [System.Serializable]
    public struct MsgInitializationResults : INetworkMessage
    {
        public string secret;

        public void Deserialize(NetReader reader)
        {
            secret = reader.GetString();
        }

        public void Serialize(NetWriter writer)
        {
            writer.WriteString(secret);
        }
    }
}