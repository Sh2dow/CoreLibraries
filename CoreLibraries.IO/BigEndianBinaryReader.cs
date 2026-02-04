using System;
using System.IO;
using System.Text;

namespace CoreLibraries.IO;

public class BigEndianBinaryReader : BinaryReader
{
    public BigEndianBinaryReader(Stream input)
        : base(input)
    {
    }

    public BigEndianBinaryReader(Stream input, Encoding encoding)
        : base(input, encoding)
    {
    }

    public BigEndianBinaryReader(Stream input, Encoding encoding, bool leaveOpen)
        : base(input, encoding, leaveOpen)
    {
    }

    public override double ReadDouble()
    {
        byte[] array = this.ReadBytes(8);
        Array.Reverse<byte>(array);
        return BitConverter.ToDouble(array, 0);
    }

    public override short ReadInt16()
    {
        byte[] array = this.ReadBytes(2);
        Array.Reverse<byte>(array);
        return BitConverter.ToInt16(array, 0);
    }

    public override int ReadInt32()
    {
        byte[] array = this.ReadBytes(4);
        Array.Reverse<byte>(array);
        return BitConverter.ToInt32(array, 0);
    }

    public override long ReadInt64()
    {
        byte[] array = this.ReadBytes(8);
        Array.Reverse<byte>(array);
        return BitConverter.ToInt64(array, 0);
    }

    public override float ReadSingle()
    {
        byte[] array = this.ReadBytes(4);
        Array.Reverse<byte>(array);
        return BitConverter.ToSingle(array, 0);
    }

    public override ushort ReadUInt16()
    {
        byte[] array = this.ReadBytes(2);
        Array.Reverse<byte>(array);
        return BitConverter.ToUInt16(array, 0);
    }

    public override uint ReadUInt32()
    {
        byte[] array = this.ReadBytes(4);
        Array.Reverse<byte>(array);
        return BitConverter.ToUInt32(array, 0);
    }

    public override ulong ReadUInt64()
    {
        byte[] array = this.ReadBytes(8);
        Array.Reverse<byte>(array);
        return BitConverter.ToUInt64(array, 0);
    }
}