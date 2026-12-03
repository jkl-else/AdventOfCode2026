namespace AdventOfCode2026.Calendar.D03;

public sealed class Part2 : Part // 1115
{
    public override async Task<object> GetResultAsync(string inputPath)
    {
        var lines = await ReadFileLinesAsync(inputPath);
        var map = lines
            .SelectMany((line, y) => line.Select((c, x) => (Value: c, X: x, Y: y)))
            .Where(p => p.Value == '#')
            .Select(p => (p.X, p.Y))
            .ToHashSet();

        //return map.Sum(point => map.Count(right =>
        //{
        //    var dx = right.X - point.X;
        //    var dy = right.Y - point.Y;

        //    return dx > 0 && dy >= 0
        //                  && map.Contains((right.X - dy, right.Y + dx))
        //                  && map.Contains((point.X - dy, point.Y + dx));
        //}));

        var result = 0;
        foreach (var point in map)
        {
            var matchX = map.Select(x => new
            {
                xDiff = x.X - point.X,
                yDiff = x.Y - point.Y,
                Point = x
            }).Where(x => x.xDiff > 0 && x.yDiff >= 0);
            foreach (var mx in matchX)
            {
                var matchY = map.Select(x => new
                {
                    xDiff = x.X - mx.Point.X,
                    yDiff = x.Y - mx.Point.Y,
                    Point = x
                }).Where(x => x.xDiff == -mx.yDiff && x.yDiff == mx.xDiff);
                foreach (var my in matchY)
                {
                    if (!map.Any(x => x.X == point.X + (my.Point.X - mx.Point.X) && x.Y == point.Y + my.yDiff)) continue;
                    result++;
                }
            }
        }

        return result;
    }
}
