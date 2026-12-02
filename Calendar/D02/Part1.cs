namespace AdventOfCode2026.Calendar.D02;

public sealed class Part1 : Part // 3228
{
    public override async Task<object> GetResultAsync(string inputPath)
    {
        var values = await ReadFileTextAsync(inputPath);
        const string pattern = "roygbv";

        var distance = 0;
        var currentIndex = 0;
        foreach (var v in values)
        {
            var dest = pattern.IndexOf(v);
            var diff = dest - currentIndex;

            distance += diff > 0 ? diff : diff + pattern.Length;
            currentIndex = dest;
        }

        return distance;
    }
}
