using AdventOfCode;
using System.Collections;
using System.IO;
using System.Linq;

namespace Year2021.Day3
{
    public static class Helper
    {
        public static BitArray[] ParseBitArrays(string input)
        {
            return input.Lines().Select(o =>
            {
                var bitArray = new BitArray(o.Length);
                for (int i = 0; i < o.Length; i++)
                {
                    bitArray[i] = o[i] == '1';
                }

                return bitArray;
            })
                .ToArray();
        }
    }
}