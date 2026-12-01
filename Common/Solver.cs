namespace Common;

public static class Solver
{
    private static string TestFile = "test.txt";
    private static string RealFile = "real.txt";

    public static async Task SolveAsync(Func<string, Task> solve)
    {
        Console.WriteLine($"Solve: {TestFile}");
        await solve(TestFile);
        Console.WriteLine("______________________________________________________");

        Console.WriteLine($"Solve: {RealFile}");
        await solve(RealFile);
    }
}
