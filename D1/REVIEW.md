# Day 1 review

Puzzle: [Day 1: Dusty Shed](https://adventofcode.com/2026/day/1). Each input line is a container ID; multiply together the three IDs that appear most often.

## Summary

Part 1 is correct: on the example it gives 76 × 57 × 43 = 186276, the answer the puzzle states. Part 2 (product of the three **least** frequent IDs) could not be checked against the puzzle text, because part 2 is only visible when logged in. The approach is short and readable. The main issues are a counting bug that only works by luck, and IDs kept as strings instead of numbers.

## Good points

- `Program.cs:22` – counting through `FileReadHelper.ReadLineAsync` streams the file line by line instead of loading it whole; the right default for puzzle inputs.
- `Program.cs:8`, `Program.cs:15` – `Aggregate(1L, …)` seeds the product with a `long`, so the multiplication can't overflow `int` even for large IDs. Easy to miss, done right.
- `Program.cs:6`, `Program.cs:13` – sort by frequency, then `Take(3)`, is a direct translation of the puzzle sentence; easy to check by reading.
- The two parts share one counting function (`GetDirectory`) instead of duplicating the loop.
- Splitting part 1 and part 2 into `SolveP1Async` / `SolveP2Async` makes each part runnable against its own example file.

## Improvements

1. **[Bug]** `Program.cs:30-33` – the first time an ID is seen it is stored with count **0**, not 1 (`count` is the default `0` from the failed `TryGetValue`). Every count is one too low. The ranking still works because all counts are off by the same amount, so the answers are right by luck. Any part that uses the actual count (e.g. "IDs seen at least N times") would be wrong.
   Fix: `result[line] = count + 1;` in both branches, or simply `result[line] = result.GetValueOrDefault(line) + 1;` with no `if`.

2. **[Correctness]** `Program.cs:19-34` – IDs are counted as **strings** and only parsed at the very end (`int.Parse(cur)`). `"57"`, `"057"` and `"57 "` would count as three different IDs, and a non-numeric line only fails if it happens to land in the top 3. Parse once, while reading: `Dictionary<int, int>` keyed by `int.Parse(line)`. Bad input then fails on the line that is bad, with `FileReadHelper` already printing `Failed at: …`.

3. **[Correctness]** `Program.cs:6`, `Program.cs:13` – there is no tie-breaking rule. If the 3rd and 4th IDs have the same count, the result depends on `Dictionary` enumeration order, which .NET does not guarantee. This matters most for part 2: "least frequent" often has many IDs that appear exactly once. Your real input happens to have no tie at either end. Either add `.ThenBy(x => x.Key)` to make the result deterministic, or assert that `counts[2] != counts[3]` so a tie is reported instead of silently picking one.

4. **[Idiomatic C#]** `Program.cs:19-37` – .NET 9+ has `CountBy`, which replaces the whole counting function:

   ```csharp
   var lines = new List<int>();
   await FileReadHelper.ReadLineAsync(fileName, line => lines.Add(int.Parse(line)));
   var counts = lines.CountBy(id => id); // IEnumerable<KeyValuePair<int, int>>
   ```

5. **[Structure]** `Program.cs:8`, `Program.cs:15` – the "product of the first three" expression is duplicated, differing only in sort direction. Extract it into a function: `long ProductOfFirst3(IEnumerable<KeyValuePair<int, int>> ranked) => ranked.Take(3).Aggregate(1L, (p, kv) => p * kv.Key);`.

6. **[Performance]** `Program.cs:6`, `Program.cs:13` – `.ToList()` materialises every distinct ID (501 in your input) only to read three. `Take(3)` works directly on the ordered sequence. Irrelevant at this size, but it is an allocation with no purpose.

7. **[Naming]**
   - `GetDirectory` / `directory` – it is a dictionary of counts, not a directory. `CountIds` / `counts` says what it holds.
   - `orderList` → `byFrequency` / `ranked`.
   - Output text `"Multiple of 3 Max"` – the operation is a *product*; `"Product of 3 most common"` reads correctly.

8. **[Readability]** `Program.cs:3-16` – the lambda bodies are indented an extra level compared with `D2/Program.cs`, and there is no blank line between the two `Solver` calls (`Program.cs:9-10`). Use one formatting style; `dotnet format` will apply it.

## Shared code (`Common/`)

Good:

- `FileReadHelper` resolves paths against `AppContext.BaseDirectory`, so the program finds its input regardless of the working directory it is started from.
- The `try/catch` that prints `Failed at: <line>` and rethrows with `throw;` (keeping the stack trace) is a cheap, very effective debugging aid for puzzle input.
- Copying and creating the input files in `Directory.Build.props` removes per-day setup entirely. Nice use of MSBuild.

Improvements:

1. **[Bug]** `FileReadHelper.cs:9`, `FileReadHelper.cs:39` – `string line;` with `<Nullable>enable</Nullable>` gives two **CS8600** warnings in the build. Declare it `string? line;`.
2. **[Idiomatic C#]** `FileReadHelper.cs:3` – the class only has static members, so make it `public static class` (like `Solver`).
3. **[Idiomatic C#]** `FileReadHelper.cs:7`, `FileReadHelper.cs:37` – use a `using var stream = …;` declaration instead of the `using (…) { }` block; one less indentation level. `System.Exception` / `System.Console` don't need the `System.` prefix with implicit usings.
4. **[Structure]** `FileReadHelper.cs:5-56` – the two `ReadLineAsync` overloads duplicate the whole read loop. Implement the `Action<string>` one as `ReadLineAsync(fileName, (line, _) => actionByLine(line))`. Alternatively, return an `IAsyncEnumerable<string>` (`File.ReadLinesAsync` already exists since .NET 7) so callers can use `await foreach` and LINQ.
5. **[Idiomatic C#]** `Solver.cs:5-7` – the file names never change, so make them `private const string`. As they are, they are mutable static fields.
6. **[Structure]** `Solver.cs` – `SolveP1Async` and `SolveP2Async` are identical except for the test file name. Have both call one private `SolveAsync(string part, string testFile, Func<string, Task> solve)`. Printing `Part 1` / `Part 2` in the header would also make the console output easier to read.
7. **[Structure]** Nothing checks the example answers; you compare them by eye. Passing the expected example answer to `Solver` (e.g. `SolveP1Async(expected: 186276, …)`) and printing ✔/✘ would catch regressions when you refactor.
