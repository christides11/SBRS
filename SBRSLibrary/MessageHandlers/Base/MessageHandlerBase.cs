using System;
using SBRSLibrary.Messages;
using SBRSLibrary.Transports;

namespace SBRSLibrary.MessageHandling
{
    public class MessageHandlerBase
    {
        public NetworkingManagerBase Manager;

        public MessageHandlerBase(NetworkingManagerBase manager)
        {
            this.Manager = manager;
        }
        
        public virtual void Execute(NetPeerConnection sender, NetReader reader, int channelId)
        {
            
        }

        public virtual void Write(NetWriter writer)
        {
            
        }

        public virtual Type GetMessageType()
        {
            return null;
        }
    }
}