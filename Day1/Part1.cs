using Shared;

namespace Day1;

public class Part1 : IAocBase
{
    public static void Run(List<string> input)
    {
        var dict = new Dictionary<int, int>();

        foreach (var i in input)
        {
            var inputAsInt = int.Parse(i);

            if (!dict.TryAdd(inputAsInt, 1))
                dict[inputAsInt]++;
        }
    }
}