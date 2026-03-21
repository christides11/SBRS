using System;
using SBRSLibrary.Messages;
using SBRSLibrary.Messages.ClientToServer;
using SBRSLibrary.Messages.ServerToClient;
using SBRSLibrary.Transports;

namespace SBRSLibrary.MessageHandling
{
    public class CtsMsgRequestStartSession : MessageHandlerBase
    {
        public CtsMsgRequestStartSession(SessionManagerBase manager) : base(manager)
        {
        }

        public override Type GetMessageType() => typeof(MsgRequestStartSession);
        
        public override void Execute(NetPeerConnection sender, NetReader reader, int channelId)
        {
            var msg = new MsgRequestStartSession();
            msg.Deserialize(reader);
            (Manager as SessionHandlerServerClient).ServerReceiveStartSessionRequest(sender, msg.startSessionConfiguration);
        }
    }
}