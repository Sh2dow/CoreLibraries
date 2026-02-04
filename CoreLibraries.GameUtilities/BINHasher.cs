using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CoreLibraries.GameUtilities;

public static class BINHasher
{
    public static uint Hash(string text)
    {
        return ((IEnumerable<byte>)Encoding.ASCII.GetBytes(text)).Aggregate<byte, uint>(uint.MaxValue,
            (Func<uint, byte, uint>)((h, b) => h * 33U + (uint)b));
    }
}