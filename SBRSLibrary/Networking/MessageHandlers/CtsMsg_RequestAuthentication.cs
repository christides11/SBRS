using System;
using SBRSLibrary.Messages;
using SBRSLibrary.Messages.ClientToServer;
using SBRSLibrary.Messages.ServerToClient;
using SBRSLibrary.Transports;

namespace SBRSLibrary.MessageHandling
{
    public class CtsMsgRequestAuthentication : MessageHandlerBase
    {
        public CtsMsgRequestAuthentication(SessionManagerBase manager) : base(manager)
        {
        }

        public override Type GetMessageType() => typeof(MsgInitialization);
        
        public override void Execute(NetPeerConnection sender, NetReader reader, int channelId)
        {
            // Client is already authenticated.
            if (sender.isAuthenticated) return;
            var msg = new MsgInitialization();
            msg.Deserialize(reader);
            
            if (!Manager.GenerateSecretForPeer(sender.Id)) return;
            sender.isAuthenticated = true;
            Console.WriteLine($"Client authentication message. Sending back secret {Manager.GetSecretForPeer(sender.Id)}");
            Manager.server.SendMessage(sender, new MsgInitializationResults()
            {
                secret = Manager.GetSecretForPeer(sender.Id)
            });
        }
    }
}