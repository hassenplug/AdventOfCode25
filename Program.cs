using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;

// Advent of Code runner: finds DayNN classes implementing IDaySolver and runs them

var inputsDir = Path.Combine(Directory.GetCurrentDirectory(), "Inputs");
Directory.CreateDirectory(inputsDir);

var asm = Assembly.GetExecutingAssembly();

var solverTypes = asm.GetTypes()
    .Where(t => typeof(IDaySolver).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract && t.Name.StartsWith("Day") && t.Name.Length == 5)
    .OrderBy(t => t.Name)
    .ToList();

if (!solverTypes.Any())
{
    Console.WriteLine("No DayNN solvers found. Add classes named Day01..Day12 that implement IDaySolver in the Solvers folder.");
    return;
}

foreach (var type in solverTypes)
{
    var dayStr = type.Name.Substring(3, 2);
    if (!int.TryParse(dayStr, out var day)) continue;

    Console.WriteLine(new string('=', 60));
    Console.WriteLine($"Running {type.Name}");

    var solver = (IDaySolver?)Activator.CreateInstance(type);
    if (solver == null)
    {
        Console.WriteLine("  Could not create solver instance.");
        continue;
    }

    var samplePath = Path.Combine(inputsDir, $"day{day:D2}_sample.txt");
    var realPath = Path.Combine(inputsDir, $"day{day:D2}.txt");

    if (File.Exists(samplePath))
    {
        Console.WriteLine("  Sample:");
        try
        {
            var sampleLines = File.ReadAllLines(samplePath);
            var s1 = solver.SolvePart1(sampleLines);
            var s2 = solver.SolvePart2(sampleLines);
            Console.WriteLine($"    Part1: {s1}");
            Console.WriteLine($"    Part2: {s2}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"    Error running sample: {ex.Message}");
        }
    }
    else
    {
        Console.WriteLine("  Sample: (none)");
    }

    if (File.Exists(realPath))
    {
        Console.WriteLine("  Input:");
        try
        {
            var realLines = File.ReadAllLines(realPath);
            var sw = Stopwatch.StartNew();
            var r1 = solver.SolvePart1(realLines);
            var r2 = solver.SolvePart2(realLines);
            sw.Stop();
            Console.WriteLine($"    Part1: {r1}");
            Console.WriteLine($"    Part2: {r2}");
            Console.WriteLine($"    Time: {sw.ElapsedMilliseconds} ms");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"    Error running input: {ex.Message}");
        }
    }
    else
    {
        Console.WriteLine("  Input: (none)");
    }
}
