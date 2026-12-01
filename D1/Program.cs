using Common;

await Solver.SolveAsync(async fileName =>
    {
        var directory = await GetDirectory(fileName);
        var orderList = directory.OrderByDescending(x => x.Value).Select(pair => pair.Key).ToList();

        Console.WriteLine($"Multiple of 3 Max: {orderList.Take(3).Aggregate(1L, (prev, cur) => prev * int.Parse(cur))}");
        Console.WriteLine($"Multiple of 3 Min: {orderList.TakeLast(3).Aggregate(1L, (prev, cur) => prev * int.Parse(cur))}");
    });

return;

async Task<Dictionary<string, int>> GetDirectory(string fileName)
{
    var result = new Dictionary<string, int>();
    await FileReadHelper.ReadLineAsync(
        fileName,
        line =>
        {
            if (result.TryGetValue(line, out var count))
            {
                result[line] = ++count;
            }
            else
            {
                result[line] = count;
            }
        });

    return result;
}