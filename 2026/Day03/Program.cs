// Read the input file
using System.Diagnostics;
using System.Security.AccessControl;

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

Console.WriteLine($"Problem 01: Total squares found: {totalSquares} and it took {sw.ElapsedTicks}");

var normalSquares = 0;
var rotatedSquares = 0;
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

            if (bottomLineRow < forestGrid.Length
                && forestGrid[bottomLineRow][j]
                && forestGrid[bottomLineRow][k])
            {
                normalSquares++;
            }
        }

        // Rotated squares would start under and to the right
        for (var under=i+1; under<forestGrid.Length; under++)
        {
            for (var right=j+1; right<forestGrid.Length; right++)
            {
                if (!forestGrid[under][right])
                {
                    continue;
                }
                // Found the "top right" point
                var toRight = right - j;
                var toUnder = under - i;

                var bottomLeftRow = i + toRight;
                var bottomLeftCol = j - toUnder;

                var bottomRightRow = under + toRight;
                var bottomRightCol = right - toUnder;

                if (bottomLeftRow < forestGrid.Length && bottomRightRow < forestGrid.Length
                    && bottomLeftCol >= 0 && bottomRightCol >= 0
                    && forestGrid[bottomLeftRow][bottomLeftCol]
                    && forestGrid[bottomRightRow][bottomRightCol])
                {
                    rotatedSquares++;
                }
            }
        }
    }
}

Console.WriteLine($"Problem 02: Total squares found: {normalSquares + rotatedSquares}");
