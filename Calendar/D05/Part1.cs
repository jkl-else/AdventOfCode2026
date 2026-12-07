using System.Text.RegularExpressions;

namespace AdventOfCode2026.Calendar.D05;

public sealed class Part1 : Part // 17893
{
    public override async Task<object> GetResultAsync(string inputPath)
    {
        var lines = await ReadFileLinesAsync(inputPath);
        var buttonsSchema = lines[0].Split(" ");
        var buttons = GetButtons(buttonsSchema).ToList();
        var combinations = GetCombinations([.. buttons.Select((_, i) => i)]).ToList();
        var result = combinations.Select(comb => comb.Aggregate(0, (current, c) => buttons[c].Invoke(current))).ToList();

        return result.Distinct()
            .Sum();

        IEnumerable<List<int>> GetCombinations(List<int> list)
        {
            foreach (var first in list)
            {
                yield return [first];
                foreach (var second in list)
                {
                    yield return [first, second];
                    foreach (var third in list)
                        yield return [first, second, third];
                }
            }
        }
        IEnumerable<Func<int, int>> GetButtons(IEnumerable<string> values)
        {
            var operands = new Dictionary<int, Regex>
            {
                { 0, new Regex(@"\[(?<value>\d)\]") },
                { 1, new Regex(@"\[\*(?<value>\d)\]") },
                { 2, new Regex(@"\[/(?<value>\d)\]") },
                { 3, new Regex(@"\[(?<value1>\d)->(?<value2>\d)\]") },
                { 4, new Regex(@"\[oct\]") },
                { 5, new Regex(@"\[bksp\]") }
            };

            foreach (var v in values)
            {
                var op = operands.First(x => x.Value.IsMatch(v));
                switch (op.Key)
                {
                    case 0:
                        yield return r => int.Parse($"{r}{op.Value.Match(v).Groups["value"].Value}");
                        break;
                    case 1:
                        yield return r => r == 0 ? 0 : r * int.Parse(op.Value.Match(v).Groups["value"].Value);
                        break;
                    case 2:
                        yield return r => r == 0 ? 0 : r / int.Parse(op.Value.Match(v).Groups["value"].Value);
                        break;
                    case 3:
                        yield return r => int.Parse(r.ToString().Replace(op.Value.Match(v).Groups["value1"].Value, op.Value.Match(v).Groups["value2"].Value));
                        break;
                    case 4:
                        yield return r => int.Parse(Convert.ToString(r, 8));
                        break;
                    case 5:
                        yield return r => r.ToString().Length == 1 ? 0 : int.Parse(r.ToString()[..(r.ToString().Length - 1)]);
                        break;
                }
            }
        }
    }
}
