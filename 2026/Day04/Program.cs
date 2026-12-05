using Day04;

// Read the input file
var inputFilePath = Path.Combine(AppContext.BaseDirectory, "input/problem01-input.txt");
if (!File.Exists(inputFilePath))
{
    Console.WriteLine($"Input file not found: {inputFilePath}");
    return;
}

var lines = File.ReadLinesAsync(inputFilePath);

// Process each line separately
await foreach (var line in lines)
{
    var lineSpan = line.AsSpan();
    Console.WriteLine($"{Barcode.GetSmallestSubstring(lineSpan)}");
}
