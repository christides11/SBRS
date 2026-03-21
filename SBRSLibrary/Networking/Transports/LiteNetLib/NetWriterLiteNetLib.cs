using LiteNetLib.Utils;

namespace SBRSLibrary.Transports.LiteNetLib
{
    public class NetWriterLiteNetLib : NetWriter
    {
        public NetDataWriter writer;
        
        public override byte[] Data => writer.CopyData();
        
        public NetWriterLiteNetLib(NetDataWriter dataWriter)
        {
            writer = dataWriter;
        }
        
        public override void Cleanup()
        {
            writer.Reset();
        }

        public override void WriteBool(bool value)
        {
            writer.Put(value);
        }
        
        public override void WriteByte(byte value)
        {
            writer.Put(value);
        }

        public override void WriteBytes(byte[] value)
        {
            if (value == null) return;
            writer.PutBytesWithLength(value);
        }

        public override void WriteUShort(ushort value)
        {
            writer.Put(value);
        }

        public override void WriteInt(int value)
        {
            writer.Put(value);
        }

        public override void WriteString(string value)
        {
            writer.Put(value);
        }
    }
}