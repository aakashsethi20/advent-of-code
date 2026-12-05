using Day02;

// Read the input file
var inputFilePath = Path.Combine(AppContext.BaseDirectory, "input/problem01-input.txt");
if (!File.Exists(inputFilePath))
{
    Console.WriteLine($"Input file not found: {inputFilePath}");
    return;
}

// Parse the Elf traversal nodes into char list
var fileText = await File.ReadAllTextAsync(inputFilePath);

var traversalSequence = fileText.AsSpan();

var totalDistance = 0;
var currentPosition = 'r';

foreach (var nextPoint in traversalSequence)
{
    var distanceToNextPoint = Traversal.GetDistanceBetween(currentPosition, nextPoint);
    totalDistance += distanceToNextPoint;
    currentPosition = nextPoint;
}

Console.WriteLine($"The distance travelled by the elves is: {totalDistance}");
