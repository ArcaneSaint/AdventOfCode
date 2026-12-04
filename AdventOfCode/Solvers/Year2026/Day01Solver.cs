namespace AdventOfCode.Solvers.Year2026;

internal class Day01Solver(long part1Test = 0, long part2Test = 0) : BaseSolver2026<long>(1, part1Test, part2Test)
{
    public override long Part1(params string[] input)
    {
        var top3 = CountIds(input).OrderByDescending(x => x.Value).Take(3).ToList();
        return top3[0].Key * top3[1].Key * top3[2].Key;
    }

    public override long Part2(params string[] input)
    {
        var top3 = CountIds(input).OrderBy(x => x.Value).Take(3).ToList();
        return top3[0].Key * top3[1].Key * top3[2].Key;
    }
    private static Dictionary<int, int> CountIds(string[] input)
    {
        var ids = new Dictionary<int, int>();
        foreach (var line in input)
        {
            var key = Int32.Parse(line);
            if (!ids.TryAdd(key, 1))
            {
                ids[key]++;
            }
        }

        return ids;
    }
}