---
name: day-done
description: Review a finished Advent of Code day and update the README - reads the puzzle page, writes D<N>/REVIEW.md and the day's README section. Use when the user says they finished a day, or asks to review a day or update the README for it.
argument-hint: "<day number, e.g. 3>"
---

# Finish a day: review + README

Don't change program code; suggest fixes in the review only. Never write anything from `real.txt`, or its answers, into REVIEW.md or README.md.

## 1. Pick the day

Day from the arguments: `$ARGUMENTS` (accept `3`, `D3`, `day 3`). If empty, use the highest-numbered `D<N>/` folder and say which one you picked.

## 2. Read the puzzle

- Fetch `https://adventofcode.com/2026/day/<N>`. Get the title, rules, the worked examples with their answers, and the question.
- Part 2 is only shown when logged in. If it's missing, **ask the user to paste the part 2 text and end the turn**. Don't infer it from the code silently. If they say to go on without it, review part 2 against the code's own comments and say clearly in the review that it is unverified.

## 3. Read and run the code

- Read `D<N>/Program.cs`, the example files (`test.txt`, `test2.txt`) and the parts of `Common/` it uses.
- `dotnet build D<N>/D<N>.csproj -nologo -v q`: note the warnings.
- `dotnet run --project D<N>`: compare the example output with the answers from the puzzle page.

## 4. Write D<N>/REVIEW.md

Act as a senior C# / .NET developer. Check the code against the puzzle text and write `D<N>/REVIEW.md`, replacing any earlier one:

```markdown
# Day <N> review

Puzzle: [Day <N>: <title>](https://adventofcode.com/2026/day/<N>). One-line summary of the puzzle.

## Summary
One or two lines: does it solve both parts correctly, and the overall impression.

## Good points
- Everything done well: readable, clever, idiomatic, efficient. Name the file and line.

## Improvements
1. **[Tag]** `File.cs:line` – what the problem is, why it matters, and a short suggested fix.
```

- Tags: **[Bug]**, **[Correctness]**, **[Performance]**, **[Readability]**, **[Naming]**, **[Idiomatic C#]**, **[Structure]**. Most important first.
- Be thorough: list every point, small ones included, both good and bad.
- Report anything the code gets wrong compared with the puzzle text, even when the answer happens to be right for the given input.
- Shared `Common/` code is reviewed in `D1/REVIEW.md`: link to it and add only new points (e.g. when the day changed `Common/`).

## 5. Update README.md

- Keep the existing structure: Structure, Running a day, Adding a new day, Solutions.
- Add or replace the `### Day <N>` section under **Solutions**: a short summary of the puzzle in its own terms, then one bullet each for **Part 1** and **Part 2** saying how the code solves it.
- Touch other sections only if this day changed something they describe (e.g. `Common/` or `Directory.Build.props`).
- Keep the note that the README is written by Claude and the code by a human.

## 6. Report

A short summary in the chat: whether the examples pass, the main good points and the main improvements, and what changed in the README. Don't stage or commit. Ask the user first.
