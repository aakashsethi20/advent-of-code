// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

// Read the input file
var inputFilePath = Path.Combine(AppContext.BaseDirectory, "input/problem01-input.txt");
if (!File.Exists(inputFilePath))
{
    Console.WriteLine($"Input file not found: {inputFilePath}");
    return;
}

var containerIdCountMap = new Dictionary<int, int>();
var lines = File.ReadAllLines(inputFilePath);
foreach (var line in lines)
{
    var _ = int.TryParse(line, out var containerId);
    if (!containerIdCountMap.ContainsKey(containerId))
    {
        containerIdCountMap[containerId] = 1;
    }
    else
    {
        containerIdCountMap[containerId]++;
    }
}

Tuple<int, int>[] topThree = [Tuple.Create<int, int>(0, 0), Tuple.Create(0, 0), Tuple.Create(0, 0)];

foreach (var idToCount in containerIdCountMap)
{
    var i = topThree[0].Item1;
    var j = topThree[1].Item1;
    var k = topThree[2].Item1;
    
    if (idToCount.Value > i)
    {
        topThree[0] = new Tuple<int, int>(idToCount.Value, idToCount.Key);
    }
    else if (idToCount.Value > j)
    {
        topThree[1] = new Tuple<int, int>(idToCount.Value, idToCount.Key);
    }
    else if (idToCount.Value > k)
    {
        topThree[2] = new Tuple<int, int>(idToCount.Value, idToCount.Key);
    }
}

long finalProduct = topThree[0].Item2 * topThree[1].Item2 * topThree[2].Item2;

Console.WriteLine($"The final answer after multiplying container IDs is: {finalProduct}");
