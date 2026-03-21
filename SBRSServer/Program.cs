using System;
using System.Threading;
using SBRSLibrary;
using SBRSLibrary.Transports;

namespace SBRSServer
{
    class Program
    {
        private static SessionHandlerServerClient _sessionHandler = new SessionHandlerServerClient();
        
        static void Main(string[] args)
        {
            _sessionHandler.Transport = new TransportLiteNetLib(){ Manager = _sessionHandler };

            // Initial data.
            _sessionHandler.expectedClientCount = 3;
            _sessionHandler.maxPlayerCount = 3;
            
            _sessionHandler.StartServer(9050, "backstep");
            
            // Register the event handler
            AppDomain.CurrentDomain.ProcessExit += new EventHandler(OnProcessExit);
            
            while (true)
            {
                _sessionHandler.Tick();
                Thread.Sleep(10);
            }
        }

        private static void OnProcessExit(object sender, EventArgs e)
        {
            _sessionHandler?.Transport?.Shutdown();
        }
    }
}