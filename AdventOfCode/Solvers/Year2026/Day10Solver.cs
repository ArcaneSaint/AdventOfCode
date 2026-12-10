using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace AdventOfCode.Solvers.Year2026;

internal class Day10Solver(long part1Test = 0, long part2Test = 0) : BaseSolver2026<long>(10, part1Test, part2Test)
{
	enum Direction
	{
		Up,
		Down,
		Left,
		Right
	}

	class Tile()
	{
		public bool IsWall { get; set; }
		public bool IsShelter { get; set; }
		//public Dictionary<Direction, Tile> Neighbours { get; set; }

		public int Row { get; set; }
		public int Col { get; set; }


		public Tile? Up { get; set; }
		public Tile? Down { get; set; }
		public Tile? Left { get; set; }
		public Tile? Right { get; set; }

		private List<Tile> neighbours;

		public List<Tile> Neighbours
		{
			get
			{
				if (neighbours == null)
				{
					neighbours = new List<Tile>()
					{
						Up,Down,Left,Right
					}.Where(x => x != null).ToList();
				}

				return neighbours;
			}
		}
	}


	private List<Tile> ParseInputs(params string[] input)
	{
		robotPositions = new();
		var tiles = new List<Tile>();
		var row = 0;

		foreach (var line in input)
		{
			var col = 0;
			foreach (var c in line)
			{
				var tile = new Tile
				{
					IsShelter = c == 'S',
					IsWall = c == '#',
					Col = col,
					Row = row,
					Up = tiles.FirstOrDefault(t => t.Col == col && t.Row == row - 1),
					Down = tiles.FirstOrDefault(t => t.Col == col && t.Row == row + 1),
					Left = tiles.FirstOrDefault(t => t.Col == col - 1 && t.Row == row),
					Right = tiles.FirstOrDefault(t => t.Col == col + 1 && t.Row == row)
				};
				tile.Up?.Down = tile;
				tile.Down?.Up = tile;
				tile.Left?.Right = tile;
				tile.Right?.Left = tile;

				if (c == '@')
				{
					robotPositions.Add((row, col));
				}
				tiles.Add(tile);
				col++;
			}

			row++;
		}
		return tiles;
	}

	List<(int Row, int Col)> robotPositions = new();

	public override long Part1(params string[] input)
	{
		var tiles = ParseInputs(input);

		var groups = robotPositions.GroupBy(p => p.Row);

		var total = 1l;
		foreach (var group in groups)
		{
			var subTotal = 0l;
			foreach (var robot in group)
			{
				//solve the maze
				subTotal += SolveMaze(robot, tiles);
			}
			total *= subTotal;
		}


		return total;
	}

	private long SolveMaze((int Row, int Col) startPosition, List<Tile> tiles)
	{
		var startingTile = tiles.FirstOrDefault(x => x.Row == startPosition.Row && x.Col == startPosition.Col);
		var frontier = startingTile.Neighbours.Where(x => !x.IsWall).ToList();
		var visited = new List<Tile>() { startingTile };

		var steps = 0;
		do
		{
			var nextFrontier = new List<Tile>();
			++steps;
			//and this will just be A*
			foreach (var tile in frontier)
			{
				if (tile.IsShelter)
				{
					return steps;
				}
				if (!visited.Contains(tile))
				{
					visited.Add(tile);
					nextFrontier.AddRange(tile.Neighbours.Where(x => !x.IsWall).ToList());
				}
			}

			frontier = nextFrontier;
		} while (frontier.Any());

		return Int32.MaxValue;
	}


	private bool PositionInSet((int Row, int Col)[] position, List<(int Row, int Col)[]> sets)
	{
		return sets.Any(set => set.SequenceEqual(position));
	}

	private class SetComparer<T> : IEqualityComparer<T[]>
	{
		public bool Equals(T[]? x, T[]? y)
		{
			if (ReferenceEquals(x, y)){ 
				return true;
			}
			return x.AsSpan().SequenceEqual(y);
		}

		public int GetHashCode([DisallowNull] T[] obj)
		{
			var hash = new HashCode();
			foreach (var item in obj)
			{
				hash.Add(item);
			}
			return hash.ToHashCode();
		}
	}

