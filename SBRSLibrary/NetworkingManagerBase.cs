using System;
using System.Collections.Generic;
using SBRSLibrary.MessageHandling;
using SBRSLibrary.Messages.ClientToServer;
using SBRSLibrary.Transports;

namespace SBRSLibrary
{
    public class NetworkingManagerBase
    {
        public int IdCounter => _idCounter;
        
        protected int _idCounter = 1;
        public readonly Dictionary<int, NetPeerConnection> IdToPeerMap = new Dictionary<int, NetPeerConnection>();
        public readonly Dictionary<int, bool> IdToInitializedState = new Dictionary<int, bool>();
        
        public TransportBase Transport;

        public NetServer server;
        public NetClient client;

        public virtual bool StartServer(int port, string connectionString)
        {
            server = new NetServer()
            {
                Manager = this,
                MessageHandler = new MessageSource(manager: this),
            };
            server.ServerRegisterDefaultMessages();
            return Transport.StartServer(port, connectionString);
        }

        public virtual bool StartClient(string address, int port, string connectionString)
        {
            client = new NetClient()
            {
                Manager = this,
                MessageHandler = new MessageSource(manager: this),
            };
            client.ClientRegisterDefaultMessages();
            return Transport.StartClient(address, port, connectionString);
        }

        public virtual void Tick()
        {
            Transport.Tick();
        }

        public int AddPeer(NetPeerConnection peer)
        {
            ++_idCounter;
            IdToPeerMap.Add(peer.Id, peer);
            IdToInitializedState.Add(peer.Id, false);
            Console.WriteLine($"Adding {peer.ToString()}");
            return peer.Id;
        }

        public NetPeerConnection RemovePeer(int id)
        {
            if (!IdToPeerMap.Remove(id, out var peer)) return null;
            IdToInitializedState.Remove(id);
            return peer;
        }

        public void InitializePeer(int id)
        {
            
        }

        public bool IsPeerInitialized(int id)
        {
            return IdToInitializedState.GetValueOrDefault(id, false);
        }

        public virtual void ServerOnPeerConnected(NetPeerConnection peer)
        {
            Console.WriteLine($"SERVER: Client connected: {peer.ToString()}");
        }

        public virtual void ServerOnPeerDisconnected(NetPeerConnection peer)
        {
            Console.WriteLine($"SERVER: Client disconnected: {peer.ToString()}");
        }

        public virtual void ClientOnConnectedToServer(NetPeerConnection peer)
        {
            client.SendMessage(peer, new MsgInitialization() { });
        }

        public virtual void ClientOnDisconnectedFromServer(NetPeerConnection peer)
        {
            
        }
    }
}