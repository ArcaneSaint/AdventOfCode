using System.Diagnostics;
using System.Security.AccessControl;
using static System.Net.WebRequestMethods;

namespace AdventOfCode.Solvers.Year2026;

internal class Day09Solver(long part1Test = 0, long part2Test = 0) : BaseSolver2026<long>(9, part1Test, part2Test)
{
    public override long Part1(params string[] input)
    {
        var grid = ParseInput(input);
        //PrintGrid(grid);
        SolveGridTiles(grid);

        //PrintGrid(grid);
        return Costs(grid);
    }

    private void SolveGridTiles(Grid grid)
    {
        var hasChange = false;
        do
        {
            hasChange = false;
            foreach (var tile in grid.Tiles.Where(tile => tile.IsEmpty))
            {
                using (new ColorOutputter(ConsoleColor.Blue))
                {
                    //PrintTile(tile);
                }
                var connections = (
                    Top: tile.Up?.ConnectsToBottom ?? false,
                    Down: tile.Down?.ConnectsToTop ?? false,
                    Left: tile.Left?.ConnectsToRight ?? false,
                    Right: tile.Right?.ConnectsToLeft ?? false);

                var nonEmptyConnections = (
                    Top: tile.Up is { ConnectsToBottom: true, IsEmpty: false },
                    Down: tile.Down is { ConnectsToTop: true, IsEmpty: false },
                    Left: tile.Left is { ConnectsToRight: true, IsEmpty: false },
                    Right: tile.Right is { ConnectsToLeft: true, IsEmpty: false });

                switch (connections)
                {
                    case (true, true, false, false):
                        {
                            hasChange = true;
                            tile.Char = '|';
                            break;
                        }
                    case (true, false, true, false):
                        {
                            hasChange = true;
                            tile.Char = 'J';
                            break;
                        }
                    case (true, false, false, true):
                        {
                            hasChange = true;
                            tile.Char = 'L';
                            break;
                        }
                    case (false, true, true, false):
                        {
                            hasChange = true;
                            tile.Char = '7';
                            break;
                        }
                    case (false, true, false, true):
                        {
                            hasChange = true;
                            tile.Char = 'F';
                            break;
                        }
                    case (false, false, true, true):
                        {
                            hasChange = true;
                            tile.Char = '-';
                            break;
                        }
                }

                if (tile.IsEmpty)
                {
                    switch (nonEmptyConnections)
                    {
                        case (true, true, false, false):
                            {
                                hasChange = true;
                                tile.Char = '|';
                                break;
                            }
                        case (true, false, true, false):
                            {
                                hasChange = true;
                                tile.Char = 'J';
                                break;
                            }
                        case (true, false, false, true):
                            {
                                hasChange = true;
                                tile.Char = 'L';
                                break;
                            }
                        case (false, true, true, false):
                            {
                                hasChange = true;
                                tile.Char = '7';
                                break;
                            }
                        case (false, true, false, true):
                            {
                                hasChange = true;
                                tile.Char = 'F';
                                break;
                            }
                        case (false, false, true, true):
                            {
                                hasChange = true;
                                tile.Char = '-';
                                break;
                            }
                    }
                }


                //PrintTile(tile);
            }
        } while (hasChange);
    }

    private void PrintGrid(Grid grid)
    {
        //Console.Clear();
        Console.CursorVisible = false;
        foreach (var tile in grid.Tiles)
        {
            PrintTile(tile);
        }
        Console.CursorVisible = true;
    }

    private void PrintTile(Tile tile)
    {
        if (tile.Col < Console.WindowWidth && tile.Row < Console.WindowHeight)
        {
            Console.CursorLeft = tile.Col;
            Console.CursorTop = tile.Row;
            Console.Write(tile.Char);
        }
    }

    private long Costs(Grid grid)
    {
        //The position factor starts at 1; it goes up by 1 for each tile between this tile and the top edge of the board,
        //and it goes up by 1000 for each tile between this tile and the left edge of the board.
        return grid.Tiles.Sum(tile => CostsPerTile[tile.Char] * (1 + tile.Row + tile.Col * 1000));
    }

