using System.Text;

namespace AdventOfCode2026.Calendar.D04;

public sealed class Part1 : Part
{
    public override async Task<object> GetResultAsync(string inputPath)
    {
        var lines = await ReadFileLinesAsync(inputPath);
        return lines.Sum(input => FindShortestPattern(input, allowPartialRepeat: true).Length);
    }

    private string? ResolvePattern(ReadOnlySpan<char> input, int patternLength)
    {
        var pattern = new char?[patternLength];

        for (var i = 0; i < input.Length; i++)
        {
            var character = input[i];
            var position = i % patternLength;

            if (character == '?') continue;

            if (pattern[position] is null)
                pattern[position] = character;
            else if (pattern[position] != character)
                return null;
        }

        return new string(pattern
            .Select(c => c ?? '#')
            .ToArray());
    }

    private string FindShortestPattern(ReadOnlySpan<char> input, bool allowPartialRepeat)
    {
        for (var length = 1; length <= input.Length; length++)
        {
            if (!allowPartialRepeat && input.Length % length != 0) continue;

            var pattern = ResolvePattern(input, length);
            if (pattern is not null) return pattern;
        }

        return string.Empty;
    }
}
