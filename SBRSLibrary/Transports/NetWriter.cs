namespace SBRSLibrary.Transports
{
    public class NetWriter
    {
        public virtual void WriteByte(byte value)
        {
        }

        public virtual void WriteString(string value)
        {
        }

        public virtual void WriteBool(bool value)
        {
        }

        public virtual byte[] Data => new byte[] { };

        public virtual void Cleanup()
        {
        }

        public virtual void WriteUShort(ushort value)
        {
        }

        public virtual void WriteBytes(byte[] value)
        {
        }

        public virtual void WriteInt(int value)
        {
        }
    }
}