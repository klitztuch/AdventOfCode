using AdventOfCode;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Year2021.Day1
{
    public static class Helper
    {
        public static int[] ParseIntArray(string input)
        {
            return Array.ConvertAll(input.Lines(), int.Parse);
        }
    }
}