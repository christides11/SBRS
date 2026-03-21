using System;
using System.Threading;
using SBRSLibrary;
using SBRSLibrary.DataTypes;
using SBRSLibrary.Messages.ClientToServer;
using SBRSLibrary.Transports;

namespace SBRSClient
{
    class Program
    {
        private static SessionManagerBase _sessionManager = new SessionHandlerServerClient();
        
        static void Main(string[] args)
        {
            _sessionManager.Transport = new TransportLiteNetLib() { Manager = _sessionManager };

            _sessionManager.ClientOnVerifiedEvent += WhenVerified;
            _sessionManager.StartClient("localhost", 9050, "backstep");
            
            // Register the event handler
            AppDomain.CurrentDomain.ProcessExit += new EventHandler(OnProcessExit);
            
            while (true)
            {
                _sessionManager.Tick();
                Thread.Sleep(10);
            }
        }

        private static void WhenVerified(NetPeerConnection peer)
        {
            Console.WriteLine("Verified by server, sending start session request.");
            var sessionConfig = new SessionConfiguration();
            sessionConfig.SetDefaults();
            
            _sessionManager.client.SendMessage(peer, new MsgRequestStartSession()
            {
                startSessionConfiguration = new StartSessionConfiguration()
                {
                    expectedClientCount = 2,
                    maxPlayerCount = 2,
                    clientPlayerConfiguration = "",
                    clientSecret = "client-secret",
                    sessionConfiguration = sessionConfig
                }
            });
        }

        private static void OnProcessExit(object sender, EventArgs e)
        {
            _sessionManager?.Transport?.Shutdown();
        }
    }
}