    public override long Part2(params string[] input)
    {
        var grid = ParseInput(input);
        SolveGridTiles(grid);

        //grid is now partially solved, start brute forcing...
        var solvedGrid = SolveGridRecurse(grid);

        return Costs(solvedGrid);
    }

    private Grid? SolveGridRecurse(Grid grid)
    {
        //PrintGrid(grid);
        SolveGridTiles(grid);
        //PrintGrid(grid);
        if (!grid.IsValid())
        {
            return null;
        }
        if (grid.IsClosedLoop())
        {
            return grid;
        }
        else
        {
            var tiles = grid.Tiles.Where(tile => tile is { IsEmpty: true, IsBlocker: false }).ToList();

            foreach (var tile in tiles)
            {
                var connections = (
                            Top: tile.Up is { ConnectsToBottom: true, IsBlocker: false },
                            Down: tile.Down is { ConnectsToTop: true, IsBlocker: false },
                            Left: tile.Left is { ConnectsToRight: true, IsBlocker: false },
                            Right: tile.Right is { ConnectsToLeft: true, IsBlocker: false });

                if (connections is { Top: true, Down: true })
                {
                    var cloneGrid = grid.Clone();
                    var cloneTile = cloneGrid.Tiles.First(x => x.Row == tile.Row && x.Col == tile.Col);
                    cloneTile.Char = '|';
                    cloneGrid = SolveGridRecurse(cloneGrid);
                    if (cloneGrid != null)
                    {
                        return cloneGrid;
                    }
                }
                if (connections is { Top: true, Left: true })
                {
                    var cloneGrid = grid.Clone();
                    var cloneTile = cloneGrid.Tiles.First(x => x.Row == tile.Row && x.Col == tile.Col);
                    cloneTile.Char = 'J';
                    cloneGrid = SolveGridRecurse(cloneGrid);
                    if (cloneGrid != null)
                    {
                        return cloneGrid;
                    }
                }
                if (connections is { Top: true, Right: true })
                {
                    var cloneGrid = grid.Clone();
                    var cloneTile = cloneGrid.Tiles.First(x => x.Row == tile.Row && x.Col == tile.Col);
                    cloneTile.Char = 'L';
                    cloneGrid = SolveGridRecurse(cloneGrid);
                    if (cloneGrid != null)
                    {
                        return cloneGrid;
                    }
                }
                if (connections is { Down: true, Left: true })
                {
                    var cloneGrid = grid.Clone();
                    var cloneTile = cloneGrid.Tiles.First(x => x.Row == tile.Row && x.Col == tile.Col);
                    cloneTile.Char = '7';
                    cloneGrid = SolveGridRecurse(cloneGrid);
                    if (cloneGrid != null)
                    {
                        return cloneGrid;
                    }
                }
                if (connections is { Down: true, Right: true })
                {
                    var cloneGrid = grid.Clone();
                    var cloneTile = cloneGrid.Tiles.First(x => x.Row == tile.Row && x.Col == tile.Col);
                    cloneTile.Char = 'F';
                    cloneGrid = SolveGridRecurse(cloneGrid);
                    if (cloneGrid != null)
                    {
                        return cloneGrid;
                    }
                }
                if (connections is { Left: true, Right: true })
                {
                    var cloneGrid = grid.Clone();
                    var cloneTile = cloneGrid.Tiles.First(x => x.Row == tile.Row && x.Col == tile.Col);
                    cloneTile.Char = '-';
                    cloneGrid = SolveGridRecurse(cloneGrid);
                    if (cloneGrid != null)
                    {
                        return cloneGrid;
                    }
                }
            }
        }


        return null;
    }

    private Grid ParseInput(params string[] input)
    {
        var grid = new Grid();
        var row = 0;

        foreach (var line in input)
        {
            var col = 0;
            foreach (var c in line)
            {
                var tile = Tile.Parse(c);
                tile.Col = col;
                tile.Row = row;
                grid.Tiles.Add(tile);

                tile.Up = grid.Tiles.FirstOrDefault(t => t.Col == col && t.Row == row - 1);
                tile.Up?.Down = tile;
                tile.Down = grid.Tiles.FirstOrDefault(t => t.Col == col && t.Row == row + 1);
                tile.Down?.Up = tile;
                tile.Left = grid.Tiles.FirstOrDefault(t => t.Col == col - 1 && t.Row == row);
                tile.Left?.Right = tile;
                tile.Right = grid.Tiles.FirstOrDefault(t => t.Col == col + 1 && t.Row == row);
                tile.Right?.Left = tile;

                col++;
            }

            row++;
        }

        grid.Rows = row + 1;
        grid.Cols = grid.Tiles.Max(x => x.Col) + 1;
        return grid;
    }

