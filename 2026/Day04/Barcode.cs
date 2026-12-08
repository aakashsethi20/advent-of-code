namespace Day04;

public static class Barcode
{
    public static int ProcessLine(ReadOnlySpan<char> line)
    {
        var indexOfFirstLetter = line.IndexOfAnyExcept('?');
        if (indexOfFirstLetter < 0)
        {
            // Only 1 instruction needed
            return 1;
        }

        var firstLetter = line[indexOfFirstLetter];
        if (indexOfFirstLetter + 1 >= line.Length)
        {
            // Only 1 instruction needed
            return 1;
        }

        // Find same letter or next '?'
        var endIndexToCheck = line[(indexOfFirstLetter + 1)..].IndexOfAny(firstLetter, '?');

        if (endIndexToCheck == -1)
        {
            return line.Slice(indexOfFirstLetter).Length;
        }



        return int.MaxValue;
    }

    // Change it to span later
    private static string GetSmallestSubstring(string subString, string line)
    {
        
    }
}
