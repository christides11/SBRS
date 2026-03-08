using SBRSLibrary.MessageHandling;
using SBRSLibrary.Messages;
using SBRSLibrary.Messages.ClientToServer;

namespace SBRSLibrary.Transports
{
    public class NetServer
    {
        public NetworkingManagerBase Manager;
        public MessageSource MessageHandler;
        
        public virtual void ServerRegisterDefaultMessages()
        {
            MessageHandler.RegisterHandler<MsgInitialization>(new CtsMsgInitialization(Manager), requireAuthentication: false);
        }
        
        public void SendMessage<T>(NetPeerConnection target, T message) where T : struct, INetworkMessage
        {
            ushort msgId = NetworkMessageId<T>.Id;
            var writer = Manager.Transport.GetNetworkWriter();
            writer.Cleanup();
            writer.WriteUShort(msgId);
            message.Serialize(writer);
            Manager.Transport.Send(target, writer.Data);
        }
    }
}