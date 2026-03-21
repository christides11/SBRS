using System;
using SBRSLibrary.Messages;
using SBRSLibrary.Transports;

namespace SBRSLibrary
{
    public struct PlayerRef : INetworkMessage, IEquatable<PlayerRef>
    {
        public int Id;
        
        public void Serialize(NetWriter writer)
        {
            writer.WriteInt(Id);
        }

        public void Deserialize(NetReader reader)
        {
            Id = reader.GetInt();
        }

        public bool Equals(PlayerRef other)
        {
            return Id == other.Id;
        }

        public override bool Equals(object obj)
        {
            return obj is PlayerRef other && Equals(other);
        }

        public override int GetHashCode()
        {
            return Id;
        }
    }
}