
namespace AdventOfCode.Solvers.Year2025;

internal class Day10Solver(long part1Test = 0, long part2Test = 0) : BaseSolver2025<long>(10, part1Test, part2Test)
{

    public override long Part1(params string[] input)
    {
        var result = 0;

        foreach (var line in input)
        {
            result += SolveMachine(line);
        }

        return result;
    }

    private int SolveMachine(string line)
    {
        var data = line.Split(' ');
        var endGoal = data[0][1..^1].Reverse();
        var options = data[1..^1];

        int endState = 0;
        foreach (var ch in endGoal)
        {
            if (ch == '#')
            {
                endState ^= 1;
            }
            endState <<= 1;
        }
        endState >>= 1;

        var machine = new Machine(0);

        foreach (var option in options)
        {
            machine.Options.Add(option[1..^1].Split(',').Select(x => x.ToInt()).ToList());
        }

        var frontier = new List<Machine>() { machine };
        var steps = 0;
        while (!frontier.Any(x => x.State == endState))
        {
            steps++;
            frontier = frontier.SelectMany(x => x.GetAllNeighbours()).DistinctBy(x => x.State).ToList();
        }


        return steps;
    }

    public override long Part2(params string[] input)
    {
        var result = 0;

        foreach (var line in input)
        {
            result += SolveJoltageMachine(line);
        }

        return result;
    }

    private int SolveJoltageMachine(string line)
    {
        var data = line.Split(' ');
        var endGoal = data[^1][1..^1];
        var options = data[1..^1];

        var endState = new List<int>();
        foreach (var s in endGoal.Split(','))
        {
            endState.Add(s.ToInt());
        }

        List<List<int>> machineOptions = new List<List<int>>();
        foreach (var option in options)
        {
            machineOptions.Add(option[1..^1].Split(',').Select(x => x.ToInt()).ToList());
        }

        var machine = new JoltageMachine(endState.Count, machineOptions);

        return machine.JoltageCalc(endState);
        //[.##.] (3) (1,3) (2) (2,3) (0,2) (0,1) {3,5,4,7}

        // j1 = inputs[5] + inputs[6]
        // j2 = inputs[1] + inputs[5]
        // j3 = inputs[2] + inputs[3] + inputs[4]
        // j4 = inputs[0] + inputs[1] + inputs[3]

    }

    internal class Formula
    {
        public List<bool> ListeningInputs { get; set; }

        public int Calculate(List<int> inputs)
        {
            return inputs.Where((i, index) => ListeningInputs[i]).Sum();
        }

    }

    internal class JoltageMachine
    {
        public List<Formula> JoltageFormulae { get; set; }
        public List<List<int>> Options { get; set; } = new();

        private int joltageLength;
        public JoltageMachine(int joltageLength, List<List<int>> options)
        {
            this.Options = options;
            this.joltageLength = joltageLength;
            //first initialize the formulae
            JoltageFormulae = Enumerable.Range(0, joltageLength).Select(x => new Formula()
            {
                ListeningInputs = Enumerable.Range(0, Options.Count).Select(x => false).ToList()
            }).ToList();

            for (var joltageIndex = 0; joltageIndex < joltageLength; joltageIndex++)
            {
                //get all options that contains 'joltageIndex'
                for (int optionIndex = 0; optionIndex < Options.Count; ++optionIndex)
                {
                    foreach (var index in Options[optionIndex])
                    {
                        //if this option triggers increment on this joltage, set listening
                        if (index == joltageIndex)
                        {
                            JoltageFormulae[joltageIndex].ListeningInputs[optionIndex] = true;
                        }
                    }
                }

            }
        }

        public int JoltageCalc(List<int> target)
        {
            var form = JoltageFormulae[0];
            var largestNumber = target.Max();
            var input = new List<int>();
            for (int i = 0; i < target.Count; ++i)
            {
                input.Add(0);
            }

            for (int n = 1; n < largestNumber; ++n)
            {

            }

            //var n = form.Calculate(new List<int> { 1, 0, 0 });


            return 0;
        }
    }

    internal class Machine
    {
        public int State { get; set; }

        public List<List<int>> Options { get; set; } = new();

        public Machine(int state)
        {
            State = state;
        }


        public List<Machine> GetAllNeighbours()
        {
            var result = new List<Machine>();
            foreach (var option in Options)
            {
                var nextState = State;
                foreach (var index in option)
                {
                    var mask = 0x1 << index;
                    nextState ^= mask;
                }
                var nextMachine = new Machine(nextState)
                {
                    Options = Options
                };
                result.Add(nextMachine);
            }
            return result;
        }
    }
}