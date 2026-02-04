using System;
using System.Runtime.InteropServices;

namespace CoreLibraries.GameUtilities;

public static class Compression
{
    public static int Decompress(byte[] compressedData, byte[] decompressedData)
    {
        return Compression._internal_decompress(compressedData, compressedData.Length, decompressedData,
            decompressedData.Length);
    }

    public static int Compress(byte[] uncompressedData, ref byte[] compressedData)
    {
        int newSize = Compression._internal_compress(uncompressedData, uncompressedData.Length, compressedData);
        if (compressedData.Length < newSize)
            throw new Exception();
        Array.Resize<byte>(ref compressedData, newSize);
        return newSize;
    }

    [DllImport("NativeLibrary", EntryPoint = "LZDecompress", CallingConvention = (CallingConvention)2)]
    private static extern int _internal_decompress(
        [In] byte[] inData,
        int inSize,
        [Out] byte[] outData,
        int outSize);

    [DllImport("NativeLibrary", EntryPoint = "JLZCompress", CallingConvention = (CallingConvention)2)]
    private static extern int _internal_compress([In] byte[] inData, int inSize, [Out] byte[] outData);
}