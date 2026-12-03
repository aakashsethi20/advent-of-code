namespace Day02;

public static class Traversal
{
    // If this was bigger I would make a dictionary of char to index
    private static readonly char[] TRAVEL_PROGRAM = ['r', 'o', 'y', 'g', 'b', 'v'];

    public static int GetDistanceBetween(char startPoint, char endPoint)
    {
        if (startPoint == endPoint)
        {
            return TRAVEL_PROGRAM.Length;
        }

        var startPointIndex = TRAVEL_PROGRAM.IndexOf(startPoint);
        var endPointIndex = TRAVEL_PROGRAM.IndexOf(endPoint);

        return (TRAVEL_PROGRAM.Length - startPointIndex + endPointIndex) % TRAVEL_PROGRAM.Length;
    }

    public static List<char> GetLongestDistanceSequence(ReadOnlySpan<char> originalSequence)
    {
        var charRunners = new int[TRAVEL_PROGRAM.Length];
        var newSequence = new List<char>();
        
        // count per character to recreate pattern after
        foreach (var currentChar in originalSequence)
        {
            var charIndex = TRAVEL_PROGRAM.IndexOf(currentChar);
            if (charIndex < 0)
            {
                continue;
            }
            
            charRunners[charIndex]++;
        }

        var nextFurthestChar = GetNextFarthestCharSequence(originalSequence);
        foreach (var nextFurtherCharIndex in nextFurthestChar)
        {
            if (nextFurtherCharIndex < 0)
            {
                continue;
            }
            newSequence.AddRange(Enumerable.Repeat(TRAVEL_PROGRAM[nextFurtherCharIndex], charRunners[nextFurtherCharIndex]));
        }


        return newSequence;
    }

    private static List<int> GetNextFarthestCharSequence(ReadOnlySpan<char> originalSequence)
    {
        var i = 0;

        var farthestCharSeq = new List<int>();

        // Essentially index backwards if char in sequence
        for (int j=0; j < TRAVEL_PROGRAM.Length; j++)
        {
            bool containsI = originalSequence.Contains(TRAVEL_PROGRAM[i]);
            if (containsI)
            {
                farthestCharSeq.Add(i);
            }

            i = (i + TRAVEL_PROGRAM.Length - 1) % TRAVEL_PROGRAM.Length;
        }

        return farthestCharSeq;
    }
}
