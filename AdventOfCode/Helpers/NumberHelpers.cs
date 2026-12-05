using System.Runtime.CompilerServices;

namespace AdventOfCode.Helpers;

internal static class NumberHelpers
{
    public static int ToOctal(this int value)
    {
        return int.Parse(Convert.ToString(value, toBase: 8));
    }
}

