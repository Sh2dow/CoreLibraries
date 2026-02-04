using System.IO;
using System.Text;

namespace CoreLibraries.IO;

public static class NullTerminatedString
{
    public static string Read(BinaryReader br) => NullTerminatedString.Read(br.BaseStream);

    public static string Read(Stream stream)
    {
        StringBuilder stringBuilder = new StringBuilder();
        byte num1;
        do
        {
            int num2 = stream.ReadByte();
            if (num2 != -1)
            {
                num1 = (byte)num2;
                if (num1 != (byte)0)
                    stringBuilder.Append((char)num1);
            }
            else
                break;
        } while (num1 != (byte)0);

        return stringBuilder.ToString();
    }

    public static void Write(BinaryWriter bw, string value)
    {
        byte[] bytes = Encoding.ASCII.GetBytes(value);
        bw.Write(bytes);
        bw.Write((byte)0);
    }
}