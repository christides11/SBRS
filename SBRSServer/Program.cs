using System;
using System.Threading;
using SBRSLibrary;
using SBRSLibrary.Transports;

namespace SBRSServer
{
    class Program
    {
        private static NetworkingManagerBase networkingManager = new NetworkingManagerServerBased();
        
        static void Main(string[] args)
        {
            networkingManager.Transport = new TransportLiteNetLib(){ Manager = networkingManager };

            networkingManager.StartServer(9050, "backstep");
            
            // Register the event handler
            AppDomain.CurrentDomain.ProcessExit += new EventHandler(OnProcessExit);
            
            while (true)
            {
                networkingManager.Tick();
                Thread.Sleep(15);
            }
        }

        private static void OnProcessExit(object sender, EventArgs e)
        {
            networkingManager?.Transport?.Shutdown();
        }
    }
}