# AdventOfCode2026

My solutions for [Advent of Code 2026](https://adventofcode.com/2026), written in C# on .NET 10.

> **Note:** This README is written and kept up to date by Claude (AI). All program code is written purely by a human.

## Structure

| Path | Purpose |
| --- | --- |
| `AdventOfCode2026.slnx` | Solution file listing all projects |
| `Directory.Build.props` | Shared build setup for every day project (see below) |
| `Common/` | Shared helpers: `Solver` (runs part 1 and part 2 on the test and real input) and `FileReadHelper` (reads an input file line by line, optionally with the line index, or as a whole) |
| `D1/`, `D2/`, … | One console project per day |

Every day project gets the following from `Directory.Build.props`, with no per-project setup:

- a reference to `Common`
- `test.txt`, `test2.txt` and `real.txt` copied to the output directory
- empty `test.txt` / `test2.txt` / `real.txt` created on the first build if they don't exist yet

## Running a day

```sh
dotnet run --project D1
```

| Method | Runs the solution on |
| --- | --- |
| `Solver.SolveP1Async` | `test.txt` (the part 1 example from the puzzle text), then `real.txt` |
| `Solver.SolveP2Async` | `test2.txt` (the part 2 example), then `real.txt` |

`real.txt` is the personal puzzle input and is shared by both parts.

## Adding a new day

1. `dotnet new console -n D3 -f net10.0`
2. `dotnet sln AdventOfCode2026.slnx add D3/D3.csproj`
3. Build once to create empty `test.txt`, `test2.txt` and `real.txt`, then paste the examples and the puzzle input into them.
4. Write the solution in `Program.cs`:

   ```csharp
   using Common;

   await Solver.SolveP1Async(async fileName =>
   {
       await FileReadHelper.ReadLineAsync(fileName, line => { /* ... */ });
   });

   await Solver.SolveP2Async(async fileName =>
   {
       await FileReadHelper.ReadLineAsync(fileName, line => { /* ... */ });
   });
   ```

## Solutions

### Day 1

Count how often each number appears in the input, then sort the numbers by frequency.

- **Part 1:** the product of the 3 most frequent numbers ("Max").
- **Part 2:** the product of the 3 least frequent numbers ("Min").

### Day 2

Each input line is a program: a string of colors from the cycle `r o y g b v` (red → orange → yellow → green → blue → violet → back to red). Starting on red, the program visits each color in turn, always moving forward around the cycle. Moving to a later color costs the gap between them, wrapping around costs the rest of the cycle plus the gap, and moving to the same color costs a full lap (6).

- **Part 1:** the total distance of the program in its given order.
- **Part 2:** the longest possible distance when the colors may be reordered. Visit all the reds first (each costs a full lap), then the other colors from violet down to orange, so that every step except the first one after the reds wraps around the cycle.