    class Grid()
    {
        public int Rows { get; set; }
        public int Cols { get; set; }
        public List<Tile> Tiles { get; set; } = new();

        public bool IsClosedLoop()
        {
            //test that all non-empty, non-blocking tiles connect.
            var startOfLoop = Tiles.FirstOrDefault(x => !x.IsEmpty && !x.IsBlocker);
            if (startOfLoop == null)
            {
                return false;
            }

            List<Tile> frontier = [startOfLoop!];

            var nextfrontier = new List<Tile>();
            var visited = new List<Tile>();
            do
            {
                visited.AddRange(frontier);
                nextfrontier = new List<Tile>();
                foreach (var tile in frontier)
                {
                    if (tile is { IsEmpty: false, ConnectsToTop: true, Up: { IsEmpty: false, ConnectsToBottom: true } })
                    {
                        nextfrontier.Add(tile.Up);
                    }
                    if (tile is { IsEmpty: false, ConnectsToBottom: true, Down: { IsEmpty: false, ConnectsToTop: true } })
                    {
                        nextfrontier.Add(tile.Down);
                    }
                    if (tile is { IsEmpty: false, ConnectsToLeft: true, Left: { IsEmpty: false, ConnectsToRight: true } })
                    {
                        nextfrontier.Add(tile.Left);
                    }
                    if (tile is { IsEmpty: false, ConnectsToRight: true, Right: { IsEmpty: false, ConnectsToLeft: true } })
                    {
                        nextfrontier.Add(tile.Right);
                    }
                }

                nextfrontier = nextfrontier.Except(visited).ToList();
                frontier = nextfrontier;
            } while (frontier.Any());

            return visited.Count == Tiles.Count(x => x is { IsBlocker: false });
        }

        public bool IsValid()
        {
            var current = Tiles.FirstOrDefault(x => !x.IsEmpty && !x.IsBlocker);
            if (current == null)
            {
                return false;
            }
            var visited = new List<Tile>();
            var startDirection = current.ConnectsToBottom ? Direction.Up
                : current.ConnectsToLeft ? Direction.Right
                : current.ConnectsToTop ? Direction.Down
                : current.ConnectsToRight ? Direction.Left
                : Direction.NULL;

            if (startDirection == Direction.NULL)
            {
                return false;
            }

            // if it ends in null, it is ok.
            // if it ends within the set, only ok if that set is the only loop
            while (current != null)
            {
                //using (new ColorOutputter(ConsoleColor.Cyan))
                //{
                //    current.Print();
                //}
                visited.Add(current);
                (var next, startDirection) = current.NextInChain(startDirection);
                if (next == null)
                {
                    return true;
                }
                if (visited.Contains(next))
                {
                    return visited.Count == Tiles.Count(x => !x.IsBlocker);
                }
                current = next;
            }

            return true;
        }

        public Grid Clone()
        {
            var grid = new Grid()
            {
                Tiles = Tiles.Select(t => new Tile()
                {
                    Row = t.Row,
                    ConnectsToBottom = t.ConnectsToBottom,
                    Col = t.Col,
                    ConnectsToLeft = t.ConnectsToLeft,
                    ConnectsToTop = t.ConnectsToTop,
                    ConnectsToRight = t.ConnectsToRight,
                    Char = t.Char,
                    IsBlocker = t.IsBlocker,
                    IsEmpty = t.IsEmpty,
                    Cost = t.Cost
                }).ToList(),
                Cols = Cols,
                Rows = Rows
            };
            foreach (var tile in grid.Tiles)
            {
                tile.Up = grid.Tiles.FirstOrDefault(t => t.Col == tile.Col && t.Row == tile.Row - 1);
                tile.Down = grid.Tiles.FirstOrDefault(t => t.Col == tile.Col && t.Row == tile.Row + 1);
                tile.Left = grid.Tiles.FirstOrDefault(t => t.Col == tile.Col - 1 && t.Row == tile.Row);
                tile.Right = grid.Tiles.FirstOrDefault(t => t.Col == tile.Col + 1 && t.Row == tile.Row);
            }

            return grid;
        }
    }

