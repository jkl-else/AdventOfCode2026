namespace AdventOfCode2026.Calendar.D03;

public sealed class Part1 : Part // 290
{
    public override async Task<object> GetResultAsync(string inputPath)
    {
        var lines = await ReadFileLinesAsync(inputPath);
        var map = lines
            .SelectMany((line, y) => line.Select((c, x) => (Value: c, X: x, Y: y)))
            .Where(p => p.Value == '#')
            .Select(p => (p.X, p.Y))
            .ToHashSet();

        return map
            .GroupBy(p => p.Y)
            .SelectMany(row => row.SelectMany(left => row.Where(right => right.X > left.X).Select(right => (left, right))))
            .Select(p => (Left: p.left.X, Right: p.right.X, Bottom: p.left.Y + p.right.X - p.left.X))
            .Count(p => map.Contains((p.Left, p.Bottom)) && map.Contains((p.Right, p.Bottom)));

        //var maxSquareSize = Math.Min(lines[0].Length, lines.Length);
        //var result = 0;
        //for (int i = 0; i < maxSquareSize; i++)
        //{
        //    foreach (var point in map)
        //    {
        //       var matchX = map.FirstOrDefault(x => x.Y == point.Y && x.X == point.X + i + 1);
        //       if (matchX is null) continue;
        //       var matchYs = map.Count(x => (x.X == point.X || x.X == matchX.X) && x.Y == point.Y + i + 1);
        //       if (matchYs != 2) continue;
        //       result++;
        //    }
        //}

        //return result;
    }
}
