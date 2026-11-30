namespace AdventOfCode2026;

public abstract class Part
{
    public abstract Task<object> GetResultAsync(string inputPath);

    protected static Task<string[]> ReadFileLinesAsync(string inputPath) =>
        File.ReadAllLinesAsync(inputPath);

    protected static Task<string> ReadFileTextAsync(string inputPath) =>
        File.ReadAllTextAsync(inputPath);
}
