namespace Day01;

public class ContainerProduct
{
    public static long CalulateMaxProduct(Dictionary<int, int> containerIdCountMap)
    {
        Tuple<int, int>[] topThree = [Tuple.Create(0, 0), Tuple.Create(0, 0), Tuple.Create(0, 0)];

        foreach (var idToCount in containerIdCountMap)
        {
            var i = topThree[0].Item1;
            var j = topThree[1].Item1;
            var k = topThree[2].Item1;
            
            if (idToCount.Value > i)
            {
                topThree[2] = topThree[1];
                topThree[1] = topThree[0];
                topThree[0] = new Tuple<int, int>(idToCount.Value, idToCount.Key);
            }
            else if (idToCount.Value > j)
            {
                topThree[2] = topThree[1];
                topThree[1] = new Tuple<int, int>(idToCount.Value, idToCount.Key);
            }
            else if (idToCount.Value > k)
            {
                topThree[2] = new Tuple<int, int>(idToCount.Value, idToCount.Key);
            }
        }

        return topThree[0].Item2 * topThree[1].Item2 * topThree[2].Item2;
    }

    public static long CalculateMinProduct(Dictionary<int, int> containerIdCountMap)
    {
        Tuple<int, int>[] bottomThree = [Tuple.Create(int.MaxValue, 0), Tuple.Create(int.MaxValue, 0), Tuple.Create(int.MaxValue, 0)];

        foreach (var idToCount in containerIdCountMap)
        {
            var i = bottomThree[0].Item1;
            var j = bottomThree[1].Item1;
            var k = bottomThree[2].Item1;

            var count = idToCount.Value;

            if (count < i)
            {
                bottomThree[2] = bottomThree[1];
                bottomThree[1] = bottomThree[0];
                bottomThree[0] = new Tuple<int, int>(count, idToCount.Key);

            }
            else if (count < j)
            {
                bottomThree[2] = bottomThree[1];
                bottomThree[1] = new Tuple<int, int>(count, idToCount.Key);
            }
            else if (count < k)
            {
                bottomThree[2] = new Tuple<int, int>(count, idToCount.Key);
            }
        }

        return bottomThree[0].Item2 * bottomThree[1].Item2 * bottomThree[2].Item2;
    }
}