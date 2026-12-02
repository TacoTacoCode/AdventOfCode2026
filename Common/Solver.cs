namespace Common;

public static class Solver
{
    private static string TestFile = "test.txt";
    private static string Test2File = "test2.txt";
    private static string RealFile = "real.txt";

    public static async Task SolveP1Async(Func<string, Task> solve)
    {
        Console.WriteLine($"Solve: {TestFile}");
        await solve(TestFile);
        Console.WriteLine("______________________________________________________");

        Console.WriteLine($"Solve: {RealFile}");
        await solve(RealFile);
        Console.WriteLine("______________________________________________________");
    }

    public static async Task SolveP2Async(Func<string, Task> solve)
    {
        Console.WriteLine($"Solve: {Test2File}");
        await solve(Test2File);
        Console.WriteLine("______________________________________________________");

        Console.WriteLine($"Solve: {RealFile}");
        await solve(RealFile);
        Console.WriteLine("______________________________________________________");
    }
}
