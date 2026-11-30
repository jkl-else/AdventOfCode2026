# Advent of Code 2026

This C# starter needs the **.NET 10 SDK** and PowerShell for day scaffolding. Open `AdventOfCode2026.slnx` in your IDE, or run these commands from the repository root:

```powershell
dotnet build AdventOfCode2026.slnx
dotnet run
dotnet run -- --day 1 --part 2 --input sample
dotnet run -- --input personal
dotnet run -- --help
```

By default, the runner picks the highest compiled day and runs its available parts in order, first with sample input and then with personal input. Use `--day` (1-25), `--part` (1 or 2), and `--input` (`sample`, `personal`, or `both`) independently to narrow the run.

## Starting a day

1. For Day 01, use the included stubs. For another day, run `.\New-Day.ps1 -Day 2` with the desired day number. The script creates the day under its own repository and refuses to overwrite an existing folder.
2. Put the sample in `Calendar\Dxx\Test.txt` and your personal puzzle input in `Calendar\Dxx\Input.txt` (create it for Day 01). Git ignores each day's `Input.txt` but not `Test.txt`.
3. Implement `GetResultAsync(string inputPath)` in `Calendar.Dxx.Part1` and `Calendar.Dxx.Part2`. Each class derives from `Calendar.Part` and lives in its own file. Call `await ReadFileLinesAsync(inputPath)` or `await ReadFileTextAsync(inputPath)`, then return the answer as a number, string, or another printable value.

The build copies both input filenames when present. The runner resolves them relative to its compiled application, not the current directory. Build again after changing input files rather than running an older build with `--no-build`.

The runner prints the result and elapsed time for each completed run. Missing inputs, empty inputs, and unimplemented parts are reported as skips. Invalid arguments or unavailable selections exit with code `2`; unexpected errors exit with code `1`.
