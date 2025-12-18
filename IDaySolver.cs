namespace AdventOfCode;

/// <summary>
/// Implement this interface for each day's solver class (Day01..Day12).
/// Both methods receive the input as a string[] (lines) and must return a single string.
/// </summary>
public interface IDaySolver
{
    string SolvePart1(string[] input);
    string SolvePart2(string[] input);
}
