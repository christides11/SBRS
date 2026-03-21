using System;
using System.Collections.Generic;
using LiteNetLib;
using LiteNetLib.Utils;
using SBRSLibrary.DataTypes;
using SBRSLibrary.Transports.LiteNetLib;

namespace SBRSLibrary.Transports
{
    public class TransportLiteNetLib : TransportBase
    {
        private EventBasedNetListener listener;
        private NetManager conn;
        private string connString;
        
        public Dictionary<int, int> liteIdToClientId = new Dictionary<int, int>();
        public Dictionary<int, int> clientidToLiteId = new Dictionary<int, int>();
        
        public TransportLiteNetLib()
        {
            netReader = new NetReaderLiteNetLib(new NetDataReader());
            netWriter = new NetWriterLiteNetLib(new NetDataWriter());
        }
        
        public override bool StartServer(int port, string connectionString)
        {
            clientType = ClientType.Server;
            
            listener = new EventBasedNetListener();
            listener.ConnectionRequestEvent += LNL_ServerOnConnectionRequest;
            listener.PeerConnectedEvent += LNL_ServerOnPeerConnected;
            listener.NetworkReceiveEvent += LNL_ServerOnNetworkReceive;
            listener.PeerDisconnectedEvent += LNL_ServerOnPeerDisconnected;
            
            conn = new NetManager(listener){ AutoRecycle = false, UpdateTime = 10 };
            conn.Start(port);
            this.connString = connectionString;
            Console.WriteLine("Server started on port {0}.", port);
            return true;
        }

        public override bool StartClient(string address, int port, string connectionString)
        {
            clientType = ClientType.Client;
            
            listener = new EventBasedNetListener();
            listener.PeerConnectedEvent += LNL_ClientOnConnectedToServer;
            listener.NetworkReceiveEvent += LNL_ClientOnNetworkReceive;
            
            conn = new NetManager(listener) {AutoRecycle = true, UpdateTime = 10 };
            conn.Start();
            conn.Connect(address, port, connectionString);
            return true;
        }

        public override void Shutdown()
        {
            conn.Stop();
        }

        public override void Tick()
        {
            conn.PollEvents();
        }

        public override void Send(NetPeerConnection peer)
        {
            if (!clientidToLiteId.TryGetValue(peer.Id, out var liteNetId)) return;
            conn.GetPeerById(liteNetId).Send(netWriter.Data, DeliveryMethod.ReliableOrdered);
        }
        
        public override void Send(NetPeerConnection peer, byte[] dataToSend)
        {
            if (!clientidToLiteId.TryGetValue(peer.Id, out var liteNetId)) return;
            conn.GetPeerById(liteNetId).Send(dataToSend, DeliveryMethod.ReliableOrdered);
        }

        private NetPeerConnection GetPeerConnection(NetPeer peer)
        {
            if(!liteIdToClientId.TryGetValue(peer.Id, out var clientId)) return null;
            return Manager.IdToPeerMap[clientId];
        }
        
        #region Server
        private void LNL_ServerOnConnectionRequest(ConnectionRequest request)
        {
            if(conn.ConnectedPeersCount < maxConnectionCount)
                request.AcceptIfKey(connString);
            else
                request.Reject();
        }
        
        private void LNL_ServerOnPeerConnected(NetPeer peer)
        {
            var id = Manager.AddPeer(new RollNetPeerConnectionLiteNetLib(Manager.IdCounter, peer));
            liteIdToClientId.Add(peer.Id, id);
            clientidToLiteId.Add(id, peer.Id);
            Manager.ServerOnPeerConnected(Manager.IdToPeerMap[id]);
        }
        
        private void LNL_ServerOnNetworkReceive(NetPeer peer, NetPacketReader reader, byte channel, DeliveryMethod deliveryMethod)
        {
            netReader.SetSource(reader.RawData, reader.UserDataOffset, reader.RawDataSize);
            Manager.server.MessageHandler.ReadMessage(GetPeerConnection(peer), netReader);
        }
        
        private void LNL_ServerOnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo)
        {
            var clientId = liteIdToClientId.GetValueOrDefault(peer.Id, 0);
            if (clientId <= 0) return;
            var removedPeer = Manager.RemovePeer(clientId);
            liteIdToClientId.Remove(peer.Id);
            clientidToLiteId.Remove(clientId);
            Manager.ServerOnPeerDisconnected(removedPeer);
        }
        #endregion
        
        #region Client
        private void LNL_ClientOnConnectedToServer(NetPeer peer)
        {
            Console.WriteLine("Client Connected to {0}.", peer);
            var id = Manager.AddPeer(new RollNetPeerConnectionLiteNetLib(Manager.IdCounter, peer));
            liteIdToClientId.Add(peer.Id, id);
            clientidToLiteId.Add(id, peer.Id);
            Manager.ClientOnConnectedToServer(Manager.IdToPeerMap[id]);
        }
        
        private void LNL_ClientOnNetworkReceive(NetPeer peer, NetPacketReader reader, byte channel, DeliveryMethod deliveryMethod)
        {
            netReader.SetSource(reader.RawData, reader.UserDataOffset, reader.RawDataSize);
            Manager.client.MessageHandler.ReadMessage(GetPeerConnection(peer), netReader);
        }
        #endregion
    }
}