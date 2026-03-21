using System;
using System.Collections.Generic;
using SBRSLibrary.Messages;
using SBRSLibrary.Transports;

namespace SBRSLibrary.MessageHandling
{
    public class MessageSource
    {
        public SessionManagerBase Manager;

        public Dictionary<ushort, NetworkMessageDelegate> MessageHandlers = new();
        
        public MessageSource(SessionManagerBase manager)
        {
            this.Manager = manager;
        }

        public bool RegisterHandler<T>(MessageHandlerBase messageHandler, bool requireAuthentication = true) where T : struct, INetworkMessage
        {
            var msgId = NetworkMessageId<T>.Id;
            if (MessageHandlers.ContainsKey(msgId)) return false;

            MessageHandlers[msgId] = WrapHandler(messageHandler, requireAuthentication, true);
            return true;
        }

        public bool UnregisterHandler<T>() where T : struct, INetworkMessage
        {
            var msgId = NetworkMessageId<T>.Id;
            return MessageHandlers.Remove(msgId);
        }

        public bool ReadMessage(NetPeerConnection source, NetReader reader)
        {
            var messageId = reader.GetUShort();
            if (messageId == 0) return false;

            if (!MessageHandlers.ContainsKey(messageId)) return false;
            MessageHandlers[messageId].Invoke(source, reader, 0);
            return true;
        }
        
        public delegate void NetworkMessageDelegate(NetPeerConnection conn, NetReader reader, int channelId);
        
        internal static NetworkMessageDelegate WrapHandler(MessageHandlerBase handler, bool requireAuthentication, bool exceptionsDisconnect)
            => (conn, reader, channelId) =>
            {
                try
                {
                    var secret = reader.GetInt();
                    
                    if (requireAuthentication && (!conn.isAuthenticated || handler.Manager.GetSecretForPeer(conn.Id) != secret))
                    {
                        Console.WriteLine("Peer failed authentication check, Ignoring their message.");
                        // TODO: Disconnect them.
                        return;
                    }

                    handler.Execute(conn, reader, channelId);
                }
                catch (Exception e)
                {
                    if (exceptionsDisconnect)
                    {
                        Console.WriteLine("Exception thrown while executing message. Disconnecting offending client.");
                        Console.WriteLine(e);
                        // TODO: Disconnect them.
                    }
                }
            };
    }
}