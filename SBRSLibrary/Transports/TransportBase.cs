using System.Collections.Generic;
using SBRSLibrary.MessageHandling;
using SBRSLibrary.DataTypes;

namespace SBRSLibrary.Transports
{
    public class TransportBase
    {
        public NetworkingManagerBase Manager;
        
        protected ClientType clientType;
        protected NetReader netReader;
        protected NetWriter netWriter;

        protected int maxConnectionCount = 12;
        
        public TransportBase()
        {
            
        }
        
        public virtual bool StartServer(int port, string connectionString)
        {
            return false;
        }

        public virtual bool StartClient(string address, int port, string connectionString)
        {
            return false;
        }

        public virtual void Shutdown()
        {
            
        }

        public virtual void Tick()
        {
            
        }
        
        public virtual void SetMaxConnectionCount(int count)
        {
            maxConnectionCount = count;
        }

        public virtual NetReader GetNetworkReader()
        {
            return netReader;
        }

        public virtual NetWriter GetNetworkWriter()
        {
            return netWriter;
        }

        public virtual void Send(NetPeerConnection peer)
        {
        }

        public virtual void Send(NetPeerConnection peer, byte[] dataToSend)
        {
        }
    }
}