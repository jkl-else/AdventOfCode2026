namespace AdventOfCode2026.Calendar.D02;

public sealed class Part2 : Part // 5443
{
    public override async Task<object> GetResultAsync(string inputPath)
    {
        var values = await ReadFileTextAsync(inputPath);
        const string pattern = "roygbv";

        var rearranged = values
            .GroupBy(x => x)
            .Select(x => new { Group = x, Index = pattern.IndexOf(x.Key) })
            .OrderByDescending(x => x.Index == 0)
            .ThenByDescending(x => x.Index)
            .SelectMany(x => x.Group);

        int distance = 0;
        int currentIndex = 0;
        foreach (var v in rearranged)
        {
            int dest = pattern.IndexOf(v);
            int diff = dest - currentIndex;

            distance += diff > 0 ? diff : diff + pattern.Length;
            currentIndex = dest;
        }
        return distance;
    }
}
