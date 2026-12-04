namespace AdventOfCode.Solvers.Year2026;

internal class Day04Solver(long part1Test = 0, long part2Test = 0) : BaseSolver2026<long>(4, part1Test, part2Test)
{
	public override long Part1(params string[] input)
	{
		var total = 0;

		foreach (var line in input)
		{
			total += SolveBarcode(line);
		}

		return total;
	}

	private int SolveBarcode(string line)
	{
		for (int i = 1; i < line.Length; ++i)
		{
			var substrings = line.Chunk(i).ToList();

			substrings[substrings.Count() - 1] = new string(substrings.Last()).PadRight(substrings[0].Length, '?').ToArray();

			var isValid = true;
			for (int j = 0; j < i && isValid; ++j)
			{
				var charsInPos = substrings.Select(c => c[j]).Distinct().ToList();
				if (charsInPos.Count() > 2 || (charsInPos.Count() == 2 && !charsInPos.Any(c => c == '?')))
				{
					isValid = false;
				}
			}
			if (isValid)
			{
				return i;
			}
		}
		return line.Length;
	}


	public override void Visualize(params string[] input)
	{
		Console.Clear();
		Console.CursorVisible = false;

		//var all = new string[] { String.Join("", input.ToList()) };
		var all = input;

		var total = 0;
		foreach (var line in all)
		{
			for (int i = 1; i < line.Length; ++i)
			{
				Console.Clear();
				var substrings = line.Chunk(i).ToList();

				substrings[substrings.Count() - 1] = new string(substrings.Last()).PadRight(substrings[0].Length, '?').ToArray();

				substrings.Take(Console.WindowHeight - 1).ToList().ForEach(Console.WriteLine);
				var isValid = true;
				for (int j = 0; j < i && isValid; ++j)
				{
					var charsInPos = substrings.Select(c => c[j]).ToList();
					RenderColumn(ConsoleColor.Blue, j, charsInPos);
					Thread.Sleep(15);
					if (charsInPos.Distinct().Count() > 2 || (charsInPos.Distinct().Count() == 2 && !charsInPos.Any(c => c == '?')))
					{
						isValid = false;
						//render the column in red
						RenderColumn(ConsoleColor.Red, j, charsInPos);
						Thread.Sleep(50);
					}
					else
					{
						//render the column in green
						RenderColumn(ConsoleColor.Green, j, charsInPos);
					}
					Thread.Sleep(25);
				}
				if (isValid)
				{
					total += i;
					break;
				}
			}
			total += line.Length;
			Thread.Sleep(500);
		}
		Console.WriteLine();
		Console.WriteLine();
		Console.WriteLine(total);
	}

	private void RenderColumn(ConsoleColor color, int j, List<char> charsInPos)
	{
		Console.CursorTop = 0;
		Console.CursorLeft = j;
		using (new ColorOutputter(color))
		{
			for (int i = 0; i < charsInPos.Count; ++i)
			{
				if(Console.CursorTop == Console.WindowHeight-1)
				{
					Console.CursorTop = 0;
					return;
				}
				Console.Write(charsInPos[i]);
				Console.CursorLeft = j;
				Console.CursorTop += 1;
			}
		}
	}

	public override long Part2(params string[] input)
	{
		var all = String.Join("", input.ToList());
		return SolveBarcode(all);
	}
}