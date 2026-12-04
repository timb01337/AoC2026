using System.Text;
using Shared;

namespace Day2;

public class Part2 : IAocBase
{
    public static void Run(List<string> input)
    {
        
        var lettersToUse = input.First().ToCharArray();

        var result = new StringBuilder();

        var order = new [] { 'r', 'v', 'b', 'g', 'y', 'o' };

        foreach (var c in order)
        {
            int index;
            while ((index = lettersToUse.IndexOf(c)) != -1)
            {
                result.Append(lettersToUse[index]);
                lettersToUse[index] = '\0';
            }
        }

        var rearranged = result.ToString();
        
        Part1.Run(new List<string>() {rearranged});
    }
    
    
    
    
}