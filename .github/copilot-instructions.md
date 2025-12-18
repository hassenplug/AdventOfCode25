When editing or generating solver code under `/Solvers`, reference the corresponding prompt in `/Prompts/dayNN.md`.

- **Interface**: All solver classes must implement `IDaySolver` with `string SolvePart1(string[] input)` and `string SolvePart2(string[] input)`.
- **File naming**: Solver classes use `DayNN.cs` (zero-padded two-digit day). Input files live in `Inputs/dayNN.txt` and samples in `Inputs/dayNN_sample.txt`.
- **Behavior**: Solutions must return a single string (no extra logging). Use `LINQ` idioms where it simplifies code and keeps performance reasonable.
- **Efficiency**: Avoid O(N^2) algorithms for large inputs; prefer streaming and single-pass solutions when possible.
- **Context**: For `DayNN.cs`, open `/Prompts/dayNN.md` for the puzzle description and examples; keep solutions aligned to the examples there.
- **Formatting**: Follow existing project style: top-level namespace `AdventOfCode` for shared interfaces and `AdventOfCode.Solvers` for solver classes.
- **Tests & Inputs**: Do not assume any global framework; use the runner in `Program.cs` which reads `Inputs/` files and measures runtime for real inputs.

Examples:

- Solver class name: `Solvers/Day03.cs` → class `Day03` implementing `IDaySolver`.
- Input files: `Inputs/day03_sample.txt` (used first) and `Inputs/day03.txt` (timed run).

When unsure, ask a short clarifying question and add a minimal, reversible change (create a new file or update a single solver) rather than sweeping edits.
