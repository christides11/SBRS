using System;
using SBRSLibrary.Messages;
using SBRSLibrary.Messages.ClientToServer;
using SBRSLibrary.Messages.ServerToClient;
using SBRSLibrary.Transports;

namespace SBRSLibrary.MessageHandling
{
    public class StcMsgInitializationResult : MessageHandlerBase
    {
        public StcMsgInitializationResult(NetworkingManagerBase manager) : base(manager)
        {
        }

        public override Type GetMessageType() => typeof(MsgInitializationResults);
        
        public override void Execute(NetPeerConnection sender, NetReader reader, int channelId)
        {
            var msg = new MsgInitializationResults();
            msg.Deserialize(reader);
            Console.WriteLine("Got Results back.");
            sender.isAuthenticated = true;
        }
    }
}