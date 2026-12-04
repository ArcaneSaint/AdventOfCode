namespace AdventOfCode.Solvers.Year2026;

internal class Day02Solver(long part1Test = 0, long part2Test = 0) : BaseSolver2026<long>(2, part1Test, part2Test)
{
    private static string pattern = "roygbvroygbvroygbvroygbv";

    private static int Distance(char start, char end)
    {
        return pattern[(pattern.IndexOf(start) + (start == end ? 1 : 0))..].IndexOf(end) + (start == end ? 1 : 0);
    }
    public override long Part1(params string[] input)
    {
        var line = input[0];
        var prev = 'r';
        var total = 0;
        foreach (var c in line)
        {
            var d = Distance(prev, c);
            total += d;
            prev = c;
        }

        return total;
    }

    public override long Part2(params string[] input)
    {
        var line = new String(input[0].OrderBy(c => "rvbgyo".IndexOf(c)).ToArray());
        return Part1(line);
    }
}