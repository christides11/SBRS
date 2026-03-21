using System;
using SBRSLibrary.Messages;
using SBRSLibrary.Transports;

namespace SBRSLibrary.MessageHandling
{
    public class MessageHandlerBase
    {
        public SessionManagerBase Manager;

        public MessageHandlerBase(SessionManagerBase manager)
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