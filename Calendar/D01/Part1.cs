namespace AdventOfCode2026.Calendar.D01;

public sealed class Part1 : Part
{
    public override async Task<object> GetResultAsync(string inputPath)
    {
        return (await ReadFileLinesAsync(inputPath))
            .Select(int.Parse)
            .GroupBy(x => x)
            .OrderByDescending(x => x.Count())
            .Take(3)
            .Aggregate(1, (a, b) => a * b.Key);
    }
}
