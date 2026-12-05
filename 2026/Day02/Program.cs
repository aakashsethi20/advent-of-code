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

/**
* Problem 01
* Calculate the distance travelled based off the sequence aka "program"
**/
var totalDistance = 0;
var currentPosition = 'r';

foreach (var nextPoint in traversalSequence)
{
    var distanceToNextPoint = Traversal.GetDistanceBetween(currentPosition, nextPoint);
    totalDistance += distanceToNextPoint;
    currentPosition = nextPoint;
}

Console.WriteLine($"The distance travelled by the elves is: {totalDistance}");

/**
* Problem 02
* Recreate program to be the longest distance possible by rearranging the given program
**/
var newSequence = Traversal.GetLongestDistanceSequence(traversalSequence);

// Console.WriteLine(string.Join("", newSequence));

var maxDistance = 0;
var startPosition = 'r';

foreach (var nextPoint in newSequence)
{
    var distanceToNextPoint = Traversal.GetDistanceBetween(startPosition, nextPoint);
    maxDistance += distanceToNextPoint;
    startPosition = nextPoint;
}

Console.WriteLine($"The max distance travelled by the elves is: {maxDistance}");
