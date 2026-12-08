using System.Text.RegularExpressions;

namespace AdventOfCode.Solvers.Year2026;

internal partial class Day06Solver(long part1Test = 0, string part2Test = "") : BaseSolver2026<long, string>(6, part1Test, part2Test)
{
	public class Node()
	{
		public string Id { get; set; }
		public List<Node> Neighbours { get; set; } = new();
		public int Depth { get; set; }

		public (int X, int Y) Coordinates { get; set; }
		public List<(int X, int Y)> CoordinatePosibilities { get; set; } = new();
	}

	private List<Node> ParseInput(params string[] input)
	{
		List<Node> nodes = new();
		foreach (var line in input)
		{
			var p1 = line.Split('-');
			var node = nodes.FirstOrDefault(x => x.Id == p1[0]);

			if (node == null)
			{
				node = new Node()
				{
					Id = p1[0],
				};
				nodes.Add(node);
			}

			foreach (var neighbourId in p1[1].Split(','))
			{
				var neighbour = nodes.FirstOrDefault(x => x.Id == neighbourId);
				if (neighbour == null)
				{
					neighbour = new Node()
					{
						Id = neighbourId
					};
					nodes.Add(neighbour);
				}
				neighbour.Neighbours.Add(node);
				node.Neighbours.Add(neighbour);
			}
		}
		return nodes;
	}

	public override long Part1(params string[] input)
	{
		var nodes = ParseInput(input);

		var corners = nodes.Where(x => x.Neighbours.Count < 4).ToList();
		corners.ForEach(n => n.Depth = 1);
		FillDepths(corners);

		var result = nodes.MaxBy(x => x.Depth).Id;
		return int.Parse(result);
	}

	private static void FillDepths(List<Node> corners)
	{
		var frontier = corners;
		do
		{
			var nextFrontier = new List<Node>();

			foreach (var node in frontier)
			{
				foreach (var neighbour in node.Neighbours)
				{
					if (neighbour.Depth == 0)
					{
						neighbour.Depth = node.Depth + 1;
						nextFrontier.Add(neighbour);
					}
				}
			}

			frontier = nextFrontier;
		} while (frontier.Any());
	}


	private void LockInCoords(List<Node> nodes)
	{
		foreach (var node in nodes)
		{
			if (node.CoordinatePosibilities.Count == 1)
			{
				node.Coordinates = node.CoordinatePosibilities.First();
			}
		}
	}
	private void TrimFoundCoords(List<Node> nodes)
	{
		var foundCoords = nodes.Select(x => x.Coordinates).Where(x => x != (0, 0)).ToList();
		foreach (var node in nodes.Where(x => x.Coordinates == (0, 0)))
		{
			var next = node.CoordinatePosibilities.Where(x => !foundCoords.Any(c => c.X == x.X && c.Y == x.Y)).ToList();
			node.CoordinatePosibilities = next;
		}
	}

	private void TryOrder(List<Node> nodes)
	{
		var n1 = nodes.FirstOrDefault(n => n.Id == "1");
		var n2 = nodes.FirstOrDefault(n => n.Id == "2");
		var n3 = nodes.FirstOrDefault(n => n.Id == "3");
		n1.CoordinatePosibilities.Add(n1.Coordinates);
		var frontier = new List<Node>() { n1 };

		do
		{
			var nextFrontier = new List<Node>();

			foreach (var node in frontier)
			{
				foreach (var neighbour in node.Neighbours)
				{
					if (neighbour.CoordinatePosibilities.Count == 0)
					{
						foreach (var poss in node.CoordinatePosibilities)
						{
							neighbour.CoordinatePosibilities.AddRange(
								[
									(poss.X - 1, poss.Y)
									,(poss.X, poss.Y+1)
									,(poss.X + 1, poss.Y)
									,(poss.X, poss.Y-1)
								]);
							neighbour.CoordinatePosibilities = neighbour.CoordinatePosibilities.Distinct().ToList();
							nextFrontier.Add(neighbour);
						}
					}
				}
			}
			frontier = nextFrontier;
			CleanupGrid(nodes);
		} while (frontier.Any());
	}

	private void CleanupGrid(List<Node> nodes)
	{
		var cleanupFrontier = nodes.Where(x => x.Coordinates != (0, 0)).ToList();
		cleanupFrontier.ForEach(n => n.CoordinatePosibilities = [n.Coordinates]);
		LockInCoords(nodes);
		TrimFoundCoords(nodes);
		do
		{
			var nextFrontier = new List<Node>();

			foreach (var node in cleanupFrontier)
			{
				foreach (var neighbour in node.Neighbours)
				{
					//remove all possibilities with distance > 1
					var newPoss = new List<(int X, int Y)>();
					foreach (var poss in neighbour.CoordinatePosibilities)
					{
						foreach (var p in node.CoordinatePosibilities)
						{
							if (Math.Abs(poss.X - p.X) + Math.Abs(poss.Y - p.Y) == 1)
							{
								newPoss.Add(poss);
							}
						}
					}
					newPoss = newPoss.Distinct().ToList();
					if (neighbour.CoordinatePosibilities.Count != newPoss.Count)
					{
						nextFrontier.Add(neighbour);
						nextFrontier.Add(node);
					}
					neighbour.CoordinatePosibilities = newPoss;
				}
			}

			LockInCoords(nodes);
			TrimFoundCoords(nodes);

			cleanupFrontier = nextFrontier.Distinct().ToList();
		} while (cleanupFrontier.Any());
	}

	public override string Part2(params string[] input)
	{
		var nodes = ParseInput(input);
		InitCoords(nodes);
		var target = IsTest ? "7" : "2026";

		var corners = nodes.Where(x => x.Neighbours.Count == 2).ToList();
		var edges = nodes.Where(x => x.Neighbours.Count < 4).ToList();
		edges.ForEach(n => n.Depth = 1);
		FillDepths(edges);

		var frontier = nodes.Where(x => x.Coordinates != (0, 0)).ToList();

		//we could just make an attempt?
		TryOrder(nodes);

		var result = nodes.FirstOrDefault(n => n.Id == target);
		return $"{result.Coordinates.X},{result.Coordinates.Y}";
	}

	private void InitCoords(List<Node> nodes)
	{
		var n1 = nodes.FirstOrDefault(n => n.Id == "1");
		var n2 = nodes.FirstOrDefault(n => n.Id == "2");
		var n3 = nodes.FirstOrDefault(n => n.Id == "3");

		if (IsTest)
		{
			n1.Coordinates = (11, 20);
			n2.Coordinates = (10, 22);
			n3.Coordinates = (12, 20);
		}
		else
		{
			n1.Coordinates = (47, 30);
			n2.Coordinates = (29, 59);
			n3.Coordinates = (56, 35);
		}
	}
}