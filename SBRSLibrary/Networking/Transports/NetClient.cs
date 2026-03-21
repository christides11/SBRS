using SBRSLibrary.MessageHandling;
using SBRSLibrary.Messages;
using SBRSLibrary.Messages.ServerToClient;

namespace SBRSLibrary.Transports
{
    public class NetClient
    {
        public bool initialized;
        public SessionManagerBase Manager;
        public MessageSource MessageHandler;
        
        public virtual void ClientRegisterDefaultMessages()
        {
            MessageHandler.RegisterHandler<MsgInitializationResults>(new StcMsgInitializationResult(Manager), requireAuthentication: false);
        }
        
        public void SendMessage<T>(NetPeerConnection target, T message) where T : struct, INetworkMessage
        {
            ushort msgId = NetworkMessageId<T>.Id;
            var writer = Manager.Transport.GetNetworkWriter();
            writer.Cleanup();
            writer.WriteUShort(msgId);
            writer.WriteInt(Manager.GetSecretForPeer(target.Id));
            message.Serialize(writer);
            Manager.Transport.Send(target, writer.Data);
        }
    }
}