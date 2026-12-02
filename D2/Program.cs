using System.Text;
using Common;

var pattern = "roygbv";
var patternLen = pattern.Length;
var waypointIndex = pattern.Select((c, i) => (c, i)).ToDictionary(x => x.c, x => x.i + 1);

await Solver.SolveP1Async(async fileName =>
{
    await FileReadHelper.ReadLineAsync(fileName, Part1);
});

await Solver.SolveP2Async(async fileName =>
{
    await FileReadHelper.ReadLineAsync(fileName, Part2);
});
return;

void Part1(string content)
{
    Console.WriteLine($"\nProgram is: {content[..5]}...");

    var contentAsIndex = TranformToIndexList(content);
    var distance = CalculateDistance(patternLen, contentAsIndex);

    Console.WriteLine($"Distance: {distance}");
}

// The longest way is when nextIndex < currentIndex,
// we would have to plus whole patternLen = 6, first before actually jump to the next index
// Then come to case of nextIndex = currentIndex, we plus patternLen
// As we start still start at R = 1, the only way is to arrange all R first then use the first way
void Part2(string content)
{
    Console.WriteLine($"\nProgram is: {content[..5]}...");
    var contentAsIndex = TranformToIndexList(content);
    var arrangeIndex = contentAsIndex.OrderBy(x => x == 1 ? 0 : 1).ThenByDescending(x => x).ToList();
    var distance = CalculateDistance(patternLen, arrangeIndex);

    Console.WriteLine($"Distance: {distance}");
}


List<int> TranformToIndexList(string program)
{
    var result = new List<int>(program.Length);
    foreach (var item in program)
    {
        result.Add(waypointIndex[item]);
    }

    return result;
}

int CalculateDistance(int patternLen, List<int> contentAsIndex)
{
    var distance = 0;
    var currentIndex = 1;
    foreach (var nextIndex in contentAsIndex)
    {
        if (nextIndex > currentIndex)
        {
            distance += nextIndex - currentIndex;
        }
        else if (nextIndex < currentIndex)
        {
            distance += patternLen - currentIndex + nextIndex;
        }
        else
        {
            distance += patternLen;
        }
        currentIndex = nextIndex;
    }

    return distance;
}
