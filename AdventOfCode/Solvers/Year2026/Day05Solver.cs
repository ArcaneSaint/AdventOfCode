using System.Text.RegularExpressions;

namespace AdventOfCode.Solvers.Year2026;

internal partial class Day05Solver(long part1Test = 0, long part2Test = 0) : BaseSolver2026<long>(5, part1Test, part2Test)
{

	enum Operator
	{
		Append,
		Mul,
		Div,
		Change,
		Oct,
		Backspace
	}
	private class Command(string OriginalData, Operator Operator, int Value, int Value2 = 0)
	{
		public string? OriginalData { get; internal set; } = OriginalData;

		public string Apply(string input)
		{
			switch (Operator)
			{
				case Operator.Append:
					{
						return $"{input}{Value}";
					}
				case Operator.Mul:
					{
						if (input.Length > 0)
						{
							return $"{int.Parse(input) * Value}";
						}
						break;
					}
				case Operator.Div:
					{
						if (input.Length > 0)
						{
							return $"{int.Parse(input) / Value}";
						}
						break;
					}
				case Operator.Change:
					{
						if (input.Length > 0)
						{
							return input.Replace((char)('0' + Value), (char)('0' + Value2));
						}
						if (Value == 0)
						{
							return $"{Value2}";
						}
						break;
					}
				case Operator.Oct:
					{
						if (input.Length > 0)
						{
							return $"{int.Parse(input).ToOctal()}";
						}
						break;
					}
				case Operator.Backspace:
					{
						if (input.Length > 0)
						{
							return input[..^1];
						}

						break;
					}
			}
			return input;
		}
	}

	public override long Part1(params string[] input)
	{
		var allCommands = ParseInput(input);

		var allResults = DeepSeek("", allCommands, new List<Command>(), 3).Where(x => !String.IsNullOrWhiteSpace(x.Result)).DistinctBy(x => x.Result).ToList();
		foreach (var item in allResults.OrderBy(x => int.Parse(x.Result)).ToList())
		{
			//Console.WriteLine($"{item.Result}: {String.Join(", ", item.ResultingCommands.Select(x => x.OriginalData))}");
		}
		return allResults.Sum(x => Int32.Parse(x.Result));
	}

	private static List<Command> ParseInput(string[] input)
	{
		var allCommands = new List<Command>();
		var data = input[0].Split(' ');
		foreach (var cmd in data)
		{
			//cmd = [xxx]
			allCommands.Add(
				cmd switch
				{
					{ Length: 3 } => new Command(cmd, Operator.Append, int.Parse(cmd[1..2])),
					var item when MulRegex().IsMatch(item) => new Command(cmd, Operator.Mul, int.Parse(cmd[2..3])),
					var item when DivRegex().IsMatch(item) => new Command(cmd, Operator.Div, int.Parse(cmd[2..3])),
					var item when ChangeRegex().IsMatch(item) => new Command(cmd, Operator.Change, int.Parse(cmd[1..2]), int.Parse(cmd[4..5])),
					var item when OctRegex().IsMatch(item) => new Command(cmd, Operator.Oct, 0),
					var item when BackspaceRegex().IsMatch(item) => new Command(cmd, Operator.Backspace, 0),
				}
			);
		}

		return allCommands;
	}

	private IEnumerable<(string Result, List<Command> ResultingCommands)> DeepSeek(string input, List<Command> commands, List<Command> currentCommands, int targetDepth)
	{
		var result = input;
		foreach (var cmd in currentCommands)
		{
			result = cmd.Apply(result);
		}
		yield return (result, currentCommands);

		if (currentCommands.Count < targetDepth)
		{
			foreach (var cmd in commands)
			{
				var subResults = DeepSeek(input, commands, [.. currentCommands, cmd], targetDepth);
				foreach (var subResult in subResults)
				{
					yield return subResult;
				}
			}
		}
	}


	public override long Part2(params string[] input)
	{
		var allCommands = ParseInput(input);

		HashSet<string> seen = new();
		List<List<Command>> subCommandList = new();
		allCommands.ForEach(x => subCommandList.Add([x]));

		do
		{
			List<List<Command>> nextCommandList = new();
			foreach (var currentCommands in subCommandList)
			{
				var result = "";
				foreach (var cmd in currentCommands)
				{
					result = cmd.Apply(result);
				}
				if (!seen.Contains(result) && result.Length <= 4)
				{
					seen.Add(result);
					foreach (var cmd in allCommands)
					{
						nextCommandList.Add([.. currentCommands, cmd]);
					}
				}
			}

			subCommandList = nextCommandList;
		} while (subCommandList.Any());



		return seen.Where(x => !String.IsNullOrWhiteSpace(x)).Select(x => Int32.Parse(x)).Distinct().Sum();
	}

	[GeneratedRegex(@"^\[\*\d\]$")]
	private static partial Regex MulRegex();
	[GeneratedRegex(@"^\[/\d\]$")]
	private static partial Regex DivRegex();
	[GeneratedRegex(@"^\[\d->\d\]$")]
	private static partial Regex ChangeRegex();
	[GeneratedRegex(@"^\[oct\]$")]
	private static partial Regex OctRegex();
	[GeneratedRegex(@"^\[bksp\]$")]
	private static partial Regex BackspaceRegex();
}