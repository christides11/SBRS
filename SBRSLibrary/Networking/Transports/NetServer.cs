using SBRSLibrary.MessageHandling;
using SBRSLibrary.Messages;
using SBRSLibrary.Messages.ClientToServer;

namespace SBRSLibrary.Transports
{
    public class NetServer
    {
        public bool initialized;
        public SessionManagerBase Manager;
        public MessageSource MessageHandler;
        
        public virtual void ServerRegisterDefaultMessages()
        {
            MessageHandler.RegisterHandler<MsgInitialization>(new CtsMsgRequestAuthentication(Manager), requireAuthentication: false);
            MessageHandler.RegisterHandler<MsgRequestStartSession>(new CtsMsgRequestStartSession(Manager), requireAuthentication: true);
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

        public void SendAll<T>(T message) where T : struct, INetworkMessage
        {
            ushort msgId = NetworkMessageId<T>.Id;
            foreach (var idAndPeer in Manager.IdToPeerMap)
            {
                var writer = Manager.Transport.GetNetworkWriter();
                writer.Cleanup();
                writer.WriteUShort(msgId);
                writer.WriteInt(Manager.GetSecretForPeer(idAndPeer.Key));
                message.Serialize(writer);
                Manager.Transport.Send(idAndPeer.Value, writer.Data);
            }
        }
    }
}