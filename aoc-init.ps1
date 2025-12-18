<#
  aoc-init.ps1
  Usage: .\aoc-init.ps1 -Day 3 [-Force]

  Scaffolds Inputs/dayNN.txt, Inputs/dayNN_sample.txt,
  Solvers/DayNN.cs, Prompts/dayNN.md and sets a git alias `aoc-init`.
#>

param(
    [Parameter(Mandatory=$true)] [int] $Day,
    [switch] $Force
)

if ($Day -lt 1 -or $Day -gt 25) { Write-Error "Day must be between 1 and 25"; exit 1 }

$day2 = $Day.ToString("00")
$root = $PSScriptRoot

if (-not $root) { $root = Get-Location }

$inputsDir = Join-Path $root "Inputs"
$solversDir = Join-Path $root "Solvers"
$promptsDir = Join-Path $root "Prompts"

New-Item -ItemType Directory -Force -Path $inputsDir | Out-Null
New-Item -ItemType Directory -Force -Path $solversDir | Out-Null
New-Item -ItemType Directory -Force -Path $promptsDir | Out-Null

$sampleFile = Join-Path $inputsDir "day${day2}_sample.txt"
$realFile = Join-Path $inputsDir "day${day2}.txt"
$solverFile = Join-Path $solversDir "Day${day2}.cs"
$promptFile = Join-Path $promptsDir "day${day2}.md"

function Write-IfNotExists($path, $content) {
    if (Test-Path $path -PathType Leaf) {
        if ($Force) { Set-Content -Path $path -Value $content -Force; Write-Host "Overwritten: $path" }
        else { Write-Host "Exists: $path" }
    }
    else {
        Set-Content -Path $path -Value $content -Force
        Write-Host "Created: $path"
    }
}

Write-IfNotExists $sampleFile "# sample input for day $day2`n"
Write-IfNotExists $realFile "# real input for day $day2`n"

$solverTemplate = @"
using System;
using System.Linq;

namespace AdventOfCode.Solvers
{
    // Day${day2} solver boilerplate. Implement the logic and return a single string.
    public class Day${day2} : AdventOfCode.IDaySolver
    {
        public string SolvePart1(string[] input)
        {
            // TODO: implement Part 1
            return "";
        }

        public string SolvePart2(string[] input)
        {
            // TODO: implement Part 2
            return "";
        }
    }
}
"@

Write-IfNotExists $solverFile $solverTemplate

$promptTemplate = @"# Day ${day2}

Paste the puzzle description here. When you edit a solver in /Solvers/Day${day2}.cs, reference this file for the problem statement and examples.
"@

Write-IfNotExists $promptFile $promptTemplate

# Set a local git alias for convenience
try {
    git -C $root config alias.aoc-init "!powershell ./aoc-init.ps1"
    Write-Host "Set git alias 'aoc-init' for this repository. Use: git aoc-init -d <DayNumber>"
}
catch {
    Write-Host "Warning: could not set git alias (git may not be available in PATH)."
}
