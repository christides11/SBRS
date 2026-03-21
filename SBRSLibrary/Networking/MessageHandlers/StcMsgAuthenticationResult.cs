using System;
using SBRSLibrary.Messages;
using SBRSLibrary.Messages.ClientToServer;
using SBRSLibrary.Messages.ServerToClient;
using SBRSLibrary.Transports;

namespace SBRSLibrary.MessageHandling
{
    public class StcMsgInitializationResult : MessageHandlerBase
    {
        public StcMsgInitializationResult(SessionManagerBase manager) : base(manager)
        {
        }

        public override Type GetMessageType() => typeof(MsgInitializationResults);
        
        public override void Execute(NetPeerConnection sender, NetReader reader, int channelId)
        {
            var msg = new MsgInitializationResults();
            msg.Deserialize(reader);
            Console.WriteLine($"Got Authetication result. Got secret {msg.secret}.");
            sender.isAuthenticated = true;
            Manager.SetSecretForPeer(sender.Id, msg.secret);
            Manager.ClientOnVerifiedByServer(sender);
        }
    }
}