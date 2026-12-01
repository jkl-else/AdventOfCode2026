param(
    [Parameter(Mandatory)]
    [ValidatePattern('^(?:0?[1-9]|1[0-9]|2[0-5])\z')]
    [string]$Day
)

$ErrorActionPreference = 'Stop'
$dayName = 'D{0:00}' -f [int]$Day
$dayPath = Join-Path (Join-Path $PSScriptRoot 'Calendar') $dayName

if (Test-Path -LiteralPath $dayPath) {
    throw "Cannot create $dayName because '$dayPath' already exists."
}

New-Item -ItemType Directory -Path $dayPath | Out-Null

foreach ($partNumber in 1, 2) {
    $partName = "Part$partNumber"
    $source = @"
namespace AdventOfCode2026.Calendar.$dayName;

public sealed class $partName : Part
{
    public override async Task<object> GetResultAsync(string inputPath)
    {
        throw new NotImplementedException();
    }
}
"@
    [IO.File]::WriteAllText((Join-Path $dayPath "$partName.cs"), $source + [Environment]::NewLine)
}

New-Item -ItemType File -Path (Join-Path $dayPath 'Test.txt'), (Join-Path $dayPath 'Input.txt') | Out-Null
Write-Output "Created Calendar\$dayName."
