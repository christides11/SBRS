using System;
using SBRSLibrary.Messages;
using SBRSLibrary.Messages.ClientToServer;
using SBRSLibrary.Messages.ServerToClient;
using SBRSLibrary.Transports;

namespace SBRSLibrary.MessageHandling
{
    public class CtsMsgInitialization : MessageHandlerBase
    {
        public CtsMsgInitialization(NetworkingManagerBase manager) : base(manager)
        {
        }

        public override Type GetMessageType() => typeof(MsgInitialization);
        
        public override void Execute(NetPeerConnection sender, NetReader reader, int channelId)
        {
            var msg = new MsgInitialization();
            msg.Deserialize(reader);
            Console.Write("Client authentication message. Sending back result.");
            sender.isAuthenticated = true;
            Manager.server.SendMessage(sender, new MsgInitializationResults());
        }
    }
}