	private long SolveBroadCast((int Row, int Col)[] robots, List<Tile> tiles)
	{
		HashSet<(int Row, int Col)[]> seenPositions = new(new SetComparer<(int Row, int Col)>());

		var steps = 0;
		var frontier = new List<(int Row, int Col)[]>() { robots };


		do
		{
			var nextFrontier = new List<(int Row, int Col)[]>();
			frontier.ForEach(frontier => seenPositions.Add(frontier));

			if (frontier.Any(pos => pos.Select(robot => tiles.FirstOrDefault(tile => tile.Row == robot.Row && tile.Col == robot.Col)).All(x => x.IsShelter)))
			{
				return steps;
			}

			nextFrontier = frontier.AsParallel().SelectMany(robotSet =>
			{
				var subReturnSet = new List<(int Row, int Col)[]>();
				foreach (var direction in new[] { Direction.Up, Direction.Right, Direction.Down, Direction.Left })
				{
					var nextPos = new (int Row, int Col)[robotSet.Length];
					for (int i = 0; i < robotSet.Length; i++)
					{
						//move each up,right,left,down
						var robot = robotSet[i];
						var tile = tiles.FirstOrDefault(tile => tile.Row == robot.Row && tile.Col == robot.Col);
						switch (direction)
						{
							case Direction.Up:
								{
									nextPos[i] = !tile.Up.IsWall ? (robot.Row - 1, robot.Col) : (robot.Row, robot.Col);
									break;
								}
							case Direction.Right:
								{
									nextPos[i] = !tile.Right.IsWall ? (robot.Row, robot.Col + 1) : (robot.Row, robot.Col);
									break;
								}
							case Direction.Down:
								{
									nextPos[i] = !tile.Down.IsWall ? (robot.Row + 1, robot.Col) : (robot.Row, robot.Col);
									break;
								}
							case Direction.Left:
								{
									nextPos[i] = !tile.Left.IsWall ? (robot.Row, robot.Col - 1) : (robot.Row, robot.Col);
									break;
								}
						}
					}

					if (!seenPositions.Contains(nextPos))
					{
						subReturnSet.Add(nextPos);
					}
				}
				return subReturnSet;
			}).ToList();



			/*var currentTiles = robotSet.Select(robot => tiles.FirstOrDefault(tile => tile.Row == robot.Row && tile.Col == robot.Col)).ToList();
				if (currentTiles.All(x => x.IsShelter))
				{
					return steps;
				}*/

			//foreach (var robotSet in frontier)
			//{
			//	var currentTiles = robotSet.Select(robot => tiles.FirstOrDefault(tile => tile.Row == robot.Row && tile.Col == robot.Col)).ToList();
			//	if (currentTiles.All(x => x.IsShelter))
			//	{
			//		return steps;
			//	}

			//	foreach (var direction in new[] { Direction.Up, Direction.Right, Direction.Down, Direction.Left })
			//	{
			//		var nextPos = new (int Row, int Col)[robotSet.Length];
			//		for (int i = 0; i < robotSet.Length; i++)
			//		{
			//			//move each up,right,left,down
			//			var robot = robotSet[i];
			//			var tile = tiles.FirstOrDefault(tile => tile.Row == robot.Row && tile.Col == robot.Col);
			//			switch (direction)
			//			{
			//				case Direction.Up:
			//					{
			//						nextPos[i] = !tile.Up.IsWall ? (robot.Row - 1, robot.Col) : (robot.Row, robot.Col);
			//						break;
			//					}
			//				case Direction.Right:
			//					{
			//						nextPos[i] = !tile.Right.IsWall ? (robot.Row, robot.Col + 1) : (robot.Row, robot.Col);
			//						break;
			//					}
			//				case Direction.Down:
			//					{
			//						nextPos[i] = !tile.Down.IsWall ? (robot.Row + 1, robot.Col) : (robot.Row, robot.Col);
			//						break;
			//					}
			//				case Direction.Left:
			//					{
			//						nextPos[i] = !tile.Left.IsWall ? (robot.Row, robot.Col - 1) : (robot.Row, robot.Col);
			//						break;
			//					}
			//			}
			//		}

			//		if (!PositionInSet(nextPos, seenPositions))
			//		{
			//			nextFrontier.Add(nextPos);
			//			seenPositions.Add(nextPos);
			//		}
			//	}

			//}

			frontier = nextFrontier.Distinct().ToList();
			++steps;
		} while (frontier.Any());

		return Int32.MaxValue;
	}

	public override long Part2(params string[] input)
	{
		var tiles = ParseInputs(input);

		var groups = robotPositions.GroupBy(p => p.Row);

		var total = 1l;
		foreach (var group in groups)
		{
			var subTotal = 0l;
			//solve the maze
			subTotal += SolveBroadCast(group.ToArray(), tiles);

			total *= subTotal;
		}


		return total;
	}
}


/*###################
#@#...#@....#@....#
#.#.#.#.###.#.#####
#...#.#.#.#.#.#...#
#.#####.#.#.#.#.#.#
#....S#...#S#...#S#
###################*/