using AdventOfCode;
using System;
using System.IO;
using System.Linq;

namespace Year2021.Day2
{
    public static class Helper
    {
        public static Command[] ParseCommandArray(string input)
        {
            var fileInput = input.Lines().Select(o =>
            {
                var command = o.Split(" ");
                return new Command()
                {
                    Movement = Enum.Parse<Movement>(command[0], true),
                    Steps = int.Parse(command[1])
                };
            });
            return fileInput.ToArray();

        }
    }
}