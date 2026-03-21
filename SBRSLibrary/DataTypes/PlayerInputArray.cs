using System;
using System.Runtime.InteropServices;

namespace SBRSLibrary.DataTypes
{
    public class PlayerInputArray : CircularByteArrayBuffer
    {
        private int LatestInsertedFrame = -1;
        
        public static PlayerInputArray Create(byte[] defaultInput, int capacity)
        {
            return new PlayerInputArray(defaultInput, capacity);
        }
        
        public PlayerInputArray(ReadOnlySpan<byte> defaultElement, int capacity) : base(defaultElement, capacity)
        {
            LatestInsertedFrame = -1;
        }
        
        public void Insert(int frame, GameInputWithFrame value)
        {
            LatestInsertedFrame = frame;
            ReadOnlySpan<byte> bytes = MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref value, 1));
            base.Set(frame, bytes);
        }
        
        public void Insert(int frame, byte[] value)
        {
            LatestInsertedFrame = frame;
            base.Set(frame, value);
        }

        public GameInputWithFrame Get(int frame)
        {
            GameInputWithFrame giwf = MemoryMarshal.Read<GameInputWithFrame>(this[frame]);
            return giwf;
        }
        
        public bool ContainsKey(int frame)
        {
            if (Get(frame).frame == frame)
            {
                return true;
            }

            return false;
        }

        public GameInput GetInput(int frame)
        {
            if (ContainsKey(frame))
            {
                GameInputWithFrame data = Get(frame);
                return data.input;
            }
            return default;
        }

        public int GetLatestFrame()
        {
            return LatestInsertedFrame;
        }
    }
}