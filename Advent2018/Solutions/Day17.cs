using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Advent2018.Solutions
{
    class Day17
    {
        public int Part1(string[] input) => CountWater(input, c => c is '|' or '~');

        public int Part2(string[] input) => CountWater(input, c => c is '~');

        private static int CountWater(string[] input, Func<char, bool> isCounted)
        {
            var ground = Ground.Parse(input);
            ground.Simulate();
            return ground.Count(isCounted);
        }

        // A vertical slice of the ground: the cells plus the bounds needed to interpret them.
        private sealed class Ground
        {
            private const int SpringX = 500;

            private static readonly Regex VeinPattern = new(@"^([xy])=(\d+), [xy]=(\d+)\.\.(\d+)$");

            private readonly char[,] _cells; // indexed [y, x - _offsetX]
            private readonly int _minY;      // first row that counts towards the answer
            private readonly int _maxY;      // water below this falls off the scan
            private readonly int _offsetX;   // array x = real x - _offsetX

            private Ground(HashSet<(int x, int y)> clay)
            {
                var minX = clay.Min(c => c.x);
                var maxX = clay.Max(c => c.x);
                _minY = clay.Min(c => c.y);
                _maxY = clay.Max(c => c.y);
                _offsetX = minX - 1; // one column of margin on the left for overflow

                // Rows 0..maxY so the array y index == real y (spring lives at y=0).
                // Width: minX..maxX plus one margin column each side.
                _cells = new char[_maxY + 1, maxX - minX + 3];
                foreach (var (y, x) in AllCells())
                {
                    _cells[y, x] = clay.Contains((x + _offsetX, y)) ? '#' : '.';
                }

                _cells[0, SpringX - _offsetX] = '+';
            }

            public static Ground Parse(string[] input) =>
                new(input.SelectMany(ParseVein).ToHashSet());

            // "x=495, y=2..7" or "y=7, x=495..501" -> every clay cell in that run.
            private static IEnumerable<(int x, int y)> ParseVein(string line)
            {
                var match = VeinPattern.Match(line);
                var isVertical = match.Groups[1].Value == "x";
                var fixedValue = int.Parse(match.Groups[2].Value);
                var from = int.Parse(match.Groups[3].Value);
                var to = int.Parse(match.Groups[4].Value);

                return Enumerable.Range(from, to - from + 1)
                    .Select(v => isVertical ? (fixedValue, v) : (v, fixedValue));
            }

            public void Simulate() => Fall(SpringX - _offsetX, 1);

            // Only rows within the scan's y range count - not the stream above the first clay.
            public int Count(Func<char, bool> isCounted) =>
                AllCells().Count(c => c.y >= _minY && isCounted(_cells[c.y, c.x]));

            private IEnumerable<(int y, int x)> AllCells() =>
                from y in Enumerable.Range(0, _cells.GetLength(0))
                from x in Enumerable.Range(0, _cells.GetLength(1))
                select (y, x);

            // Water falls straight down from (x, y) until something stops it.
            private void Fall(int x, int y)
            {
                while (y <= _maxY && _cells[y, x] == '.')
                {
                    _cells[y, x] = '|';
                    y++;
                }

                // y now points at whatever stopped the fall.
                if (y > _maxY)
                {
                    return; // ran off the bottom of the scan
                }

                if (_cells[y, x] == '|')
                {
                    return; // joined an existing stream - it's already been handled
                }

                // Hit a floor (# or ~): spread along the row we were last in.
                Spread(x, y - 1);
            }

            // Water spreads sideways along row y from x, then either settles or overflows.
            private void Spread(int x, int y)
            {
                // Scan each way until we either hit a wall (stop before it)
                // or run out of floor beneath us (stop on the drop cell).
                var (left, hasLeftWall) = Scan(x, y, -1);
                var (right, hasRightWall) = Scan(x, y, +1);

                var settles = hasLeftWall && hasRightWall;
                for (int i = left; i <= right; i++)
                {
                    _cells[y, i] = settles ? '~' : '|';
                }

                if (settles)
                {
                    // Row is full - the level rises.
                    Spread(x, y - 1);
                    return;
                }

                // left/right are the drop cells themselves (already marked |),
                // so the new stream starts one row below them.
                if (!hasLeftWall)
                {
                    Fall(left, y + 1);
                }
                if (!hasRightWall)
                {
                    Fall(right, y + 1);
                }
            }

            // Walks along row y from x in direction dx (-1 left, +1 right).
            // Returns the last cell water reaches, and whether it stopped because of a wall.
            private (int pos, bool hitWall) Scan(int x, int y, int dx)
            {
                while (true)
                {
                    if (!IsFloor(_cells[y + 1, x]))
                    {
                        return (x, false); // nothing underneath: water drops from here
                    }

                    if (_cells[y, x + dx] == '#')
                    {
                        return (x, true); // wall next to us: water is held in
                    }

                    x += dx;
                }
            }

            private static bool IsFloor(char c) => c is '#' or '~';
        }
    }
}
