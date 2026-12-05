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
}
