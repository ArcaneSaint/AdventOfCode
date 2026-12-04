namespace AdventOfCode.Solvers.Year2026;

internal class Day03Solver(long part1Test = 0, long part2Test = 0) : BaseSolver2026<long>(3, part1Test, part2Test)
{
    public override long Part1(params string[] input)
    {
        var squares = 0;

        for (var i = 0; i < input.Length; ++i)
        {
            for (var j = 0; j < input[i].Length; ++j)
            {
                if (input[i][j] == '#')
                {
                    for (var x = 1; i + x < input.Length && j + x < input.Length; ++x)
                    {
                        if (input[i + x][j] == '#'
                            && input[i][j + x] == '#'
                            && input[i + x][j + x] == '#')
                        {
                            ++squares;
                        }
                    }
                }
            }
        }

        return squares;
    }

    public override long Part2(params string[] input)
    { 
        //Console.Clear();
        //Console.CursorVisible = false;
        var squares = 0;

        for (var i = 0; i < input.Length; ++i)
        {
            for (var j = 0; j < input[i].Length; ++j)
            {
                for (var x = 1; i + x < input.Length && j + x < input.Length; ++x)
                {
                    for (var offset = 0; offset < x; ++offset)
                    {
                        //Visualize(input);
                        //Console.CursorTop = i;
                        //Console.CursorLeft = j + offset;
                        //Console.Write('?');

                        //Console.CursorTop = i + x - offset;
                        //Console.CursorLeft = j;
                        //Console.Write('?');

                        //Console.CursorTop = i + offset;
                        //Console.CursorLeft = j + x;
                        //Console.Write('?');

                        //Console.CursorTop = i + x;
                        //Console.CursorLeft = j + x - offset;
                        //Console.Write('?');

                        if (input[i][j + offset] == '#' //upperleft
                            && input[i + x - offset][j] == '#' //bottomleft
                            && input[i + offset][j + x] == '#' //upperright
                            && input[i + x][j + x - offset] == '#') //bottomright
                        {
                            ++squares;

                            //Console.CursorLeft = 0;
                            //Console.CursorTop = input.Length + 2;
                            //Console.WriteLine($"Squares: {squares}");
                            //Thread.Sleep(500);
                        }
                        //Thread.Sleep(100);
                    }
                }
            }
        }

        return squares;
    }

    public override void Visualize(params string[] input)
    {
		Console.Clear();
		Console.CursorVisible = false;
		var squares = 0;

		for (var i = 0; i < input.Length; ++i)
		{
			for (var j = 0; j < input[i].Length; ++j)
			{
				for (var x = 1; i + x < input.Length && j + x < input.Length; ++x)
				{
					for (var offset = 0; offset < x; ++offset)
					{
                        Render(input);
                        Console.CursorTop = i;
                        Console.CursorLeft = j + offset;
                        Console.Write('?');

                        Console.CursorTop = i + x - offset;
                        Console.CursorLeft = j;
                        Console.Write('?');

                        Console.CursorTop = i + offset;
                        Console.CursorLeft = j + x;
                        Console.Write('?');

                        Console.CursorTop = i + x;
                        Console.CursorLeft = j + x - offset;
                        Console.Write('?');

                        if (input[i][j + offset] == '#' //upperleft
							&& input[i + x - offset][j] == '#' //bottomleft
							&& input[i + offset][j + x] == '#' //upperright
							&& input[i + x][j + x - offset] == '#') //bottomright
						{
							++squares;

							Console.CursorLeft = 0;
							Console.CursorTop = input.Length + 2;
							Console.WriteLine($"Squares: {squares}");
							Thread.Sleep(1000);
						}
						Thread.Sleep(500);
					}
				}
			}
		}
		Render(input);
		Console.WriteLine();
		Console.WriteLine();
		Console.WriteLine();
	}

	private void Render(params string[] input)
	{
		Console.CursorLeft = 0;
		Console.CursorTop = 0;
		foreach (var line in input)
		{
			Console.WriteLine(line);
		}
	}
}