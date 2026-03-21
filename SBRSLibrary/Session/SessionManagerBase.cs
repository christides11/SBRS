using System;
using System.Collections.Generic;
using SBRSLibrary.MessageHandling;
using SBRSLibrary.Messages.ClientToServer;
using SBRSLibrary.Transports;

namespace SBRSLibrary
{
    public class SessionManagerBase
    {
        public int IdCounter => _idCounter;
        
        protected int _idCounter = 1;
        public readonly Dictionary<int, NetPeerConnection> IdToPeerMap = new Dictionary<int, NetPeerConnection>();
        public readonly Random random = new Random();
        
        public TransportBase Transport;

        public NetServer server;
        public NetClient client;
        
        // Shared
        
        
        // Server Only
        private Dictionary<int, int> PeerIdToSecretMap = new();
        
        // Events
        public OnPeerEvent ServerOnPeerConnectedEvent;
        public OnPeerEvent ServerOnPeerDisconnectedEvent;
        public OnPeerEvent ClientOnConnectedToServerEvent;
        public OnPeerEvent ClientOnVerifiedEvent;
        public OnPeerEvent ClientOnDisconnectedFromServerEvent;
        
        public virtual bool StartServer(int port, string connectionString)
        {
            server = new NetServer()
            {
                initialized = true,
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
                initialized = true,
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
            Console.WriteLine($"Adding {peer.ToString()}");
            return peer.Id;
        }

        public NetPeerConnection RemovePeer(int id)
        {
            if (!IdToPeerMap.Remove(id, out var peer)) return null;
            return peer;
        }

        public bool GenerateSecretForPeer(int peerId)
        {
            if (!IdToPeerMap.ContainsKey(peerId)) return false;
            var secret = random.Next();
            while (PeerIdToSecretMap.ContainsKey(secret))
            {
                secret = random.Next();
            }
            PeerIdToSecretMap[peerId] = secret;
            return true;
        }

        public int GetSecretForPeer(int peerId)
        {
            return PeerIdToSecretMap.GetValueOrDefault(peerId, -1);
        }

        public void SetSecretForPeer(int peerId, int secret)
        {
            PeerIdToSecretMap[peerId] = secret;
        }

        public void InitializePeer(int id)
        {
            
        }

        public bool IsPeerInitialized(int id)
        {
            return IdToPeerMap.GetValueOrDefault(id).isAuthenticated;
        }

        public virtual void ServerOnPeerConnected(NetPeerConnection peer)
        {
            Console.WriteLine($"SERVER: Client connected: {peer.ToString()}");
            ServerOnPeerConnectedEvent?.Invoke(peer);
        }

        public virtual void ServerOnPeerDisconnected(NetPeerConnection peer)
        {
            Console.WriteLine($"SERVER: Client disconnected: {peer.ToString()}");
            ServerOnPeerDisconnectedEvent?.Invoke(peer);
        }

        public virtual void ClientOnConnectedToServer(NetPeerConnection peer)
        {
            peer.isAuthenticated = true;
            client.SendMessage(peer, new MsgInitialization() { });
            ClientOnConnectedToServerEvent?.Invoke(peer);
        }

        public virtual void ClientOnVerifiedByServer(NetPeerConnection peer)
        {
            ClientOnVerifiedEvent?.Invoke(peer);
        }

        public virtual void ClientOnDisconnectedFromServer(NetPeerConnection peer)
        {
            ClientOnDisconnectedFromServerEvent?.Invoke(peer);
        }

        public virtual bool IsServer()
        {
            return server.initialized;
        }

        public virtual bool IsClient()
        {
            return client.initialized;
        }
        
        public delegate void OnPeerEvent(NetPeerConnection peer);
    }
}