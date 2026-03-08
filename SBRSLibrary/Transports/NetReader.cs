namespace SBRSLibrary.Transports
{
    public class NetReader
    {
        public virtual byte GetByte()
        {
            return 0;
        }

        public virtual void GetBytes(ref byte[] destination, int count, int start = 0)
        {
        }
        
        public virtual void Cleanup()
        {
            
        }

        public virtual bool SetSource(byte[] bytesToRead, int offset, int maxSize)
        {
            return false;
        }

        public virtual ushort GetUShort()
        {
            return 0;
        }

        public virtual string GetString()
        {
            return null;
        }

        public virtual byte[] GetRemainingBytes()
        {
            return new byte[] { };
        }

        public virtual int GetInt()
        {
            return 0;
        }

        public virtual bool GetBool()
        {
            return false;
        }
    }
}