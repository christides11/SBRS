namespace SBRSLibrary.Transports
{
    public class NetPeerConnection
    {
        public int Id => _id;

        protected int _id;

        public bool isAuthenticated = false;

        public NetPeerConnection(int id)
        {
            this._id = id;
        }
    }
}