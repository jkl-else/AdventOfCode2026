using System.Text.RegularExpressions;

namespace AdventOfCode2026.Calendar.D05;

public sealed class Part2 : Part
{
    public override async Task<object> GetResultAsync(string inputPath)
    {
        var lines = await ReadFileLinesAsync(inputPath);
        var buttonsSchema = lines[0].Split(" ");
        var buttons = GetButtons(buttonsSchema).ToList();
        var result = new HashSet<int>();

        var visited = new HashSet<int> { 0 };
        var pending = new Queue<int>();
        pending.Enqueue(0);

        while (pending.TryDequeue(out int value))
        {
            foreach (var button in buttons)
            {
                int newValue = button(value);
                if (newValue is < 0 or > 9999)
                    continue;

                result.Add(newValue);

                if (visited.Add(newValue))
                    pending.Enqueue(newValue);
            }
        }

        return result.Distinct().Sum();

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