    private static Dictionary<char, long> CostsPerTile = new()
    {
        { '|', 2 },
        { '-', 3 },
        { 'F', 5 },
        { '7', 7 },
        { 'L', 11 },
        { 'J', 13 },
        { '.', 0 },
        { '#', 0 },
    };


    enum Direction
    {
        Up, Right, Down, Left, NULL
    }

    class Tile()
    {
        public void Print()
        {
            if (Col < Console.WindowWidth && Row < Console.WindowHeight)
            {
                Console.CursorLeft = Col;
                Console.CursorTop = Row;
                Console.Write(Char);
            }
        }
        public Tile? Up { get; set; }
        public Tile? Down { get; set; }
        public Tile? Left { get; set; }
        public Tile? Right { get; set; }

        public (Tile?, Direction) NextInChain(Direction prevDirection)
        {
            switch (prevDirection)
            {
                case Direction.Up:
                    {
                        if (ConnectsToTop && Up is { ConnectsToBottom: true, IsEmpty: false }) { return (Up, Direction.Up); }
                        if (ConnectsToRight && Right is { ConnectsToLeft: true, IsEmpty: false }) { return (Right, Direction.Right); }
                        if (ConnectsToLeft && Left is { ConnectsToRight: true, IsEmpty: false }) { return (Left, Direction.Left); }
                        break;
                    }
                case Direction.Right:
                    {
                        if (ConnectsToTop && Up is { ConnectsToBottom: true, IsEmpty: false }) { return (Up, Direction.Up); }
                        if (ConnectsToRight && Right is { ConnectsToLeft: true, IsEmpty: false }) { return (Right, Direction.Right); }
                        if (ConnectsToBottom && Down is { ConnectsToTop: true, IsEmpty: false }) { return (Down, Direction.Down); }
                        break;
                    }
                case Direction.Down:
                    {
                        if (ConnectsToBottom && Down is { ConnectsToTop: true, IsEmpty: false }) { return (Down, Direction.Down); }
                        if (ConnectsToRight && Right is { ConnectsToLeft: true, IsEmpty: false }) { return (Right, Direction.Right); }
                        if (ConnectsToLeft && Left is { ConnectsToRight: true, IsEmpty: false }) { return (Left, Direction.Left); }
                        break;
                    }
                case Direction.Left:
                    {
                        if (ConnectsToTop && Up is { ConnectsToBottom: true, IsEmpty: false }) { return (Up, Direction.Up); }
                        if (ConnectsToBottom && Down is { ConnectsToTop: true, IsEmpty: false }) { return (Down, Direction.Down); }
                        if (ConnectsToLeft && Left is { ConnectsToRight: true, IsEmpty: false }) { return (Left, Direction.Left); }
                        break;
                    }
            }

            return (null, Direction.NULL);
        }

        public bool ConnectsToTop { get; set; }
        public bool ConnectsToBottom { get; set; }
        public bool ConnectsToLeft { get; set; }
        public bool ConnectsToRight { get; set; }

        public int Row { get; set; }
        public int Col { get; set; }

        public bool IsBlocker { get; set; }
        public bool IsEmpty { get; set; }
        public long Cost { get; set; }

        private char c;

        public char Char
        {
            get => c;
            set
            {
                c = value;
                Cost = CostsPerTile[c];
                ConnectsToBottom = c is '|' or '.' or 'F' or '7';
                ConnectsToTop = c is '|' or '.' or 'J' or 'L';
                ConnectsToLeft = c is '-' or '.' or 'J' or '7';
                ConnectsToRight = c is '-' or '.' or 'F' or 'L';
                IsBlocker = c == '#';
                IsEmpty = c == '.';
            }
        }

        public static Tile Parse(char c)
        {
            return new Tile()
            {
                Char = c,
            };
        }
    }
}