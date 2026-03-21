using LiteNetLib;

namespace SBRSLibrary.Transports.LiteNetLib
{
    public class RollNetPeerConnectionLiteNetLib : NetPeerConnection
    {
        public NetPeer liteNetLibPeer;

        public RollNetPeerConnectionLiteNetLib(int id, NetPeer liteNetLibPeer) : base(id)
        {
            this.liteNetLibPeer = liteNetLibPeer;
        }

        public override string ToString()
        {
            return $"liteNetLibPeer {liteNetLibPeer.ToString()} ({Id.ToString()})";
        }
    }
}