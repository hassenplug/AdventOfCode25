using System.Linq;

namespace AdventOfCode.Solvers;

// Example Day01 solver. Replace logic with puzzle-specific code.
public class Day01 : AdventOfCode.IDaySolver
{
    // Part1: sum of integer lines (ignores non-integers)
    public string SolvePart1(string[] input)
    {
        var sum = input
            .Select(l => l.Trim())
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .Select(l => { bool ok = int.TryParse(l, out var v); return (ok, v); })
            .Where(x => x.ok)
            .Sum(x => x.v);

        return sum.ToString();
    }

    // Part2: number of non-empty lines
    public string SolvePart2(string[] input)
    {
        var count = input.Count(l => !string.IsNullOrWhiteSpace(l));
        return count.ToString();
    }
}
