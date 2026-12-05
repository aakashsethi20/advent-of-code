using Day01;

// Read the input file
var inputFilePath = Path.Combine(AppContext.BaseDirectory, "input/problem01-input.txt");
if (!File.Exists(inputFilePath))
{
    Console.WriteLine($"Input file not found: {inputFilePath}");
    return;
}
var lines = File.ReadAllLines(inputFilePath);

var containerIdCountMap = new Dictionary<int, int>();
foreach (var line in lines)
{
    var _ = int.TryParse(line, out var containerId);
    if (!containerIdCountMap.ContainsKey(containerId))
    {
        containerIdCountMap[containerId] = 1;
    }
    else
    {
        containerIdCountMap[containerId] += 1;
    }
}

long maxProduct = ContainerProduct.CalulateMaxProduct(containerIdCountMap);
Console.WriteLine($"The final answer after multiplying max container IDs is: {maxProduct}");

long minProduct = ContainerProduct.CalculateMinProduct(containerIdCountMap);
Console.WriteLine($"The final answer after multiplying min container IDs is: {minProduct}");
