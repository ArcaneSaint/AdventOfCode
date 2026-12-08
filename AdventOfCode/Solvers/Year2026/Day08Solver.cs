namespace AdventOfCode.Solvers.Year2026;

internal class Day08Solver(string part1Test = "", string part2Test = "") : BaseSolver2026<string>(08, part1Test, part2Test)
{
	private string seed;
	public override string Part1(params string[] input)
	{
		memo = new();
		seed = input[0].Split(':').Last().Trim();
		var start = int.Parse(input[1].Split(':').Last().Trim());
		var length = int.Parse(input[2].Split(':').Last().Trim());

		var result = "";
		for (int x = 0; x < length; ++x)
		{
			result += CharacterAtPositionN(start + x);
		}

		return result;
	}



	/// <summary>
	/// 1-indexed!
	/// </summary>
	/// <param name="position"></param>
	/// <returns></returns>
	public char CharacterAtPositionN(long position)
	{
		if (position <= seed.Length)
		{
			return seed[(int)position - 1];
		}
		if (memo.ContainsKey(position))
		{
			return memo[position];
		}
		var triangleOffset = position - seed.Length;
		//first, get the N, for first triangle number that contains our target
		var targetTriangle = FindN(triangleOffset);
		var totalPreviousTriangle = ((targetTriangle - 1) * (targetTriangle)) / 2;
		var inRowOffset = triangleOffset - totalPreviousTriangle - 1;
		var startingInTriangle = targetTriangle * 2 - 1;

		var resultingIndex = startingInTriangle - inRowOffset;
		//this number is the starting index for our row, not our string
		// now we know what number this tirangle row starts with, now find the distance?


		memo.Add(position, CharacterAtPositionN(resultingIndex));
		return memo[position];
	}

	private Dictionary<long, char> memo = new();

	public override string Part2(params string[] input)
	{
		memo = new();
		seed = input[0].Split(':').Last().Trim();
		var start = int.Parse(input[1].Split(':').Last().Trim()) + 100000000000000;
		var length = int.Parse(input[2].Split(':').Last().Trim());

		var result = "";
		for (int x = 0; x < length; ++x)
		{
			result += CharacterAtPositionN(start + x);
		}

		return result;
	}

	private long FindN(long targetNumber)
	{
		long i = 0;

		for (i = 0; i <= targetNumber; ++i)
		{
			if (Triangle(i - 1) <= targetNumber && Triangle(i) >= targetNumber)
			{
				return i;
			}
		}

		return i;
	}
	private long Triangle(long n)
	{
		return (n * (n + 1)) / 2;
	}
}


/*
	         a				 1	
            c b				 2	
           e d c			 3	
          c a e d			 4	
         e b c a e			 5	
		c d e b c a			 6	
	   a c c d e b c		 7	
	  d e a c c d e b		 8	
	 b e d e a c c d e		 9	
	a c b e d e a c c d		10	
   c e a c b e d e a c c	11	
   

	         1				 1	
            3 2				 2	
           6 5 4			 3	
          7 6 5 4			 4	
         9 8 0 1 2			 5	
		1 0 9 8 7 6			 6	
	   a c c d e b c		 7	
	  d e a c c d e b		 8	
	 b e d e a c c d e		 9	
	a c b e d e a c c d		10	
   c e a c b e d e a c c	11	
*/