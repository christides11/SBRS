using System;

namespace SBRSLibrary.DataTypes
{
    public class CircularByteArrayBuffer
    {
        public int Capacity { get; }
        private readonly byte[] _buffer;
        private readonly int _elementSize;
        private readonly byte[] _defaultElement;
        
        public CircularByteArrayBuffer(ReadOnlySpan<byte> defaultElement, int capacity)
        {
            Capacity = capacity;
            _elementSize = defaultElement.Length;
            _buffer = new byte[capacity * defaultElement.Length];
        }

        public ReadOnlySpan<byte> this[int index]
        {
            get
            {
                if (index < 0) throw new IndexOutOfRangeException();

                var idx = index % Capacity;
                return _buffer.AsSpan(idx * _elementSize, _elementSize);
            }
        }

        public void Set(int index, byte[] value)
        {
            if (index < 0) throw new IndexOutOfRangeException();
            if (value.Length != _elementSize) throw new ArgumentException($"Element must be {_elementSize} bytes.");
            var idx = index % Capacity;
            value.CopyTo(_buffer, idx * _elementSize);
        }

        public void Set(int index, ReadOnlySpan<byte> value)
        {
            if (index < 0) throw new IndexOutOfRangeException();
            if (value.Length != _elementSize) throw new ArgumentException($"Element must be {_elementSize} bytes.");
            var idx = index % Capacity;
            value.CopyTo(_buffer.AsSpan(idx * _elementSize, _elementSize));
        }

        public byte[] GetBuffer()
        {
            return _buffer;
        }

        public void Clear()
        {
            Array.Clear(_buffer, 0, _buffer.Length);
        }
    }
}