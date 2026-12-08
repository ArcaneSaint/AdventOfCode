using System.Text.RegularExpressions;

namespace AdventOfCode.Solvers.Year2026;

internal class Day07Solver(string part1Test = "", string part2Test = "") : BaseSolver2026<string>(7, part1Test, part2Test)
{
    private class Map()
    {
        public List<ILocation> Locations = new();
    }

    private interface ILocation
    {
        public string ID { get; set; }
        public (int X, int Y)? Coordinates { get; }
    }

    private class StaticLocation(string id, int x, int y) : ILocation
    {
        public Map Map { get; set; }
        public string ID { get; set; } = id;
        public (int X, int Y)? Coordinates { get; } = (x, y);
    }

    private class BeteenLocation(string id, string locationId1, string locationId2) : ILocation
    {
        public Map Map { get; set; }
        public string ID { get; set; } = id;

        private (int X, int Y)? coordinates;
        public (int X, int Y)? Coordinates
        {
            get
            {
                if (coordinates == null)
                {
                    coordinates = CalculateCoordinates();
                }
                return coordinates;
            }
        }

        private (int X, int Y)? CalculateCoordinates()
        {
            var location1 = Map.Locations.FirstOrDefault(x => x.ID == locationId1);
            var location2 = Map.Locations.FirstOrDefault(x => x.ID == locationId2);
            if (location1 == null || location2 == null)
            {
                return null;
            }
            if (location1.Coordinates == null || location2.Coordinates == null)
            {
                return null;
            }
            return ((location1.Coordinates.Value.X + location2.Coordinates.Value.X) / 2,
                (location1.Coordinates.Value.Y + location2.Coordinates.Value.Y) / 2);
        }
    }
    private class OffsetLocation(string id, string locationId, int offsetX, int offsetY) : ILocation
    {
        public Map Map { get; set; }
        public string ID { get; set; } = id;
        private (int X, int Y)? coordinates;
        public (int X, int Y)? Coordinates
        {
            get
            {
                if (coordinates == null)
                {
                    coordinates = CalculateCoordinates();
                }
                return coordinates;
            }
        }

        private (int X, int Y)? CalculateCoordinates()
        {
            var location = Map.Locations.FirstOrDefault(x => x.ID == locationId);
            if (location == null)
            {
                return null;
            }
            if (location.Coordinates == null)
            {
                return null;
            }
            return (location.Coordinates.Value.X + offsetX, location.Coordinates.Value.Y + offsetY);
        }
    }


    public override string Part1(params string[] input)
    {
        var map = new Map();
        foreach (var line in input)
        {
            map.Locations.Add(ParseInput(line, map));
        }

        var shovel = map.Locations.FirstOrDefault(x => x.ID == "SHOVEL");
        return $"{shovel.Coordinates.Value.X},{shovel.Coordinates.Value.Y}";
    }

    private ILocation ParseInput(string line, Map map)
    {
        if (line.Contains("from"))
        {
            // {ID} is +0,-0 from H
            var parsed = Regex.Match(line, "(.+) is (.\\d+),(.\\d+) from (.+)");
            return new OffsetLocation(parsed.Groups[1].Value, parsed.Groups[4].Value, int.Parse(parsed.Groups[2].Value),
                int.Parse(parsed.Groups[3].Value))
            { Map = map };
        }
        else if (line.Contains("between"))
        {
            //{ID} is between F and C
            var parsed = Regex.Match(line, "(.+) is between (.+) and (.+)");
            return new BeteenLocation(parsed.Groups[1].Value, parsed.Groups[2].Value, parsed.Groups[3].Value) { Map = map };
        }
        else
        {
            //F is at 9960,13817
            var parsed = Regex.Match(line, "(.+) is at (.\\d+),(.\\d+)");
            return new StaticLocation(parsed.Groups[1].Value, int.Parse(parsed.Groups[2].Value), int.Parse(parsed.Groups[3].Value)) { Map = map };
        }
    }

    public override string Part2(params string[] input)
    {
        var map = new Map();
        foreach (var line in input)
        {
            map.Locations.Add(ParseInput(line, map));
        }

        var n = 0;
        foreach (var x in map.Locations)
        {
            if (x.Coordinates != null)
            {
                n++;
            }
        }
        Console.WriteLine(n);

        var target = map.Locations.FirstOrDefault(x => x.ID == "X");
        return $"{target.Coordinates.Value.X},{target.Coordinates.Value.Y}";
    }
}