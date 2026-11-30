using System.Diagnostics;
using System.Globalization;
using AdventOfCode2026;

const string usage = "Usage: dotnet run -- [--day 1-25] [--part 1|2] [--input sample|personal|both]";

if (args is ["--help"])
{
    Console.WriteLine(usage);
    return 0;
}

(int? Day, int? Part, string Input) options;
try
{
    options = ParseArguments(args);
}
catch (ArgumentException ex)
{
    Console.Error.WriteLine($"{ex.Message}{Environment.NewLine}{usage}");
    return 2;
}

var available = DiscoverParts();
if (available.Count == 0)
{
    Console.Error.WriteLine("No compiled puzzle parts found.");
    return 2;
}

var day = options.Day ?? available.Keys.Max(key => key.Day);
var parts = available
    .Where(pair => pair.Key.Day == day && (options.Part is null || pair.Key.Part == options.Part))
    .OrderBy(pair => pair.Key.Part)
    .ToArray();
if (parts.Length == 0)
{
    Console.Error.WriteLine(options.Part is int partNumber
        ? $"No compiled part {partNumber} found for day {day:00}."
        : $"No compiled parts found for day {day:00}.");
    return 2;
}

var inputs = new[] { (Mode: "sample", Name: "Test.txt"), (Mode: "personal", Name: "Input.txt") };
var exitCode = 0;
foreach (var input in inputs)
{
    if (options.Input != "both" && options.Input != input.Mode)
        continue;

    var inputPath = Path.Combine(AppContext.BaseDirectory, "Calendar", $"D{day:00}", input.Name);
    foreach (var part in parts)
    {
        var label = $"Day {day:00} part {part.Key.Part} ({input.Mode})";
        if (!await RunPartAsync(part.Value, inputPath, input.Name, label))
            exitCode = 1;
    }
}

return exitCode;

static (int? Day, int? Part, string Input) ParseArguments(string[] arguments)
{
    int? day = null;
    int? part = null;
    string? input = null;

    for (var index = 0; index < arguments.Length; index += 2)
    {
        var option = arguments[index];
        if (option is not ("--day" or "--part" or "--input"))
            throw new ArgumentException($"Unknown argument: {option}.");
        if (index + 1 == arguments.Length)
            throw new ArgumentException($"Missing value for {option}.");

        var value = arguments[index + 1];
        switch (option)
        {
            case "--day" when day is null:
                day = ParseNumber(option, value, 25);
                break;
            case "--part" when part is null:
                part = ParseNumber(option, value, 2);
                break;
            case "--input" when input is null:
                input = value is "sample" or "personal" or "both"
                    ? value
                    : throw new ArgumentException("--input must be sample, personal, or both.");
                break;
            default:
                throw new ArgumentException($"Repeated argument: {option}.");
        }
    }

    return (day, part, input ?? "both");
}

static int ParseNumber(string option, string value, int maximum)
{
    if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var number)
        || number < 1 || number > maximum)
        throw new ArgumentException($"{option} must be an integer from 1 to {maximum}.");

    return number;
}

static Dictionary<(int Day, int Part), Type> DiscoverParts()
{
    var parts = new Dictionary<(int, int), Type>();
    var assembly = typeof(Part).Assembly;
    for (var day = 1; day <= 25; day++)
    {
        for (var part = 1; part <= 2; part++)
        {
            var type = assembly.GetType($"AdventOfCode2026.Calendar.D{day:00}.Part{part}");
            if (type is { IsAbstract: false } && typeof(Part).IsAssignableFrom(type))
                parts.Add((day, part), type);
        }
    }

    return parts;
}

static async Task<bool> RunPartAsync(Type partType, string inputPath, string inputName, string label)
{
    try
    {
        try
        {
            if (new FileInfo(inputPath).Length == 0)
            {
                Console.WriteLine($"{label}: skipped, {inputName} is empty.");
                return true;
            }
        }
        catch (IOException ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            Console.WriteLine($"{label}: skipped, {inputName} is missing.");
            return true;
        }

        var part = Activator.CreateInstance(partType) as Part
            ?? throw new InvalidOperationException($"Could not create {partType.FullName}.");
        var timer = Stopwatch.StartNew();
        object result;
        try
        {
            result = await part.GetResultAsync(inputPath);
        }
        catch (NotImplementedException)
        {
            Console.WriteLine($"{label}: skipped, not implemented.");
            return true;
        }

        timer.Stop();
        Console.WriteLine($"{label}: {result} ({timer.Elapsed.TotalMilliseconds:0.###} ms)");
        return true;
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"{label}: unexpected error: {ex}");
        return false;
    }
}
