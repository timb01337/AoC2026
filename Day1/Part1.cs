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

        var result = dict.OrderByDescending(x => x.Value)
            .Take(3)
            .Select(x => x.Key)
            .Aggregate((a, b) => a * b);

        Console.WriteLine(result);
    }
}