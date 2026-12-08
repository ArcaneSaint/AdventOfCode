namespace AdventOfCode.Solvers.Year2026;

internal class Day08Solver(string part1Test = "", string part2Test = "") : BaseSolver2026<string>(08, part1Test, part2Test)
{
    public override string Part1(params string[] input)
    {
        var seed = input[0].Split(':').Last().Trim().ToList();
        var start = int.Parse(input[1].Split(':').Last().Trim());
        var length = int.Parse(input[2].Split(':').Last().Trim());
        var i = 0;

        while (seed.Count < start + length)
        {
            for (int j = i + i; j >= i; --j)
            {
                seed.Add(seed.ElementAt(j));
            }
            ++i;
        }

        var debug = new String(seed.ToArray());
        return new String(seed[(start-1)..(start-1 + length)].ToArray());
    }

    public override string Part2(params string[] input)
    {
        var seed = input[0].Split(':').Last().Trim().ToList();
        var start = int.Parse(input[1].Split(':').Last().Trim()) + 100000000000000;
        var length = int.Parse(input[2].Split(':').Last().Trim());
        var i = 0;

        while (seed.Count < start + length)
        {
            for (int j = i + i; j >= i; --j)
            {
                seed.Add(seed.ElementAt(j));
            }
            ++i;
        }


        //return new String(seed[(start - 1)..(start - 1 + length)].ToArray());
        return "";
    }
}