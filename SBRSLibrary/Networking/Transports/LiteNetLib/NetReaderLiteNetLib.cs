using SBRSLibrary.Messages.ClientToServer;
using LiteNetLib.Utils;

namespace SBRSLibrary.Transports.LiteNetLib
{
    public class NetReaderLiteNetLib : NetReader
    {
        public NetDataReader dataReader;

        public NetReaderLiteNetLib()
        {
            dataReader = new NetDataReader();
        }
        
        public NetReaderLiteNetLib(NetDataReader reader)
        {
            dataReader = reader;
        }

        public override bool SetSource(byte[] bytesToRead, int offset, int maxSize)
        {
            dataReader.SetSource(bytesToRead, offset, maxSize);
            return true;
        }

        public override byte GetByte()
        {
            dataReader.TryGetByte(out var result);
            return result;
        }

        public override void GetBytes(ref byte[] destination, int count, int start = 0)
        {
            dataReader.GetBytes(destination, start, count);
        }

        public override byte[] GetRemainingBytes()
        {
            if (dataReader.AvailableBytes <= 0) return null;
            return dataReader.GetRemainingBytes();
        }

        public override ushort GetUShort()
        {
            dataReader.TryGetUShort(out var result);
            return result;
        }

        public override int GetInt()
        {
            dataReader.TryGetInt(out var result);
            return result;
        }

        public override bool GetBool()
        {
            dataReader.TryGetBool(out var result);
            return result;
        }

        public override string GetString()
        {
            dataReader.TryGetString(out var result);
            return result;
        }

        public override void Cleanup()
        {
            dataReader.Clear();
        }
    }
}