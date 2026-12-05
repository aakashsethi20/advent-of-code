namespace Day04;

public static class Barcode
{
    public static ReadOnlySpan<char> GetSmallestSubstring(ReadOnlySpan<char> line)
    {
        var indexOfFirstQ = line.IndexOf('?');

        return indexOfFirstQ < 0 ? line : line[indexOfFirstQ..];
    }
}
