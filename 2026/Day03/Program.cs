// Read the input file
using System.Diagnostics;

var inputFilePath = Path.Combine(AppContext.BaseDirectory, "input/problem01-input.txt");
if (!File.Exists(inputFilePath))
{
    Console.WriteLine($"Input file not found: {inputFilePath}");
    return;
}
var lines = await File.ReadAllLinesAsync(inputFilePath);

var forestGrid = new bool[lines.Length][];

for (var i=0; i<lines.Length; i++)
{
    forestGrid[i] = [.. lines[i].ToCharArray().Select(x => x == '#')];
}

var totalSquares = 0;

var sw = Stopwatch.StartNew();

for (var i=0; i<forestGrid.Length-1; i++)
{
    for (var j=0; j<forestGrid.Length-1; j++)
    {
        var current = forestGrid[i][j];
        if (!current)
        {
            continue;
        }

        for (var k=j+1; k<forestGrid.Length; k++)
        {
            if (!forestGrid[i][k])
            {
                continue;
            }

            var squareWidth = k - j;
            var bottomLineRow = i + squareWidth;

            if (bottomLineRow >= forestGrid.Length)
            {
                break;
            }

            if (forestGrid[bottomLineRow][j]
                && forestGrid[bottomLineRow][k])
            {
                totalSquares++;
            }
        }
    }
}

sw.Stop();

Console.WriteLine($"Total squares found: {totalSquares} and it took {sw.ElapsedTicks}");
