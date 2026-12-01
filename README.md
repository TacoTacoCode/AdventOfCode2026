# AdventOfCode2026

My solutions for [Advent of Code 2026](https://adventofcode.com/2026), written in C# on .NET 10.

> **Note:** This README is written and kept up to date by Claude (AI). All program code is written purely by a human.

## Structure

| Path | Purpose |
| --- | --- |
| `AdventOfCode2026.slnx` | Solution file listing all projects |
| `Directory.Build.props` | Shared build setup for every day project (see below) |
| `Common/` | Shared helpers: `Solver` (runs a solution on the test and real input) and `FileReadHelper` (reads an input file line by line or as a whole) |
| `D1/`, `D2/`, … | One console project per day |

Every day project gets the following from `Directory.Build.props`, with no per-project setup:

- a reference to `Common`
- `test.txt` and `real.txt` copied to the output directory
- empty `test.txt` / `real.txt` created on the first build if they don't exist yet

## Running a day

```sh
dotnet run --project D1
```

`Solver.SolveAsync` runs the solution on `test.txt` (the example from the puzzle text) first, then on `real.txt` (the personal puzzle input).

## Adding a new day

1. `dotnet new console -n D2 -f net10.0`
2. `dotnet sln AdventOfCode2026.slnx add D2/D2.csproj`
3. Build once to create empty `test.txt` and `real.txt`, then paste the example and the puzzle input into them.
4. Write the solution in `Program.cs`:

   ```csharp
   using Common;

   await Solver.SolveAsync(async fileName =>
   {
       await FileReadHelper.ReadLineAsync(fileName, line => { /* ... */ });
   });
   ```

## Solutions

### Day 1

Count how often each number appears in the input, then sort the numbers by frequency. The answers are the product of the 3 most frequent numbers ("Max") and the product of the 3 least frequent ones ("Min").
