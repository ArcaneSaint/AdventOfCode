namespace AdventOfCode.Solvers.Year2026;

internal class Day11Solver(long part1Test = 0, long part2Test = 0) : BaseSolver2026<long>(11, part1Test, part2Test)
{
    class Instruction
    {
        public bool InstructionType { get; set; }
        public int Value { get; set; }
        public int Condition { get; set; }
    }
    public override long Part1(params string[] input)
    {
        var acc = 2026L;
        /*acc = acc + 48 if acc < 460
           acc = 1538 - acc
           acc = 2109 - acc if acc > 1055*/
        return Solve(acc, input);
    }

    public long Solve(long acc, params string[] input)
    {
        /*acc = acc + 48 if acc < 460
           acc = 1538 - acc
           acc = 2109 - acc if acc > 1055*/
        foreach (var line in input)
        {
            var instructions = line.Split(" ");
            var isAdd = instructions[3] == "+";
            var val = Int64.Parse(isAdd ? instructions[4] : instructions[2]);
            var hasCondition = instructions.Length == 9;
            var execute = true;
            if (hasCondition)
            {
                var comp = Int64.Parse(instructions[8]);
                execute = instructions[7] == ">" ? acc > comp : acc < comp;
            }

            if (execute)
            {
                if (isAdd)
                {
                    acc += val;
                }
                else
                {
                    acc = val - acc;
                }
            }
        }
        return acc;
    }

    public override long Part2(params string[] input)
    {
        var result = 0;
        var acc = 0;
        return Solve(acc, input);
    }
}