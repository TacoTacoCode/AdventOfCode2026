# Day 2 review

Puzzle: [Day 2: Fulminating Farmland](https://adventofcode.com/2026/day/2). A robot moves along waypoints colored in the repeating cycle `r o y g b v`, starting on red. Each letter of its program sends it forward to the next waypoint of that color. Part 1 asks for the total distance travelled.

## Summary

Part 1 is correct: it gives 16, 11, 30 and 35 for the four example programs, matching the puzzle. Part 2 is only visible when logged in, so it was reviewed against what the code says it does: **reorder the program to maximise the distance**. Under that reading the strategy (all reds first, then the rest in descending order) is provably optimal; see improvement 4. The code is clean and well split into small functions. The main issues are a crash on short lines and a step formula that can be one expression.

## Good points

- `Program.cs:4-6` – the color cycle is data (`"roygbv"`), and the letter → position map is derived from it rather than hand-written. Adding or reordering colors would need a change in one place only.
- `Program.cs:44-77` – parsing (`TranformToIndexList`) and scoring (`CalculateDistance`) are separate, and both parts reuse them. Part 2 differs from part 1 by exactly one line (`Program.cs:37`), which makes the difference between the parts obvious.
- `Program.cs:37` – `OrderBy(x => x == 1 ? 0 : 1).ThenByDescending(x => x)` expresses the part 2 arrangement in one readable line.
- `Program.cs:29-32` – the reasoning behind part 2 is written down next to the code. For a puzzle answer that depends on an insight, that is the most valuable comment you can write.
- `Program.cs:46` – the list is created with its final capacity.
- `Program.cs:71` – the "same color costs a full lap (6), not 0" case is handled explicitly. It is the main trap in this puzzle (`vvvvvv` = 35, not 5).
- Putting all four example programs in `test.txt`, one per line, checks every worked example from the puzzle in a single run.

## Improvements

1. **[Bug]** `Program.cs:21`, `Program.cs:35` – `content[..5]` throws `ArgumentOutOfRangeException` for any program shorter than 5 letters (e.g. `rgb`). An empty line would crash too. Use `content[..Math.Min(5, content.Length)]`, or skip empty lines before calling `Part1` / `Part2`.

2. **[Readability]** `Program.cs:61-72` – the three branches collapse into one expression. Moving forward from `current` to the next `next` always costs between 1 and 6 steps:

   ```csharp
   distance += (nextIndex - currentIndex + patternLen - 1) % patternLen + 1;
   ```

   That gives 6 when the colors are equal, the gap when `next > current`, and gap + 6 when it wraps. It is also less to keep consistent if the cycle changes.

3. **[Correctness]** `Program.cs:58` – the start position `1` is a magic number that silently assumes the cycle begins with red. Use `waypointIndex['r']` (and the same at `Program.cs:37`, `x == 1`), so the "start on red" rule from the puzzle is visible in the code.

4. **[Performance]** `Program.cs:37` – part 2 sorts (O(n log n)) to build an order it only uses to sum distances. Since each step costs `next − current`, plus 6 when it doesn't move forward, the total telescopes to:

   `distance = (last − 1) + 6 × (number of steps that don't move forward)`

   With reds first and then descending order, every step wraps except the one step from red into the first non-red color. Hence: `distance = 6 × (n − 1) + (smallest non-red index − 1)` when there is any non-red color, else `6 × n`. That is O(n) with no sort. The same formula is also the short proof that your arrangement is optimal: nothing can make every step wrap, and among arrangements with one non-wrapping step, ending on the smallest non-red color maximises `last`. Worth putting in the comment at `Program.cs:29-32`.

5. **[Readability]** `Program.cs:29-32` – the comment holds the right idea but is hard to follow ("we would have to plus whole patternLen = 6, first before actually jump", "As we start still start"). Suggested:

   ```csharp
   // A step costs an extra full lap (6) whenever it doesn't move forward
   // (same or earlier color). Starting on red: visit all reds first (6 each),
   // then the other colors in descending order, so every step except one wraps.
   ```

6. **[Naming]**
   - `TranformToIndexList` – typo, `Transform`. `ToWaypointIndices` says more.
   - `content` in `Part1` / `Part2` is one program; `program` (as used in `TranformToIndexList`) is the puzzle's term.
   - `contentAsIndex` / `arrangeIndex` → `waypoints` / `longestOrder`.
   - `pattern` → `colorCycle`.

7. **[Idiomatic C#]** `Program.cs:55` – the `patternLen` parameter shadows the top-level `patternLen` with the same value, and every caller passes that same value. Drop the parameter, or make the function `static` and pass the cycle explicitly. Either way there is one source of truth.

8. **[Idiomatic C#]** `Program.cs:44-53` – the loop is `program.Select(c => waypointIndex[c]).ToList()`. An unexpected letter throws a bare `KeyNotFoundException`; `FileReadHelper` does print the failing line, which helps, but the exception could name the letter.

9. **[Structure]** `Program.cs:19-41` – `Part1` and `Part2` duplicate the print / transform / print lines. With a helper like `void Report(string program, Func<List<int>, List<int>> arrange)`, part 1 passes `w => w` and part 2 passes the reorder.

10. **[Readability]** `Program.cs:1` – `using System.Text;` is unused. `Program.cs:42-43` has a double blank line.

Shared code in `Common/` is reviewed in [`D1/REVIEW.md`](../D1/REVIEW.md#shared-code-common). Those points apply here too.
